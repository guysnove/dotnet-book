---
chapter: 21
---

# Practice for chapter 21

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

These are web apps, and a web page can’t run a real server. So each box has one more file: a tiny copy of ASP.NET Core. Your code is the same as in a real project. `Server.Get(…)` sends a request to your app, like curl does. Pictures, `.cshtml` views and real addresses still need your own computer.

## Before you start
- Start from your Chapter 20 TaskFlow (or copy `chapters/ch20/code/TaskFlow`). The finished version is `chapters/ch21/code/TaskFlow`.
- Projects in this chapter's `code` folder: `TaskFlow`, `ArchLab` (port 5301), `MoreLab` (port 5304), `CaseVisitor` (5302) and `CaseVisitorFixed` (5303), `Solutions/TaskFlowPractice`.
- ArchLab's `/secret` needs a user secret that is **not** in the download: run `dotnet user-secrets set "Cafe:ApiKey" "demo-1234-not-a-real-key"` in the ArchLab folder.
- Setting an environment variable for one terminal: bash/zsh `export Name=value` · PowerShell `$env:Name = "value"` · Command Prompt `set Name=value`. Or use `dotnet run -- --Section:Key=value`.

## Guided exercise 1 — the pipeline, by experiment
1. In ArchLab (or a new `dotnet new web` project), add the A and B middleware and the maintenance middleware between them.
2. Request `/` and read the console. Expected (real): `A: before`, `B: before`, `B: after`, `A: after`.
3. Start with `Maintenance__Enabled=true`. Expected: `503` "Back soon…", console `A: before`, `Maintenance: stop here`, `A: after` (no B).
4. Swap the A and B blocks. **Predict** the console first, then run.
5. In TaskFlow: move the inline timing middleware into `Middleware/RequestTimingMiddleware.cs` (constructor: `RequestDelegate next, ILogger<…>`; method `InvokeAsync(HttpContext)`), and add it with `app.UseMiddleware<RequestTimingMiddleware>()`.

{{exercise request-log}}

{{exercise maintenance-mode}}

## Guided exercise 2 — TaskFlow behind an interface
1. `Services/ITaskRepository.cs` with GetAll, Find, Add, Update, MarkDone.
2. Rename the repository to `InMemoryTaskRepository : ITaskRepository`; constructor takes `TimeProvider`.
3. `builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();` and `builder.Services.AddSingleton(TimeProvider.System);`
4. `Services/TimeProviderExtensions.cs` with `Today(this TimeProvider)`.
5. Replace every `DateTime.Today`: constructors in the controller and repository, `@inject TimeProvider Time` in `_StatusBadge.cshtml` and `Details.cshtml`. Check with Find in Files (Ctrl+Shift+F) that none are left.
6. Test the list, a details page, adding a task with a past date, and the Overdue badge.

{{exercise right-lifetime}}

## Guided exercise 3 — TaskFlow's settings
1. `Settings/TaskFlowOptions.cs`: `SiteName` ([Required], 1–40 chars, default "TaskFlow"), `DueSoonDays` ([Range(0, 30)], default 2).
2. A `TaskFlow` section in `appsettings.json`; `"SiteName": "TaskFlow (dev)"` in `appsettings.Development.json`.
3. `AddOptions<TaskFlowOptions>().Bind(…GetSection("TaskFlow")).ValidateDataAnnotations().ValidateOnStart();`
4. Layout: `@inject IOptions<TaskFlowOptions> Options`, use `Options.Value.SiteName` in the title and brand. The overdue summary component also counts tasks due within `DueSoonDays`.

| Test | Expected |
|---|---|
| `dotnet run` | brand "TaskFlow (dev)"; menu "1 overdue task · 1 due in the next 2 days" (real) |
| `TaskFlow__DueSoonDays=5` | two tasks due soon (Call supplier, Renew licence) — check it |
| `TaskFlow__DueSoonDays=99` | refuses to start: "The field DueSoonDays must be between 0 and 30." (real) |
| `TaskFlow__SiteName=""` | refuses to start: "The SiteName field is required." (real) |
| Production (`--no-launch-profile`, `ASPNETCORE_ENVIRONMENT=Production`) | title "My tasks - TaskFlow" (real). Pages may be unstyled under `dotnet run` in Production (Chapter 18). |

{{exercise typed-settings}}

