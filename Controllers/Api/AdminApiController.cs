using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VenueCraftApp.Data;
using VenueCraftApp.Models;
using VenueCraftApp.Services;
namespace VenueCraftApp.Controllers.Api;

[ApiController, Authorize(Roles = Roles.Administrator), Route("api/admin")]
public class AdminApiController : ControllerBase
{
    private readonly UserRepository _users; private readonly EventRepository _events; private readonly AuditRepository _audit;
    public AdminApiController(UserRepository users, EventRepository events, AuditRepository audit) { _users = users; _events = events; _audit = audit; }

    [HttpGet("users")] public IActionResult Users() => Ok(_users.ListWithCounts());
    [HttpGet("audit")] public IActionResult Audit() => Ok(_audit.Recent(50));
    [HttpGet("stats")] public IActionResult Stats() => Ok(new { users = _users.Count(), admins = _users.CountAdmins(), events = _events.CountAll() });

    [HttpPut("users/{id:int}/role")]
    public IActionResult SetRole(int id, [FromBody] RoleRequest req)
    {
        if (req.Role == null || !Roles.All.Contains(req.Role)) return BadRequest(new { error = "Role must be Administrator, Participant or Viewer." });
        var target = _users.GetById(id);
        if (target == null) return NotFound();
        if (target.Role == Roles.Administrator && req.Role != Roles.Administrator && _users.CountAdmins() <= 1)
            return BadRequest(new { error = "Cannot demote the last administrator." });
        _users.UpdateRole(id, req.Role);
        _audit.Log(AuthHelper.UserId(User), "RoleChange", $"{target.Email} -> {req.Role}");
        return Ok(new { ok = true });
    }

    [HttpDelete("users/{id:int}")]
    public IActionResult Delete(int id)
    {
        if (id == AuthHelper.UserId(User)) return BadRequest(new { error = "You cannot delete your own account." });
        var target = _users.GetById(id);
        if (target == null) return NotFound();
        _users.Delete(id);   // events cascade-delete
        _audit.Log(AuthHelper.UserId(User), "UserDeleted", target.Email);
        return Ok(new { ok = true });
    }
}
