using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AdornersERP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging; // Added for ILogger

namespace AdornersERP.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger; // Added

    public HomeController(ILogger<HomeController> logger) // Added
    {
        _logger = logger;
    }

    public IActionResult Index() // Modified
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Dashboard");
        }
        return RedirectToAction("Login");
    }

    [HttpGet] // Added
    public IActionResult Login() // Added
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Dashboard");
        }
        return View();
    }

    [Authorize] // Added
    public IActionResult Dashboard() // Added
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
