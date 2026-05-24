using MultiPaymentSystem.Models;
using System.Threading.Tasks;

namespace MultiPaymentSystem.Services
{
  public interface IPaymentService
  {
    Task<string> ProcessPaymentAsync(PaymentTransaction transaction, string successUrl, string cancelUrl);
  }
}
