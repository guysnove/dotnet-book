// PackageDemo: using a NuGet package (Humanizer.Core) in an endpoint
using Humanizer;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// GET /wait/90 → how long the wait is, in friendly words
app.MapGet("/wait/{minutes:int}", (int minutes) =>
    $"Your table will be ready in {TimeSpan.FromMinutes(minutes).Humanize(2)}.");

// GET /items/3 → "3 items", GET /items/1 → "1 item"
app.MapGet("/items/{count:int}", (int count) => $"You ordered {"item".ToQuantity(count)}.");

app.Run();
