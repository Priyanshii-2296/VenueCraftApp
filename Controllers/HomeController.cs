using Microsoft.AspNetCore.Mvc;
namespace VenueCraftApp.Controllers;
public class HomeController : Controller {
    public IActionResult Index() { return View(); }
}