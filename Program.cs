using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using MultiPaymentSystem.Data;
using MultiPaymentSystem.Services;
using MultiPaymentSystem.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register payment services
builder.Services.AddScoped<UpiPaymentService>();
builder.Services.AddScoped<StripePaymentService>();
// builder.Services.AddScoped<PayPalPaymentService>();
builder.Services.AddScoped<RazorpayPaymentService>();
builder.Services.AddScoped<CashPaymentService>();

// Register the factory (singleton lifetime is fine here)
// builder.Services.AddSingleton<IPaymentServiceFactory, PaymentServiceFactory>();
// Register the factory as Scoped so it can resolve other Scoped services
builder.Services.AddScoped<IPaymentServiceFactory, PaymentServiceFactory>();

// Add Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
      options.LoginPath = "/Account/Login";
      options.LogoutPath = "/Account/Logout";
      options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

var app = builder.Build();

// Configure middleware
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Transactions}/{action=Index}/{id?}");

app.Run();
