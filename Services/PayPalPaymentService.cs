using Microsoft.Extensions.Configuration;
using MultiPaymentSystem.Models;
using PayPalCheckoutSdk.Core;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MultiPaymentSystem.Services
{
  public class PayPalPaymentService : IPaymentService
  {
    private readonly IConfiguration _config;
    private readonly PayPalHttpClient _client;

    public PayPalPaymentService(IConfiguration config)
    {
      _config = config;

      // Set up the PayPal environment
      var clientId = _config["PaymentSettings:PayPalClientId"];
      var clientSecret = _config["PaymentSettings:PayPalClientSecret"];
      var environment = new SandboxEnvironment(clientId, clientSecret);
      _client = new PayPalHttpClient(environment);
    }

    public async Task<string> ProcessPaymentAsync(
        PaymentTransaction transaction,
        string successUrl,
        string cancelUrl)
    {
      var orderRequest = new OrderRequest
      {
        CheckoutPaymentIntent = "CAPTURE",
        PurchaseUnits = new List<PurchaseUnitRequest>
                {
                    new PurchaseUnitRequest
                    {
                        ReferenceId = transaction.Id.ToString(), // Link to your DB ID
                        AmountWithBreakdown = new AmountWithBreakdown
                        {
                            CurrencyCode = transaction.Currency == "INR"
                                ? "USD"  // PayPal sandbox often wants USD
                                : transaction.Currency,
                            Value = transaction.Amount.ToString("0.00")
                        }
                    }
                },
        ApplicationContext = new ApplicationContext
        {
          ReturnUrl = successUrl,
          CancelUrl = cancelUrl
        }
      };

      var request = new OrdersCreateRequest();
      request.Prefer("return=representation");
      request.RequestBody(orderRequest);

      // Execute the API call
      var response = await _client.Execute(request);
      var result = response.Result<Order>(); // PayPal returns Order object

      // Save PayPal Order ID to the transaction
      transaction.GatewayReferenceId = result.Id;

      // Find the approval link to redirect the user
      var approveLink = result.Links
          .FirstOrDefault(x => x.Rel == "approve")?.Href;

      return approveLink
          ?? throw new Exception("Could not retrieve PayPal approval URL.");
    }
  }
}
