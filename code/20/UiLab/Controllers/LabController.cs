using Microsoft.AspNetCore.Mvc;
using UiLab.Models;

namespace UiLab.Controllers;

[Route("lab")]
public class LabController : Controller
{
    // A partial used twice, with for="…": the field names get a prefix.
    [HttpGet("addresses")]
    public IActionResult Addresses() => View(new Delivery { Name = "Ana" });

    [HttpPost("addresses")]
    public IActionResult Addresses(Delivery delivery) =>
        Content($"Home: {delivery.Home.Street}, {delivery.Home.Town}\nWork: {delivery.Work.Street}, {delivery.Work.Town}");

    // A partial given extra values through view-data.
    [HttpGet("badges")]
    public IActionResult Badges() => View();

    // Display templates: one way to show a type, everywhere.
    [HttpGet("cakes")]
    public IActionResult Cakes() => View(new List<Cake>
    {
        new() { Name = "Lemon tart", Price = 3.75m, BakedOn = new DateOnly(2026, 11, 7) },
        new() { Name = "Carrot cake", Price = 3.50m, BakedOn = new DateOnly(2026, 11, 6) },
    });

    // Tag helpers that change existing elements, or wrap content.
    [HttpGet("helpers")]
    public IActionResult Helpers() => View();

    // A view component's HTML on its own: for JavaScript to fetch.
    [HttpGet("weather")]
    public IActionResult Weather() => ViewComponent("Weather", new { town = "Brighton" });

    // Mistakes on purpose
    [HttpGet("missing-partial")]
    public IActionResult MissingPartial() => View();

    [HttpGet("missing-section")]
    public IActionResult MissingSection() => View();

    [HttpGet("missing-component-view")]
    public IActionResult MissingComponentView() => View();
}

[Route("admin")]
public class AdminController : Controller
{
    // Uses a nested layout: _AdminLayout inside _Layout.
    [HttpGet("")]
    public IActionResult Index() => View();
}
