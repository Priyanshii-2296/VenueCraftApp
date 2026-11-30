using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using VenueCraftApp.Models;
namespace VenueCraftApp.Services;

public static class AuthHelper
{
    public static ClaimsPrincipal Principal(User u) => new(new ClaimsIdentity(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()), new Claim(ClaimTypes.Name, u.FullName),
        new Claim(ClaimTypes.Email, u.Email), new Claim(ClaimTypes.Role, u.Role)
    }, CookieAuthenticationDefaults.AuthenticationScheme));

    public static Task SignIn(HttpContext http, User u) =>
        http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, Principal(u),
            new AuthenticationProperties { IsPersistent = false, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

    public static int UserId(ClaimsPrincipal p) => int.Parse(p.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public static string Role(ClaimsPrincipal p) => p.FindFirstValue(ClaimTypes.Role) ?? Roles.Viewer;
}
