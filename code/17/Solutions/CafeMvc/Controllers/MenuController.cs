using Microsoft.AspNetCore.Mvc;
using CafeMvc.Models;

namespace CafeMvc.Controllers;

public class MenuController : Controller
{
    // The same items as Sunny Café's menu page. (Static: one list for the whole app.)
    private static readonly List<MenuItem> Items =
    [
        new() { Id = 1, Name = "Coffee", Size = "250 ml", Price = 2.20m, Vegetarian = true },
        new() { Id = 2, Name = "Tea", Size = "300 ml", Price = 1.80m, Vegetarian = true },
        new() { Id = 3, Name = "Cake", Size = "one slice", Price = 3.75m, Vegetarian = true },
        new() { Id = 4, Name = "Ham sandwich", Size = "one round", Price = 4.50m, Vegetarian = false },
    ];

    // GET /Menu
    public IActionResult Index()
    {
        return View(Items);
    }

    // GET /Menu/Details/3
    public IActionResult Details(int id)
    {
        var item = Items.FirstOrDefault(i => i.Id == id);
        if (item is null)
        {
            return NotFound();
        }
        return View(item);
    }
}