## Guided exercise 4 — logs, a background job and /health
1. `ILogger<TasksController>`: a warning for a missing task, information for "Task {TaskId} created: {Title}" and "Task {TaskId} marked done". Templates only — no `$"…"`.
2. `builder.Services.AddHealthChecks();` and `app.MapHealthChecks("/health");` → `Healthy`.
3. Write a `BackgroundService` that logs every 5 seconds; register with `AddHostedService`; press Ctrl+C and check its last message.
4. Start TaskFlow with `Logging__LogLevel__TaskFlow=Warning`: information messages from TaskFlow's categories should disappear, the warning should stay.

## Guided exercise 5 — MoreLab experiments (predict first!)
`Menu__2=Muffin` · fix the typo in `/closing` · swap the two `AddSingleton<IGreeting, …>` lines and request `/greet` · request `/order` twice (how many "created"/"disposed" lines?) · `dotnet run -- --urls http://localhost:5390`.

## Independent practice A — a limit on open tasks
Add `MaxOpenTasks` ([Range(1, 100)], default 10) to `TaskFlowOptions`. In `Create (POST)`, when that many tasks are unfinished, add a model-level error: "You have N unfinished tasks. Finish one before adding more." Test with `TaskFlow__MaxOpenTasks=4`.

{{exercise open-limit}}

## Independent practice B — your own health check
`HealthChecks/OverdueHealthCheck : IHealthCheck` (asks for `ITaskRepository` and `TimeProvider`): Healthy "No overdue tasks", otherwise Degraded "N overdue task(s)". Register with `AddHealthChecks().AddCheck<OverdueHealthCheck>("overdue")`.

{{exercise overdue-health}}

## Challenge (no solution provided)
In CaseVisitor, log the visitor's name in the middleware **and** in the endpoint with a template. Run two overlapping requests (two terminals, or a small script) against both versions and use the log to show where the name changed.

## Answers

All code is copied from the projects in this chapter's `code` folder, which were built and run (.NET SDK 10.0.114).

<details class="answer" markdown="1"><summary>Guided exercise 1</summary>

`ArchLab/Program.cs`

```csharp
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
```

`TaskFlow/Middleware/RequestTimingMiddleware.cs`

```csharp
using System.Diagnostics;

namespace TaskFlow.Middleware;

// Logs every request: method, path, status code and the time it took.
// (Chapter 18 wrote this inline in Program.cs; here it's a class of its own.)
public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;                        // the rest of the pipeline
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var timer = Stopwatch.StartNew();
        await _next(context);                                       // everything after this middleware
        _logger.LogInformation("{Method} {Path}{Query} -> {Status} in {Ms} ms",
            context.Request.Method, context.Request.Path, context.Request.QueryString,
            context.Response.StatusCode, timer.ElapsedMilliseconds);
    }
}
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 2</summary>

`TaskFlow/Services/ITaskRepository.cs`

```csharp
using TaskFlow.Models;

namespace TaskFlow.Services;

// What TaskFlow needs from "somewhere that stores tasks".
// Controllers and components ask for this interface, not for a particular class,
// so the storage can change (Chapter 23: a database) without changing them.
public interface ITaskRepository
{
    List<TaskItem> GetAll();
    TaskItem? Find(int id);
    TaskItem Add(TaskInput input);
    bool Update(int id, TaskInput input);
    bool MarkDone(int id);
}
```

`TaskFlow/Services/TimeProviderExtensions.cs`

```csharp
namespace TaskFlow.Services;

public static class TimeProviderExtensions
{
    // Today's date, according to the TimeProvider (a fake one in tests: Chapter 28).
    public static DateOnly Today(this TimeProvider time) =>
        DateOnly.FromDateTime(time.GetLocalNow().DateTime);
}
```

`TaskFlow/Program.cs`

```csharp
using Microsoft.AspNetCore.Mvc.Controllers;
using TaskFlow.Middleware;
using TaskFlow.Services;
using TaskFlow.Settings;

// 1. The builder: configuration, logging and the list of services.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Storage: anyone who asks for an ITaskRepository gets the one in-memory repository.
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

// The clock: ask for TimeProvider instead of calling DateTime.Today directly.
builder.Services.AddSingleton(TimeProvider.System);

