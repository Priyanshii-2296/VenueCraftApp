using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VenueCraftApp.Models;
namespace VenueCraftApp.Controllers;

[Authorize(Roles = Roles.Administrator)]
public class AdminController : Controller
{
    public IActionResult Index() { return View(); }
}
