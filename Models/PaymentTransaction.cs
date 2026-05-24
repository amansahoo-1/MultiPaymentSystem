using System.ComponentModel.DataAnnotations;

namespace MultiPaymentSystem.Models
{
  public class PaymentTransaction
  {
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public decimal Amount { get; set; }

    [Required]
    public string Currency { get; set; } = "INR";

    [Required]
    public string PaymentMethod { get; set; } = string.Empty; // "Stripe", "PayPal", "UPI", "Cash"

    [Required]
    public string Status { get; set; } = "Pending"; // "Pending", "Completed", "Failed"

    public string? GatewayReferenceId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  }
}
