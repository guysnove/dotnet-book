// Sunny Café's first web application: a few endpoints
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var menu = new List<MenuItem>
{
    new(1, "Coffee", 2.20m, true),
    new(2, "Tea", 1.80m, true),
    new(3, "Bacon roll", 4.50m, false),
    new(4, "Lemon tart", 3.50m, true),
};

app.MapGet("/", () => "Welcome to Sunny Café!");

app.MapGet("/menu", () => menu);

app.MapGet("/menu/{id:int}", (int id) =>
{
    MenuItem? item = menu.FirstOrDefault(m => m.Id == id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapGet("/menu/vegetarian", () => menu.Where(m => m.Vegetarian));

app.MapGet("/menu/under/{price:decimal}", (decimal price) => menu.Where(m => m.Price < price).Select(m => m.Name));

app.MapGet("/hello/{name}", (string name) => $"Hello, {name}! Your table is ready.");

app.MapGet("/search", (string? q) =>
{
    if (string.IsNullOrWhiteSpace(q))
    {
        return Results.BadRequest("Please give a search word, like /search?q=tea");
    }
    var found = menu.Where(m => m.Name.Contains(q, StringComparison.OrdinalIgnoreCase));
    return Results.Ok(found);
});

app.MapGet("/page", () => Results.Content(
    "<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>Sunny Café</title></head>" +
    "<body><h1>Sunny Café</h1><p>This HTML was made by C#.</p></body></html>", "text/html"));

app.Run();

record MenuItem(int Id, string Name, decimal Price, bool Vegetarian);
