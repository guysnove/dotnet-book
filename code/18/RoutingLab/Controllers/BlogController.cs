using Microsoft.AspNetCore.Mvc;

namespace RoutingLab.Controllers;

// Reached through the "blog" conventional route in Program.cs.
public class BlogController : Controller
{
    // GET /blog/2026/11/opening-day
    public IActionResult Post(int year, int month, string slug)
    {
        return Content($"Blog post '{slug}', from {month}/{year}");
    }
}
