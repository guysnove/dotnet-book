using ArchLab.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// ---- Services: lifetimes ----
builder.Services.AddTransient<TransientThing>();   // a new object every time one is asked for
builder.Services.AddScoped<ScopedThing>();         // one object per request
builder.Services.AddSingleton<SingletonThing>();   // one object for the whole app
builder.Services.AddTransient<Reporter>();

// ---- Settings: the options pattern ----
builder.Services.AddOptions<CafeOptions>()
    .Bind(builder.Configuration.GetSection("Cafe"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// ---- A background job ----
builder.Services.AddHostedService<QueueWatcher>();

// ---- A mistake, switched on with the setting Demo:Captive=true ----
if (builder.Configuration.GetValue<bool>("Demo:Captive"))
{
    builder.Services.AddScoped<Basket>();
    builder.Services.AddSingleton<MenuCache>();     // a singleton that needs a scoped Basket
}

int serviceCount = builder.Services.Count;
var app = builder.Build();

// ---- Middleware: watch the order in the console ----
app.Use(async (context, next) =>
{
    app.Logger.LogInformation("A: before");
    await next(context);
    app.Logger.LogInformation("A: after");
});

// Short-circuits the pipeline when Maintenance:Enabled is true.
app.Use(async (context, next) =>
{
    if (app.Configuration.GetValue<bool>("Maintenance:Enabled"))
    {
        app.Logger.LogInformation("Maintenance: stop here");
        context.Response.StatusCode = 503;
        await context.Response.WriteAsync("Back soon: we're updating the café's system.");
        return;                                   // next is never called
    }
    await next(context);
});

app.Use(async (context, next) =>
{
    app.Logger.LogInformation("B: before");
    await next(context);
    app.Logger.LogInformation("B: after");
});

// A branch: requests starting with /branch never reach the endpoints below.
app.Map("/branch", branch =>
    branch.Run(context => context.Response.WriteAsync("Answered by the branch.")));

// ---- Endpoints ----
app.MapGet("/", () => "ArchLab is running.");

app.MapGet("/host", (IWebHostEnvironment env) =>
    $"Environment: {env.EnvironmentName}\n" +
    $"Application: {env.ApplicationName}\n" +
    $"Content root: {env.ContentRootPath}\n" +
    $"Services registered before Build(): {serviceCount}");

app.MapGet("/lifetimes", (TransientThing t, ScopedThing s, SingletonThing g, Reporter r) =>
    $"            asked directly   via Reporter\n" +
    $"Transient   {t.Id}         {r.Transient}\n" +
    $"Scoped      {s.Id}         {r.Scoped}\n" +
    $"Singleton   {g.Id}         {r.Singleton}");

app.MapGet("/config", (IConfiguration config) =>
{
    var root = (IConfigurationRoot)config;
    var lines = new List<string> { $"Cafe:Name = {config["Cafe:Name"]}", "" };
    lines.Add("Providers that have a value for Cafe:Name:");
    foreach (var provider in root.Providers)
    {
        if (provider.TryGet("Cafe:Name", out var value))
        {
            lines.Add($"  {provider}  ->  {value}");
        }
    }
    return string.Join("\n", lines);
});

app.MapGet("/options", (IOptions<CafeOptions> once, IOptionsSnapshot<CafeOptions> perRequest,
                        IOptionsMonitor<CafeOptions> live) =>
    $"IOptions:         {once.Value.Name}\n" +
    $"IOptionsSnapshot: {perRequest.Value.Name}\n" +
    $"IOptionsMonitor:  {live.CurrentValue.Name}");

app.MapGet("/secret", (IOptions<CafeOptions> options) =>
    options.Value.ApiKey is { Length: > 4 } key ? $"ApiKey is set: {key[..4]}…" : "ApiKey is not set");

app.MapGet("/log", (ILoggerFactory factory) =>
{
    var logger = factory.CreateLogger("ArchLab.Demo");
    logger.LogTrace("A trace message");
    logger.LogDebug("A debug message");
    logger.LogInformation("Order {OrderId} placed by {Customer}", 42, "Ana");
    logger.LogWarning("Queue is long: {Length} orders", 12);
    logger.LogError("Payment failed for order {OrderId}", 42);
    return "Five messages written. Look at the console.";
});

if (builder.Configuration.GetValue<bool>("Demo:Captive"))
{
    app.MapGet("/basket", (MenuCache cache, Basket basket) =>
        $"Basket in this request: {basket.Id}\nBasket inside MenuCache: {cache.BasketId}");
}

app.Run();
