using Microsoft.AspNetCore.Mvc;

namespace RoutingLab.Controllers;

// Which route wins? A fixed word, or a parameter that could match anything?
[Route("items")]
public class ItemsController : Controller
{
    [HttpGet("{name}")]
    public IActionResult Item(string name) => Content($"item: {name}");

    [HttpGet("special")]
    public IActionResult Special() => Content("the special offer");
}
