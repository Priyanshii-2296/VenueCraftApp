using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VenueCraftApp.Data;
using VenueCraftApp.Models;
using VenueCraftApp.Services;
namespace VenueCraftApp.Controllers;

[Authorize]
public class ExportController : Controller
{
    private readonly EventRepository _events; private readonly PdfService _pdf; private readonly AuditRepository _audit;
    public ExportController(EventRepository events, PdfService pdf, AuditRepository audit) { _events = events; _pdf = pdf; _audit = audit; }

    // GET /Export/FloorPlan/5  -> PDF. Owner, Administrator and Viewer may export; other participants may not.
    [HttpGet]
    public IActionResult FloorPlan(int id)
    {
        var owner = _events.GetOwnerId(id);
        if (owner == null) return NotFound();
        var uid = AuthHelper.UserId(User);
        if (owner != uid && AuthHelper.Role(User) == Roles.Participant) return Forbid();
        var ev = _events.LoadOne(id);
        if (ev == null) return NotFound();
        _audit.Log(uid, "ExportPdf", $"event {id}");
        var safe = new string(ev.Name.Where(char.IsLetterOrDigit).ToArray());
        return File(_pdf.FloorPlan(ev), "application/pdf", $"{(safe == "" ? "event" : safe)}-floorplan.pdf");
    }
}
