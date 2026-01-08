using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_Krestine.Models;

namespace MVC_Krestine.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult testAuth()
    {
        User.Claims.ToList().ForEach(c => System.Console.WriteLine($"Type: {c.Type}  -  Value: {c.Value}"));

        return Content("my age");
    }
    public IActionResult Index()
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
