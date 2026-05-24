using Microsoft.Extensions.Configuration;
using MultiPaymentSystem.Models;
using Razorpay.Api;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MultiPaymentSystem.Services
{
  public class RazorpayPaymentService : IPaymentService
  {
    private readonly IConfiguration _config;

    public RazorpayPaymentService(IConfiguration config)
    {
      _config = config;
    }

    public async Task<string> ProcessPaymentAsync(
        PaymentTransaction transaction,
        string successUrl,
        string cancelUrl)
    {
      string keyId = _config["Razorpay:KeyId"];
      string keySecret = _config["Razorpay:KeySecret"];
      var client = new RazorpayClient(keyId, keySecret);

      // Amount must be in paise (₹1 = 100 paise)
      int amountInPaise = (int)(transaction.Amount * 100);

      var options = new Dictionary<string, object>
            {
                { "amount", amountInPaise },
                { "currency", "INR" },
                { "receipt", transaction.Id.ToString() }
            };

      // Razorpay returns an Order object
      var order = await Task.Run(() => client.Order.Create(options));

      // Save the REAL Razorpay Order ID (starts with "order_...")
      transaction.GatewayReferenceId = order["id"].ToString();

      // Redirect to a Razorpay UI view
      return $"/Payment/RazorpayCheckout?transactionId={transaction.Id}";
    }
  }
}