// TaskFlow's settings, from the "TaskFlow" section, checked when the app starts.
builder.Services.AddOptions<TaskFlowOptions>()
    .Bind(builder.Configuration.GetSection(TaskFlowOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// A simple "am I alive?" endpoint for hosting platforms (Chapter 29).
builder.Services.AddHealthChecks();

// 2. Build the app: after this line, the list of services is fixed.
var app = builder.Build();

// 3. The pipeline: middleware, in order.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<RequestTimingMiddleware>();

// Error status codes without a body (like NotFound()) get a friendly page.
app.UseStatusCodePagesWithReExecute("/status/{0}");

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// 4. The endpoints: what can answer a request.
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapHealthChecks("/health");

// Development only: list the routes of every controller action.
if (app.Environment.IsDevelopment())
{
    app.MapGet("/debug/routes", (EndpointDataSource source) =>
        string.Join("\n", source.Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null)
            .Select(e => e.RoutePattern.RawText)
            .Distinct()
            .Order()));
}

// 5. Start listening for requests.
app.Run();
```

Constructor of `TasksController`:

```csharp
{
    private readonly ITaskRepository _repository;
    private readonly TimeProvider _time;
    private readonly ILogger<TasksController> _logger;

    // Dependency injection passes in all three: see Program.cs.
    public TasksController(ITaskRepository repository, TimeProvider time, ILogger<TasksController> logger)
    {
        _repository = repository;
        _time = time;
        _logger = logger;
    }
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3</summary>

`TaskFlow/Settings/TaskFlowOptions.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Settings;

// TaskFlow's own settings, read from the "TaskFlow" section of the configuration
// (appsettings.json, environment variables, the command line…). See Program.cs.
public class TaskFlowOptions
{
    public const string Section = "TaskFlow";

    // The name shown in the menu and the browser tab.
    [Required, StringLength(40, MinimumLength = 1)]
    public string SiteName { get; set; } = "TaskFlow";

    // Tasks due within this many days count as "due soon" in the menu.
    [Range(0, 30)]
    public int DueSoonDays { get; set; } = 2;
}
```

`TaskFlow/appsettings.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "TaskFlow": {
    "SiteName": "TaskFlow",
    "DueSoonDays": 2
  }
}
```

`TaskFlow/appsettings.Development.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "TaskFlow": {
    "SiteName": "TaskFlow (dev)"
  }
}
```

`TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TaskFlow.Services;
using TaskFlow.Settings;

namespace TaskFlow.ViewComponents;

public record OverdueSummary(int Overdue, int DueSoon, int Days);

// A small piece of every page: how many tasks are overdue, and how many are due soon?
public class OverdueSummaryViewComponent : ViewComponent
{
    private readonly ITaskRepository _repository;
    private readonly TimeProvider _time;
    private readonly TaskFlowOptions _options;

    public OverdueSummaryViewComponent(ITaskRepository repository, TimeProvider time,
                                       IOptions<TaskFlowOptions> options)
    {
        _repository = repository;
        _time = time;
        _options = options.Value;
    }

    public IViewComponentResult Invoke()
    {
        var today = _time.Today();
        var lastDay = today.AddDays(_options.DueSoonDays);
        var open = _repository.GetAll().Where(t => !t.Done).ToList();
        int overdue = open.Count(t => t.IsOverdue(today));
        int dueSoon = open.Count(t => t.Due >= today && t.Due <= lastDay);
        return View(new OverdueSummary(overdue, dueSoon, _options.DueSoonDays));
    }
}
```

`TaskFlow/Views/Shared/Components/OverdueSummary/Default.cshtml`

```cshtml
@model TaskFlow.ViewComponents.OverdueSummary
@if (Model.Overdue == 0)
{
    <span class="navbar-text small text-success">No overdue tasks</span>
}
else
{
    <a class="navbar-text small text-danger fw-semibold" asp-controller="Tasks" asp-action="Index"
       asp-route-show="open" asp-route-sort="due">@Model.Overdue overdue @(Model.Overdue == 1 ? "task" : "tasks")</a>
}
@if (Model.DueSoon > 0)
{
    <span class="navbar-text small ms-2">· @Model.DueSoon due in the next @Model.Days days</span>
}
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 4</summary>

`ArchLab/Services/QueueWatcher.cs`

```csharp
namespace ArchLab.Services;

// A hosted service: the host starts it with the app, and it runs in the background,
// with no request involved.
public class QueueWatcher : BackgroundService
{
    private readonly ILogger<QueueWatcher> _logger;

    public QueueWatcher(ILogger<QueueWatcher> logger) => _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int round = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            round++;
            _logger.LogInformation("Queue checked (round {Round})", round);
            try { await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken); }
            catch (TaskCanceledException) { break; }     // the app is stopping
        }
        _logger.LogInformation("Queue watcher stopped after {Rounds} rounds", round);
    }
}

