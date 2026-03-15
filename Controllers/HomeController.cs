using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_webapp.Models;

namespace dotnet_webapp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [Route("About")]
    public IActionResult About()
    {
        return View();
    }

    [Route("Privacy")]
    public IActionResult Privacy()
    {
        return View();
    } 

    [Route("Contact")]
    public IActionResult Contact()
    {
        return View();
    } 

    [HttpPost("Contact")]
    public IActionResult Contact(string name, string email, string message)
    {
        // TODO: save to DB, send email, etc.
        ViewData["Success"] = $"Thanks, {name}! Your message was received.";
        return View();
    }

    [Route("Error/{statusCode?}")]
    public IActionResult Error(int? statusCode)
    {
        ViewData["StatusCode"] = statusCode ?? 500;

        ViewData["Message"] = statusCode switch
        {
            404 => "Page not found.",
            403 => "Access denied.",
            500 => "Internal server error.",
            _   => "An unexpected error occurred."
        };

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
