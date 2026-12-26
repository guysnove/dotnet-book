// Independent practice solutions: A (greetings and a price converter) and B (a small JSON API)
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Practice A
app.MapGet("/greet", (string? name) =>
    string.IsNullOrWhiteSpace(name) ? "Hello, stranger!" : $"Hello, {name.Trim()}!");

app.MapGet("/cents/{euros:decimal}", (decimal euros) =>
    euros < 0 ? Results.BadRequest("A price can't be negative.") : Results.Ok(new { euros, cents = (int)Math.Round(euros * 100) }));

// Practice B
var cakes = new[] { "Sponge", "Lemon tart", "Carrot cake" };

app.MapGet("/api/cakes", () => cakes);

app.MapGet("/api/cakes/{index:int}", (int index) =>
    index >= 0 && index < cakes.Length ? Results.Ok(cakes[index]) : Results.NotFound($"There are only {cakes.Length} cakes (0 to {cakes.Length - 1})."));

app.Run();
