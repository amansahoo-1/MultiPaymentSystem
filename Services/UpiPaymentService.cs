using MultiPaymentSystem.Models;
using System.Threading.Tasks;

namespace MultiPaymentSystem.Services
{
  public class UpiPaymentService : IPaymentService
  {
    public Task<string> ProcessPaymentAsync(
        PaymentTransaction transaction,
        string successUrl,
        string cancelUrl)
    {
      string payeeAddress = "testing@upi";
      string payeeName = "Testing Store";
      string transactionRef = transaction.Id.ToString();
      string amount = transaction.Amount.ToString("100.00");
      string currency = "INR";

      // Construct the standard UPI deep link
      string upiString = $"upi://pay?pa={payeeAddress}&pn={payeeName}&tr={transactionRef}&am={amount}&cu={currency}";

      return Task.FromResult(upiString);
    }
  }
}
