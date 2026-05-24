using MultiPaymentSystem.Models;
using System.Threading.Tasks;

namespace MultiPaymentSystem.Services
{
  public class CashPaymentService : IPaymentService
  {
    public Task<string> ProcessPaymentAsync(
        PaymentTransaction transaction,
        string successUrl,
        string cancelUrl)
    {
      // For cash, redirect straight to success; status stays "Pending" until manually confirmed
      string finalSuccessUrl = $"{successUrl}?cash_reference={transaction.Id}";

      return Task.FromResult(finalSuccessUrl);
    }
  }
}
