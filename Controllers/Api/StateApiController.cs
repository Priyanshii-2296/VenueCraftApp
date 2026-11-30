using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VenueCraftApp.Data;
using VenueCraftApp.Models;
using VenueCraftApp.Services;
namespace VenueCraftApp.Controllers.Api;

/// <summary>Loads/saves the dashboard data. Participant & Administrator: own events (read/write). Viewer: all events (read-only).</summary>
[ApiController, Authorize, Route("api/state")]
public class StateApiController : ControllerBase
{
    private readonly UserRepository _users; private readonly EventRepository _events; private readonly AuditRepository _audit;
    public StateApiController(UserRepository users, EventRepository events, AuditRepository audit) { _users = users; _events = events; _audit = audit; }

    [HttpGet]
    public IActionResult Get()
    {
        var uid = AuthHelper.UserId(User);
        var u = _users.GetById(uid);
        if (u == null) return Unauthorized();
        var list = u.Role == Roles.Viewer ? _events.LoadAll() : _events.LoadForOwner(uid);
        if (list.Count == 0 && u.Role != Roles.Viewer)
        {
            _events.SyncOwnerEvents(uid, new[] { EventRepository.Blank("My First Event") });
            list = _events.LoadForOwner(uid);
        }
        return Ok(new { user = new { name = u.FullName, email = u.Email, role = u.Role, readOnly = u.Role == Roles.Viewer }, events = list });
    }

    [HttpPut]
    public IActionResult Put([FromBody] StateDto state)
    {
        var uid = AuthHelper.UserId(User);
        var u = _users.GetById(uid);
        if (u == null) return Unauthorized();
        if (u.Role == Roles.Viewer) return StatusCode(403, new { error = "View-only account: changes are not saved." });
        var errors = EventValidator.Validate(state?.Events);
        if (errors.Count > 0) return BadRequest(new { error = errors[0], errors });
        var map = _events.SyncOwnerEvents(uid, state!.Events);
        return Ok(new { map = map.ToDictionary(k => k.Key.ToString(), v => v.Value) });
    }
}
