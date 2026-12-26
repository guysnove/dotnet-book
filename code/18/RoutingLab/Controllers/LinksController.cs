using Microsoft.AspNetCore.Mvc;

namespace RoutingLab.Controllers;

// Routing in reverse: asking for addresses instead of typing them.
[Route("links")]
public class LinksController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        var lines = new List<string>
        {
            $"Home/Index:          {Url.Action("Index", "Home")}",
            $"Home/Privacy:        {Url.Action("Privacy", "Home")}",
            $"Blog/Post:           {Url.Action("Post", "Blog", new { year = 2026, month = 11, slug = "opening-day" })}",
            $"route 'blog':        {Url.RouteUrl("blog", new { year = 2026, month = 12, slug = "winter-menu" })}",
            $"Constraints/Int:     {Url.Action("Int", "Constraints", new { id = 5 })}",
            $"Lab/Bind + sort:     {Url.Action("Bind", "Lab", new { id = 7, sort = "due" })}",
            $"Constraints/Int, id='abc': {Url.Action("Int", "Constraints", new { id = "abc" }) ?? "(null: no route fits)"}",
        };
        return Content(string.Join("\n", lines));
    }
}
