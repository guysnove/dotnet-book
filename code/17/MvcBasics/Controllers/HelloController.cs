using Microsoft.AspNetCore.Mvc;
using MvcBasics.Models;

namespace MvcBasics.Controllers;

// A controller is a class whose name ends in "Controller".
// Each public method is an "action": it answers one kind of request.
public class HelloController : Controller
{
    // GET /Hello  (Index is the default action)
    public IActionResult Index()
    {
        return Content("Hello from a controller!");
    }

    // GET /Hello/Greet?name=Ana  or  /Hello/Greet/3
    public IActionResult Greet(string? name, int? id)
    {
        var greeting = new Greeting
        {
            Name = string.IsNullOrWhiteSpace(name) ? "friend" : name,
            Times = id ?? 1
        };
        return View(greeting);          // finds Views/Hello/Greet.cshtml
    }

    // GET /Hello/Menu  returns JSON data
    public IActionResult Menu()
    {
        var items = new[] { new { Name = "Coffee", Price = 2.20m }, new { Name = "Tea", Price = 1.80m } };
        return Json(items);
    }

    // GET /Hello/Item/2  -> a real item, or 404 Not Found
    public IActionResult Item(int id)
    {
        string[] cakes = ["Lemon tart", "Carrot cake", "Brownie"];
        if (id < 1 || id > cakes.Length)
        {
            return NotFound();
        }
        return Content($"Cake {id}: {cakes[id - 1]}");
    }

    // GET /Hello/Old  sends the browser somewhere else
    public IActionResult Old()
    {
        return RedirectToAction("Index");
    }

    // GET /Hello/Razor  a tour of Razor syntax
    public IActionResult Razor()
    {
        ViewData["Title"] = "Razor tour";
        return View();
    }

    // GET /Hello/Missing  a mistake on purpose: there is no Missing.cshtml
    public IActionResult Missing()
    {
        return View();
    }
}
