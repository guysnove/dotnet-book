using Microsoft.Extensions.Options;
using MoreLab;

var builder = WebApplication.CreateBuilder(args);

// Two implementations of the same interface: which one do you get?
builder.Services.AddSingleton<IGreeting, EnglishGreeting>();
builder.Services.AddSingleton<IGreeting, FrenchGreeting>();     // registered last

// A scoped service that logs when it's created and disposed.
builder.Services.AddScoped<OrderSession>();

// Opening hours: each value checked, and a rule about the two together.
builder.Services.AddOptions<OpeningHours>()
    .Bind(builder.Configuration.GetSection("OpeningHours"))
    .ValidateDataAnnotations()
    .Validate(h => h.Opens < h.Closes, "Opens must be earlier than Closes.")
    .ValidateOnStart();

var app = builder.Build();

// By the time this middleware runs, routing has already chosen the endpoint.
app.Use(async (context, next) =>
{
    var endpoint = context.GetEndpoint();
    app.Logger.LogInformation("Chosen endpoint: {Endpoint}", endpoint?.DisplayName ?? "(none)");
    await next(context);
    app.Logger.LogInformation("Response sent: {Status}", context.Response.StatusCode);
});

app.MapGet("/", (IWebHostEnvironment env, IOptions<OpeningHours> hours, IConfiguration config) =>
    $"Environment: {env.EnvironmentName} (IsDevelopment: {env.IsDevelopment()})\n" +
    $"Open {hours.Value.Opens}:00 to {hours.Value.Closes}:00\n" +
    $"Banner: {config["Banner"]}");

app.MapGet("/greet", (IGreeting greeting) => greeting.Hello("Ana"));

app.MapGet("/greetings", (IEnumerable<IGreeting> all) =>
    string.Join("\n", all.Select(g => $"{g.GetType().Name}: {g.Hello("Ana")}")));

app.MapGet("/order", (OrderSession session, ILogger<Program> logger) =>
{
    logger.LogInformation("Endpoint is using session {Id}", session.Id);
    return $"Your order session: {session.Id}";
});

app.MapGet("/fail", (ILogger<Program> logger) =>
{
    try
    {
        int quantity = int.Parse("twelve");
    }
    catch (FormatException ex)
    {
        logger.LogError(ex, "Could not read the quantity {Text}", "twelve");
    }
    return "The error was logged. Look at the console.";
});

app.MapGet("/boom", () => { throw new InvalidOperationException("Something broke on purpose."); });

// A list in configuration: "Menu": [ "Tea", "Coffee", "Cake" ]
app.MapGet("/menu", (IConfiguration config) =>
    string.Join(", ", config.GetSection("Menu").Get<string[]>() ?? []));

// A typo in a key: "Close" instead of "Closes". No error, just a default.
app.MapGet("/closing", (IConfiguration config, IOptions<OpeningHours> hours) =>
    $"GetValue with a typo: {config.GetValue<int>("OpeningHours:Close")}\n" +
    $"Options:              {hours.Value.Closes}");

// A log scope: every message inside the using block carries "Order 17".
app.MapGet("/checkout", (ILogger<Program> logger) =>
{
    using (logger.BeginScope("Order {OrderNo}", 17))
    {
        logger.LogInformation("Payment accepted");
        logger.LogInformation("Receipt sent");
    }
    logger.LogInformation("Checkout finished");
    return "Done. Look at the console.";
});

// Only for /order: a middleware class that needs a scoped service.
// The right way, or (with Demo:CtorScoped=true) the wrong way.
app.UseWhen(context => context.Request.Path.StartsWithSegments("/order"), branch =>
{
    if (app.Configuration.GetValue<bool>("Demo:CtorScoped"))
    {
        branch.UseMiddleware<SessionInConstructorMiddleware>();
    }
    else
    {
        branch.UseMiddleware<SessionHeaderMiddleware>();
    }
});

// The host's lifetime events.
app.Lifetime.ApplicationStarted.Register(() =>
    app.Logger.LogInformation("Started: ready for requests"));
app.Lifetime.ApplicationStopping.Register(() =>
    app.Logger.LogInformation("Stopping: finish what you're doing"));

app.Run();
