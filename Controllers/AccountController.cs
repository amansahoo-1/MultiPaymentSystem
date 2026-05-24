using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiPaymentSystem.Data;
using MultiPaymentSystem.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MultiPaymentSystem.Controllers
{
  public class AccountController : Controller
  {
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _config;

    // Update constructor to accept IConfiguration
    public AccountController(ApplicationDbContext db, IConfiguration config)
    {
      _db = db;
      _config = config;
    }

    [HttpGet]
    public IActionResult Signup() => View();

    [HttpPost]
    public async Task<IActionResult> Signup(string email, string password, string inviteCode)
    {
      // 1. Fetch the code from appsettings
      var expectedCode = _config["AdminInviteCode"];

      // DEBUGGING: If either is null, or if they don't match after removing spaces
      if (string.IsNullOrWhiteSpace(inviteCode) || string.IsNullOrWhiteSpace(expectedCode) || inviteCode.Trim() != expectedCode.Trim())
      {
        // This will print exactly what the server is seeing to the screen so you can spot the mismatch
        ViewBag.Error = "Invalid Admin Registration Code.";
        return View();
      }

      // 2. Check if email exists
      if (await _db.AdminUsers.AnyAsync(u => u.Email == email))
      {
        ViewBag.Error = "Email already exists.";
        return View();
      }

      // 3. Create the user
      var user = new AdminUser
      {
        Email = email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
      };

      _db.AdminUsers.Add(user);
      await _db.SaveChangesAsync();

      return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
      var user = await _db.AdminUsers
          .FirstOrDefaultAsync(u => u.Email == email);

      if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
      {
        ViewBag.Error = "Invalid email or password.";
        return View();
      }

      var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Email, user.Email)
            };

      var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
      var principal = new ClaimsPrincipal(identity);

      await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

      return RedirectToAction("Index", "Transactions");
    }

    [HttpGet] // standard pattern
    public async Task<IActionResult> Logout()
    {
      await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
      return RedirectToAction("Index", "Home");
    }
  }
}
