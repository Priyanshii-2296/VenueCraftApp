using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using VenueCraftApp.Data;
using VenueCraftApp.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews()
    .AddJsonOptions(o => o.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString);

// Data layer (ADO.NET) + services
builder.Services.AddSingleton<Db>();
builder.Services.AddSingleton<UserRepository>();
builder.Services.AddSingleton<EventRepository>();
builder.Services.AddSingleton<AuditRepository>();
builder.Services.AddSingleton<DbInitializer>();
builder.Services.AddSingleton<LoginThrottle>();
builder.Services.AddSingleton<PdfService>();

// Cookie authentication + role-based authorization (Administrator / Participant / Viewer)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/Login";
    o.Cookie.Name = "VenueCraft.Auth";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
    // API calls get 401/403 instead of an HTML redirect
    o.Events.OnRedirectToLogin = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api")) ctx.Response.StatusCode = 401; else ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
    o.Events.OnRedirectToAccessDenied = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api")) ctx.Response.StatusCode = 403; else ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
    // Keep the role in the cookie in sync with the database; sign out deleted users.
    o.Events.OnValidatePrincipal = async ctx =>
    {
        var users = ctx.HttpContext.RequestServices.GetRequiredService<UserRepository>();
        var user = int.TryParse(ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? users.GetById(id) : null;
        if (user == null) { ctx.RejectPrincipal(); await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return; }
        if (user.Role != ctx.Principal!.FindFirstValue(ClaimTypes.Role)) { ctx.ReplacePrincipal(AuthHelper.Principal(user)); ctx.ShouldRenew = true; }
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();

// Create database/tables on first run
try { app.Services.GetRequiredService<DbInitializer>().Initialize(); }
catch (Exception ex)
{
    app.Logger.LogCritical(ex, "Could not initialise the SQL Server database. Check ConnectionStrings:DefaultConnection in appsettings.json and that SQL Server / LocalDB is running.");
    throw;
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
