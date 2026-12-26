var builder = WebApplication.CreateBuilder(args);

// Remembers who is making the current request: one object PER REQUEST.
builder.Services.AddScoped<CurrentVisitor>();

var app = builder.Build();

// Middleware: work out who the visitor is, and store it in CurrentVisitor.
// (A stand-in for signing in, which arrives in Chapter 25.)
app.Use(async (context, next) =>
{
    var visitor = context.RequestServices.GetRequiredService<CurrentVisitor>();
    visitor.Name = context.Request.Query["name"].ToString();
    await next(context);
});

app.MapGet("/orders", async (CurrentVisitor visitor) =>
{
    await Task.Delay(500);              // pretend to look up this visitor's orders in a database
    return $"Hello {visitor.Name}, here are your orders.";
});

app.Run();

public class CurrentVisitor
{
    public string Name { get; set; } = "";
}
