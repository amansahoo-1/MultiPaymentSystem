using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiPaymentSystem.Data;
using MultiPaymentSystem.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace MultiPaymentSystem.Controllers
{
  [Authorize]
  public class TransactionsController : Controller
  {
    private readonly ApplicationDbContext _context;

    public TransactionsController(ApplicationDbContext context)
    {
      _context = context;
    }

    public async Task<IActionResult> Index()
    {
      var transactions = await _context.Transactions
          .OrderByDescending(t => t.CreatedAt)
          .ToListAsync();

      ViewBag.TotalRevenue = transactions
          .Where(t => t.Status == "Completed")
          .Sum(t => t.Amount);

      ViewBag.TotalTransactions = transactions.Count;
      ViewBag.PendingCount = transactions.Count(t => t.Status == "Pending");

      return View(transactions);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
      if (id == null) return NotFound();
      var transaction = await _context.Transactions.FindAsync(id);
      if (transaction == null) return NotFound();
      return View(transaction);
    }

    // POST: Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, PaymentTransaction transaction)
    {
      if (id != transaction.Id) return NotFound();

      // Tell the validator to ignore the fields we intentionally removed from the HTML form
      ModelState.Remove("Amount");
      ModelState.Remove("Currency");
      ModelState.Remove("PaymentMethod");

      if (ModelState.IsValid)
      {
        // 1. Fetch the real, untouched transaction from the database
        var existingTransaction = await _context.Transactions.FindAsync(id);
        if (existingTransaction == null) return NotFound();

        // 2. Only update the fields the Admin is allowed to change
        existingTransaction.Status = transaction.Status;
        existingTransaction.GatewayReferenceId = transaction.GatewayReferenceId;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
      }

      return View(transaction);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
      if (id == null) return NotFound();
      var transaction = await _context.Transactions.FindAsync(id);
      if (transaction == null) return NotFound();
      return View(transaction);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
      var transaction = await _context.Transactions.FindAsync(id);
      if (transaction != null)
      {
        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();
      }
      return RedirectToAction(nameof(Index));
    }
  }
}