// A mistake on purpose (see Program.cs): a singleton that asks for a scoped service.
public class Basket { public string Id { get; } = Guid.NewGuid().ToString()[..8]; }
public class MenuCache
{
    public MenuCache(Basket basket) => BasketId = basket.Id;
    public string BasketId { get; }
}
```

TaskFlow's real log lines:

```
      Task 99 was requested but doesn't exist
      Task 5 created: Book dentist
      Task 1 marked done
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 5</summary>

`MoreLab/Program.cs`

```csharp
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
```

`MoreLab/LabTypes.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace MoreLab;

// One interface, two implementations.
public interface IGreeting
{
    string Hello(string name);
}
public class EnglishGreeting : IGreeting { public string Hello(string name) => $"Hello, {name}!"; }
public class FrenchGreeting : IGreeting { public string Hello(string name) => $"Bonjour, {name} !"; }

// A scoped service that tells us when the container disposes of it.
public class OrderSession : IDisposable
{
    private readonly ILogger<OrderSession> _logger;
    public string Id { get; } = Guid.NewGuid().ToString()[..8];

    public OrderSession(ILogger<OrderSession> logger)
    {
        _logger = logger;
        _logger.LogInformation("Session {Id} created", Id);
    }

    public void Dispose() => _logger.LogInformation("Session {Id} disposed", Id);
}

// Settings with a rule that involves two values.
public class OpeningHours
{
    [Range(0, 23)] public int Opens { get; set; }
    [Range(1, 24)] public int Closes { get; set; }
}
```

`MoreLab/SessionMiddleware.cs`

```csharp
namespace MoreLab;

// Right: a scoped service arrives as a parameter of InvokeAsync, once per request.
public class SessionHeaderMiddleware
{
    private readonly RequestDelegate _next;
    public SessionHeaderMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, OrderSession session)
    {
        context.Response.Headers["X-Order-Session"] = session.Id;
        await _next(context);
    }
}

// Wrong: the constructor runs once, for the whole app, so it can't receive a scoped service.
public class SessionInConstructorMiddleware
{
    private readonly RequestDelegate _next;
    private readonly OrderSession _session;

    public SessionInConstructorMiddleware(RequestDelegate next, OrderSession session)
    {
        _next = next;
        _session = session;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Order-Session"] = _session.Id;
        await _next(context);
    }
}
```

</details>

<details class="answer" markdown="1"><summary>Independent practice A</summary>

`TaskFlowOptions` gains:

```csharp
// Practice A: no new tasks when this many are still to do.
    [Range(1, 100)]
    public int MaxOpenTasks { get; set; } = 10;
```

In `TasksController.Create (POST)`:

```csharp
        // Practice A: a limit on unfinished tasks, from the settings.
        int open = _repository.GetAll().Count(t => !t.Done);
        if (open >= _options.MaxOpenTasks)
        {
            ModelState.AddModelError("",
                $"You have {open} unfinished tasks. Finish one before adding more.");
        }
```

Real result with `TaskFlow__MaxOpenTasks=4`: "You have 4 unfinished tasks. Finish one before adding more."

</details>

<details class="answer" markdown="1"><summary>Independent practice B</summary>

`Solutions/TaskFlowPractice/HealthChecks/OverdueHealthCheck.cs`

```csharp
using Microsoft.Extensions.Diagnostics.HealthChecks;
using TaskFlow.Services;

namespace TaskFlow.HealthChecks;

// Practice B: "Healthy" when nothing is overdue, "Degraded" otherwise.
public class OverdueHealthCheck : IHealthCheck
{
    private readonly ITaskRepository _repository;
    private readonly TimeProvider _time;

    public OverdueHealthCheck(ITaskRepository repository, TimeProvider time)
    {
        _repository = repository;
        _time = time;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
                                                    CancellationToken cancellationToken = default)
    {
        var today = _time.Today();
        int overdue = _repository.GetAll().Count(t => t.IsOverdue(today));
        var result = overdue == 0
            ? HealthCheckResult.Healthy("No overdue tasks")
            : HealthCheckResult.Degraded($"{overdue} overdue task(s)");
        return Task.FromResult(result);
    }
}
```

Real results: `/health` → Degraded (status 200) before, Healthy after marking Write report done.

</details>

<details class="answer" markdown="1"><summary>Case study</summary>

The only change between `CaseVisitor` and `CaseVisitorFixed`:

```diff
- builder.Services.AddSingleton<CurrentVisitor>();
+ builder.Services.AddScoped<CurrentVisitor>();
```

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/21).
