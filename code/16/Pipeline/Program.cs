// The request pipeline: every request passes through each middleware, in order
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Middleware 1: runs first for every request, and last on the way back
app.Use(async (context, next) =>
{
    var started = DateTime.Now;
    Console.WriteLine($"1 → {context.Request.Method} {context.Request.Path}");
    await next(context);   // pass the request on to the next middleware
    var ms = (DateTime.Now - started).TotalMilliseconds;
    Console.WriteLine($"1 ← {context.Response.StatusCode} after {ms:F0} ms");
});

// Middleware 2: adds a header to every response
app.Use(async (context, next) =>
{
    Console.WriteLine("2 → adding a header");
    context.Response.Headers["X-Cafe"] = "Sunny";
    await next(context);
    Console.WriteLine("2 ←");
});

// Static files: if a file in wwwroot matches, it is sent, and the pipeline stops here
app.UseStaticFiles();

// Endpoints: the end of the pipeline
app.MapGet("/", () =>
{
    Console.WriteLine("   endpoint: /");
    return "Hello from the endpoint";
});

app.Run();
