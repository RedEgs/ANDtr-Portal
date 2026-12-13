using ANDtr.Models;
using Microsoft.AspNetCore.Mvc;

namespace ANDtr.Controllers;

public class HomeController : Controller
{
    // GET /  or  /Home/Index  ->  renders Views/Home/Index.cshtml
    public IActionResult Index()
    {
        // A logged-in employee has no use for the Login / Sign Up page - take them to the viewer
        if (User.IsInRole(Roles.Employee))
        {
            return RedirectToAction("Index", "Employee");
        }
        return View();
    }

    // /Home/Error  ->  shown for crashes (outside Development) and for 404s etc. (set up in Program.cs)
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode = null)
    {
        ViewData["StatusCode"] = statusCode;
        return View();
    }
}
