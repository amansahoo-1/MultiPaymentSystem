using Microsoft.Extensions.Configuration;
using MultiPaymentSystem.Models;
using Stripe.Checkout;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MultiPaymentSystem.Services
{
  public class StripePaymentService : IPaymentService
  {
    private readonly IConfiguration _config;

    public StripePaymentService(IConfiguration config)
    {
      _config = config;
      Stripe.StripeConfiguration.ApiKey = _config["PaymentSettings:StripeSecretKey"];
    }

    public async Task<string> ProcessPaymentAsync(
        PaymentTransaction transaction,
        string successUrl,
        string cancelUrl)
    {
      var options = new SessionCreateOptions
      {
        PaymentMethodTypes = new List<string> { "card" },
        LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = transaction.Currency.ToLower(),
                            UnitAmount = (long)(transaction.Amount * 100),
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"Order {transaction.Id}"
                            }
                        },
                        Quantity = 1
                    }
                },
        Mode = "payment",
        SuccessUrl = successUrl + "?session_id={CHECKOUT_SESSION_ID}",
        CancelUrl = cancelUrl,
        ClientReferenceId = transaction.Id.ToString()
      };

      var service = new SessionService();
      var session = await service.CreateAsync(options);

      transaction.GatewayReferenceId = session.Id;

      return session.Url;
    }
  }
}
