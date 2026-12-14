using ANDtr.Models;
using Microsoft.AspNetCore.Mvc;

namespace ANDtr.Controllers;

public class HomeController : Controller
{
    // GET /  or  /Home/Index  ->  renders Views/Home/Index.cshtml
    public IActionResult Index()
    {
        // Logged-in users have no use for the Login / Sign Up page - take them to their own start page
        if (User.IsInRole(Roles.Employee))
        {
            return RedirectToAction("Index", "Employee");
        }
        if (User.IsInRole(Roles.Customer))
        {
            return RedirectToAction("Index", "Customer");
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
