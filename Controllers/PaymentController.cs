using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiPaymentSystem.Data;
using MultiPaymentSystem.Models;
using MultiPaymentSystem.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System;
using Microsoft.Extensions.Configuration;

namespace MultiPaymentSystem.Controllers
{
  [Authorize]
  public class PaymentController : Controller
  {
    private readonly ApplicationDbContext _db;
    private readonly IPaymentServiceFactory _paymentFactory;
    private readonly IConfiguration _config;

    public PaymentController(
        ApplicationDbContext db,
        IPaymentServiceFactory paymentFactory,
        IConfiguration config)
    {
      _db = db;
      _paymentFactory = paymentFactory;
      _config = config;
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
        Currency = paymentMethod == "UPI" || paymentMethod == "Cash" || paymentMethod == "RazorPay" ? "INR" : "USD"
      };

      _db.Transactions.Add(transaction);
      await _db.SaveChangesAsync();

      // 2. Build the callback URLs
      string successUrl = Url.Action("Success", "Payment", null, Request.Scheme) ?? "/Payment/Success";
      string cancelUrl = Url.Action("Cancel", "Payment", null, Request.Scheme) ?? "/Payment/Cancel";

      // 3. Get the right service and process
      var service = _paymentFactory.GetPaymentService(paymentMethod);
      string redirectUrl = await service.ProcessPaymentAsync(transaction, successUrl, cancelUrl);

      // Save again because the service updated GatewayReferenceId
      await _db.SaveChangesAsync();

      // 4. Redirect based on payment method
      if (paymentMethod == "UPI")
      {
        return RedirectToAction("UpiQR", new { upiString = redirectUrl, transactionId = transaction.Id });
      }

      return Redirect(redirectUrl);
    }

    [HttpGet]
    public async Task<IActionResult> RazorpayCheckout(Guid transactionId)
    {
      var transaction = await _db.Transactions.FindAsync(transactionId);
      if (transaction == null) return NotFound();

      // Pass the required data to the view so JavaScript can launch the modal
      ViewBag.RazorpayKey = _config["Razorpay:KeyId"];
      ViewBag.OrderId = transaction.GatewayReferenceId;
      ViewBag.Amount = transaction.Amount * 100; // In paise

      return View(transaction);
    }

    public async Task<IActionResult> Success(string? session_id, string? razorpay_order_id, Guid? cash_reference, Guid? transactionId)
    {
      PaymentTransaction? transaction = null;

      if (!string.IsNullOrEmpty(session_id))
      {
        transaction = await _db.Transactions.FirstOrDefaultAsync(t => t.GatewayReferenceId == session_id);
      }
      else if (!string.IsNullOrEmpty(razorpay_order_id))
      {
        transaction = await _db.Transactions.FirstOrDefaultAsync(t => t.GatewayReferenceId == razorpay_order_id);
      }
      else if (cash_reference.HasValue)
      {
        transaction = await _db.Transactions.FindAsync(cash_reference.Value);
      }
      else if (transactionId.HasValue)
      {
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

    public IActionResult Cancel() => View();

    public IActionResult UpiQR(string upiString, Guid transactionId)
    {
      ViewBag.UpiString = upiString;
      ViewBag.TransactionId = transactionId;
      return View();
    }
  }
}
