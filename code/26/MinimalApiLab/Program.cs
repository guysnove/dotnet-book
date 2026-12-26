// MinimalApiLab (Chapter 26): a small café menu API, written as a "minimal API":
// no controllers: each endpoint is a Map... call with a lambda.
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

// .NET 10: check [Required], [Range] and friends on minimal API parameters.
builder.Services.AddValidation();
// Errors as ProblemDetails JSON, like [ApiController] does.
builder.Services.AddProblemDetails();

var app = builder.Build();

// The "database": a list in memory. It empties every time the app stops.
var menu = new List<MenuItem>
{
    new(1, "Espresso", 2.20m),
    new(2, "Cappuccino", 3.10m),
    new(3, "Croissant", 2.50m),
};

// The simplest endpoint: return any object, and it's sent as JSON with 200 OK.
app.MapGet("/", () => new { Cafe = "Bean There", Items = menu.Count });

// A route group: every endpoint below starts with /menu.
var group = app.MapGroup("/menu");

// GET /menu  all items, or only those up to a price: /menu?max=3
group.MapGet("/", (decimal? max) =>
    max is null ? menu : menu.Where(m => m.Price <= max).ToList());

// GET /menu/2  TypedResults: the return type lists every possible answer.
group.MapGet("/{id:int}", Results<Ok<MenuItem>, NotFound> (int id) =>
{
    var item = menu.FirstOrDefault(m => m.Id == id);
    return item is null ? TypedResults.NotFound() : TypedResults.Ok(item);
});

// POST /menu  with a JSON body; validated before this code runs.
group.MapPost("/", Created<MenuItem> (NewMenuItem input) =>
{
    var item = new MenuItem(menu.Max(m => m.Id) + 1, input.Name!, input.Price);
    menu.Add(item);
    return TypedResults.Created($"/menu/{item.Id}", item);
});

// DELETE /menu/2
group.MapDelete("/{id:int}", Results<NoContent, NotFound> (int id) =>
    menu.RemoveAll(m => m.Id == id) > 0 ? TypedResults.NoContent() : TypedResults.NotFound());

app.Run();

// What the API sends.
public record MenuItem(int Id, string Name, decimal Price);

// What a client may send to add an item: only these two fields, with rules.
// public: with a plain "record" here (internal), AddValidation silently checked nothing. Tested in Chapter 26.
public record NewMenuItem(
    [Required, StringLength(40, MinimumLength = 2)] string? Name,
    [Range(0.5, 50)] decimal Price);
