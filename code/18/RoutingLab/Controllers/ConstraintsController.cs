using Microsoft.AspNetCore.Mvc;

namespace RoutingLab.Controllers;

// Attribute routing: every address is written on the action itself.
[Route("c")]
public class ConstraintsController : Controller
{
    [HttpGet("int/{id:int}")]                 // whole numbers only
    public IActionResult Int(int id) => Content($"int: {id}");

    [HttpGet("range/{n:range(1,10)}")]        // 1 to 10
    public IActionResult Range(int n) => Content($"range: {n}");

    [HttpGet("alpha/{name:alpha}")]           // letters a-z only
    public IActionResult Alpha(string name) => Content($"alpha: {name}");

    [HttpGet("code/{code:length(3)}")]        // exactly 3 characters
    public IActionResult Code(string code) => Content($"code: {code}");

    [HttpGet("date/{day:datetime}")]          // something that parses as a date
    public IActionResult Date(DateTime day) => Content($"date: {day:dddd d MMMM yyyy}");

    [HttpGet("optional/{word?}")]             // may be left out
    public IActionResult Optional(string? word) => Content($"optional: {word ?? "(none)"}");

    [HttpGet("default/{word=hello}")]         // a default value
    public IActionResult Default(string word) => Content($"default: {word}");

    [HttpGet("docs/{*path}")]                 // catch-all: the rest of the path
    public IActionResult Docs(string? path) => Content($"docs: {path}");
}
