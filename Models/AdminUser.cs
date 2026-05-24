using System.ComponentModel.DataAnnotations;

namespace MultiPaymentSystem.Models
{
  public class AdminUser
  {
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;
  }
}
