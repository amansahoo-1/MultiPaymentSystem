using System;
using Microsoft.Extensions.DependencyInjection;

namespace MultiPaymentSystem.Services
{
  public interface IPaymentServiceFactory
  {
    IPaymentService GetPaymentService(string paymentMethod);
  }

  public class PaymentServiceFactory : IPaymentServiceFactory
  {
    private readonly IServiceProvider _serviceProvider;

    public PaymentServiceFactory(IServiceProvider serviceProvider)
    {
      _serviceProvider = serviceProvider;
    }

    public IPaymentService GetPaymentService(string paymentMethod)
    {
      return paymentMethod switch
      {
        "Stripe" => _serviceProvider.GetRequiredService<StripePaymentService>(),
        "UPI" => _serviceProvider.GetRequiredService<UpiPaymentService>(),
        "RazorPay" => _serviceProvider.GetRequiredService<RazorpayPaymentService>(),
        "Razorpay" => _serviceProvider.GetRequiredService<RazorpayPaymentService>(),
        "Cash" => _serviceProvider.GetRequiredService<CashPaymentService>(),
        _ => throw new NotSupportedException($"Payment method '{paymentMethod}' is not supported.")
      };
    }
  }
}
