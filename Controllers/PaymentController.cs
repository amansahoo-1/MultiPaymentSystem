using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Required for FirstOrDefaultAsync
using MultiPaymentSystem.Data;
using MultiPaymentSystem.Models;
using MultiPaymentSystem.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System;

namespace MultiPaymentSystem.Controllers
{
  [Authorize]
  public class PaymentController : Controller
  {
    private readonly ApplicationDbContext _db;
    private readonly IPaymentServiceFactory _paymentFactory;

    public PaymentController(
        ApplicationDbContext db,
        IPaymentServiceFactory paymentFactory)
    {
      _db = db;
      _paymentFactory = paymentFactory;
    }

    [HttpGet]
    public IActionResult Checkout()
    {
      return View();
    }

    [HttpPost]
    public async Task<IActionResult> ProcessCheckout(decimal amount, string paymentMethod)
    {
      // 1. Save the initial Pending transaction
      var transaction = new PaymentTransaction
      {
        Amount = amount,
        PaymentMethod = paymentMethod,
        Status = "Pending",
        Currency = paymentMethod == "UPI" || paymentMethod == "Cash" ? "INR" : "USD"
      };

      _db.Transactions.Add(transaction);
      await _db.SaveChangesAsync();

      // 2. Build the callback URLs
      string successUrl = Url.Action("Success", "Payment", null, Request.Scheme) ?? "/Payment/Success";
      string cancelUrl = Url.Action("Cancel", "Payment", null, Request.Scheme) ?? "/Payment/Cancel";

      // 3. Get the right service and process
      var service = _paymentFactory.GetPaymentService(paymentMethod);
      string redirectUrl = await service.ProcessPaymentAsync(transaction, successUrl, cancelUrl);

      // Save again if service updated GatewayReferenceId
      await _db.SaveChangesAsync();

      // 4. If UPI, redirect to local QR view; otherwise go to gateway
      if (paymentMethod == "UPI")
      {
        return RedirectToAction("UpiQR", new { upiString = redirectUrl, transactionId = transaction.Id });
      }

      return Redirect(redirectUrl);
    }

    // Updated Success method to catch gateway parameters
    // Updated Success method to catch gateway parameters safely
    public async Task<IActionResult> Success(string? session_id, string? token, Guid? cash_reference, Guid? transactionId)
    {
      // Add the '?' here to explicitly allow nulls
      PaymentTransaction? transaction = null;

      // Look up the transaction based on which gateway returned the user
      if (!string.IsNullOrEmpty(session_id))
      {
        transaction = await _db.Transactions.FirstOrDefaultAsync(t => t.GatewayReferenceId == session_id);
      }
      else if (!string.IsNullOrEmpty(token))
      {
        transaction = await _db.Transactions.FirstOrDefaultAsync(t => t.GatewayReferenceId == token);
      }
      else if (cash_reference.HasValue)
      {
        transaction = await _db.Transactions.FindAsync(cash_reference.Value);
      }
      else if (transactionId.HasValue)
      {
        // For UPI manual confirmation
        transaction = await _db.Transactions.FindAsync(transactionId.Value);
      }

      // If we found the transaction and it's still pending, complete it!
      if (transaction != null && transaction.Status == "Pending")
      {
        transaction.Status = "Completed";
        await _db.SaveChangesAsync();
      }

      return View();
    }
    public IActionResult Cancel()
    {
      return View();
    }

    public IActionResult UpiQR(string upiString, Guid transactionId)
    {
      ViewBag.UpiString = upiString;
      ViewBag.TransactionId = transactionId;
      return View();
    }
  }
}
