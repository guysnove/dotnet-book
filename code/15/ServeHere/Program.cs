// ServeHere: serves this chapter's code folder at http://localhost:5090
// Usage, from the code folder:  dotnet run --project ServeHere
// Then open, for example, http://localhost:5090/FetchMenu/
// It also answers POST /echo, for the SendOrder example.
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5090");
builder.Logging.ClearProviders();
var app = builder.Build();

// dotnet run starts in the project's own folder, so serve the folder above it
string folder = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, ".."));
var files = new PhysicalFileProvider(folder);
app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
app.UseStaticFiles(new StaticFileOptions { FileProvider = files });

// POST /echo: prints the JSON it receives, and sends back a small JSON reply
app.MapPost("/echo", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    string body = await reader.ReadToEndAsync();
    Console.WriteLine($"POST /echo received: {body}");
    return Results.Json(new { received = true, length = body.Length, at = DateTime.Now.ToString("HH:mm:ss") });
});

Console.WriteLine($"Serving {folder}");
Console.WriteLine("Open http://localhost:5090/FetchMenu/ (or any other folder). Press Ctrl+C to stop.");
app.Run();
