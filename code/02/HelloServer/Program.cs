// A tiny web server. It waits for HTTP requests and sends back responses.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("<h1>Hello from a web server!</h1>", "text/html"));
app.MapGet("/time", () => $"The server's clock says {DateTime.UtcNow:HH:mm} UTC");

app.Run("http://localhost:5050");
