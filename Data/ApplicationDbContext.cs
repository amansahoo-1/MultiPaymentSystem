using Microsoft.EntityFrameworkCore;
using MultiPaymentSystem.Models;

namespace MultiPaymentSystem.Data
{
  public class ApplicationDbContext : DbContext
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<PaymentTransaction> Transactions { get; set; } = null!;
    public DbSet<AdminUser> AdminUsers { get; set; } = null!;
  }
}
