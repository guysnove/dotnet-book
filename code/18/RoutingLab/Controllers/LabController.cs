using Microsoft.AspNetCore.Mvc;

namespace RoutingLab.Controllers;

[Route("lab")]
public class LabController : Controller
{
    // Where does each value come from?
    // GET /lab/bind/7?sort=due
    [HttpGet("bind/{id:int}")]
    public IActionResult Bind([FromRoute] int id,
                              [FromQuery] string? sort,
                              [FromHeader(Name = "User-Agent")] string? agent)
    {
        return Content($"id (from the route): {id}\n" +
                       $"sort (from the query string): {sort ?? "(none)"}\n" +
                       $"User-Agent (from a header): {agent}");
    }

    // Everything about the current request, from HttpContext
    // GET /lab/context?x=1
    [HttpGet("context")]
    public IActionResult Context()
    {
        var request = HttpContext.Request;
        var lines = new List<string>
        {
            $"Method:       {request.Method}",
            $"Scheme:       {request.Scheme}",
            $"Host:         {request.Host}",
            $"Path:         {request.Path}",
            $"QueryString:  {request.QueryString}",
            $"Headers:      {request.Headers.Count}",
            $"Route values: {string.Join(", ", RouteData.Values.Select(v => $"{v.Key}={v.Value}"))}",
        };
        Response.Headers["X-Lab"] = "set by LabController";
        return Content(string.Join("\n", lines));
    }

    // Every value in the query string, and a repeated key bound to an array.
    // GET /lab/query?tag=tea&tag=cake&name=Ana%20Lee
    [HttpGet("query")]
    public IActionResult Query([FromQuery] string[] tag)
    {
        var lines = Request.Query.Select(q => $"{q.Key} = [{string.Join(", ", q.Value.ToArray())}]").ToList();
        lines.Add($"tag, bound to string[]: {tag.Length} values");
        return Content(string.Join("\n", lines));
    }

    // Two actions with the same address: a mistake on purpose.
    [HttpGet("same")]
    public IActionResult First() => Content("first");

    [HttpGet("same")]
    public IActionResult Second() => Content("second");

    // An exception on purpose, to compare Development and Production.
    [HttpGet("crash")]
    public IActionResult Crash()
    {
        throw new InvalidOperationException("Something went wrong, on purpose.");
    }
}
