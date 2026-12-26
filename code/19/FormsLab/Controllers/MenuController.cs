using Microsoft.AspNetCore.Mvc;
using FormsLab.Models;

namespace FormsLab.Controllers;

// A GET form: the filter's values arrive in the query string, and are bound and validated the same way.
[Route("menu")]
public class MenuController : Controller
{
    private static readonly (string Name, decimal Price, bool Vegetarian)[] Items =
        [("Coffee", 2.20m, true), ("Tea", 1.80m, true), ("Cake", 3.75m, true), ("Ham sandwich", 4.50m, false)];

    [HttpGet("")]
    public IActionResult Index([FromQuery] MenuFilter filter)
    {
        var items = Items.AsEnumerable();
        if (ModelState.IsValid)
        {
            if (filter.MaxPrice is decimal max) items = items.Where(i => i.Price <= max);
            if (filter.VegetarianOnly) items = items.Where(i => i.Vegetarian);
        }
        ViewData["Items"] = items.Select(i => $"{i.Name}: €{i.Price:0.00}").ToList();
        return View(filter);
    }
}
