using Microsoft.AspNetCore.Mvc;
using VenueCraftApp.Data;
using VenueCraftApp.Services;
namespace VenueCraftApp.Controllers;

public class AccountController : Controller
{
    private readonly UserRepository _users; private readonly AuditRepository _audit; private readonly LoginThrottle _throttle;
    public AccountController(UserRepository users, AuditRepository audit, LoginThrottle throttle) { _users = users; _audit = audit; _throttle = throttle; }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        return View();
    }

    // Non-JavaScript fallback; the page itself signs in through /api/auth/login.
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var key = (email ?? "").Trim().ToLowerInvariant();
        var u = _throttle.IsLocked(key) ? null : _users.GetByEmail(key);
        if (u != null && PasswordHasher.Verify(password ?? "", u.PasswordHash))
        {
            _throttle.Reset(key);
            await AuthHelper.SignIn(HttpContext, u);
            _audit.Log(u.Id, "Login");
            return RedirectToAction("Index", "Dashboard");
        }
        if (!_throttle.IsLocked(key)) _throttle.Fail(key);
        ViewBag.ErrorMessage = "Invalid email or password.";
        return View();
    }
}
