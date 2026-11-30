using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using VenueCraftApp.Data;
using VenueCraftApp.Models;
using VenueCraftApp.Services;
namespace VenueCraftApp.Controllers.Api;

[ApiController, Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly UserRepository _users; private readonly EventRepository _events; private readonly AuditRepository _audit; private readonly LoginThrottle _throttle;
    public AuthApiController(UserRepository users, EventRepository events, AuditRepository audit, LoginThrottle throttle)
    { _users = users; _events = events; _audit = audit; _throttle = throttle; }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        var name = (req.FullName ?? "").Trim(); var email = (req.Email ?? "").Trim().ToLowerInvariant(); var pass = req.Password ?? "";
        if (name.Length < 2 || name.Length > 100) return BadRequest(new { error = "Please enter your full name." });
        if (email.Length > 254 || !EventValidator.Email.IsMatch(email)) return BadRequest(new { error = "Please enter a valid email address." });
        if (pass.Length < 6 || pass.Length > 100) return BadRequest(new { error = "Password must be at least 6 characters." });
        if (_users.EmailExists(email)) return Conflict(new { error = "That email is already registered. Please log in." });
        int id;
        try { id = _users.Create(name, email, PasswordHasher.Hash(pass), Roles.Participant); }   // self-registration is always Participant
        catch (System.Data.Common.DbException) { return Conflict(new { error = "That email is already registered. Please log in." }); }
        _events.SyncOwnerEvents(id, new[] { EventRepository.Blank("My First Event") });
        _audit.Log(id, "Register", email);
        await AuthHelper.SignIn(HttpContext, _users.GetById(id)!);
        return Ok(new { ok = true });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var email = (req.Email ?? "").Trim().ToLowerInvariant();
        if (_throttle.IsLocked(email)) return StatusCode(429, new { error = "Too many failed attempts. Try again in a few minutes." });
        var u = _users.GetByEmail(email);
        if (u == null || !PasswordHasher.Verify(req.Password ?? "", u.PasswordHash))
        {
            _throttle.Fail(email);
            _audit.Log(u?.Id, "LoginFailed", email);
            return Unauthorized(new { error = "Invalid email or password." });
        }
        _throttle.Reset(email);
        await AuthHelper.SignIn(HttpContext, u);
        _audit.Log(u.Id, "Login");
        return Ok(new { ok = true });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (User.Identity?.IsAuthenticated == true) _audit.Log(AuthHelper.UserId(User), "Logout");
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { ok = true });
    }
}
