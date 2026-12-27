---
chapter: 21
lesson: 8
---

# Putting it together

### One TaskFlow request, start to finish: POST /tasks/1/done

{{picture 21-143-0 | A diagram of one request. Kestrel receives the bytes and makes an HttpContext. RequestTimingMiddleware starts its stopwatch. UseRouting chooses TasksController.Done. DI creates the controller. Done(1) runs: MarkDone, and it logs “Task 1 marked done”. 302 to /tasks goes back out. The timing logs “POST /tasks/1/done -> 302 in … ms”. The scope ends, and scoped services are disposed.}}

Let’s put the whole chapter together, by following one real request, from the console you saw earlier: clicking Done on “Write report”, which sends POST `/tasks/1/done`. Kestrel receives the request, and creates an `HttpContext` for it, along with a new scope for scoped services. The `RequestTimingMiddleware` starts its stopwatch, and calls `next`. Routing looks at the method and the path, and chooses the tasks controller’s Done action. Dependency injection creates a tasks controller, giving it the singleton repository, the `TimeProvider`, and a logger. Done runs, with id 1 from the route.

It marks the task done, and logs that. It returns a redirect, 302 to `/tasks`, which travels back out through the pipeline. The timing middleware gets control back, and logs: POST `/tasks/1/done`, 302 in 14 milliseconds. You saw that exact line earlier. And the scope ends: any scoped services are disposed. Then the browser follows the redirect, and the whole journey starts again, for GET `/tasks`. Every part of that journey is something you can now name, change, and debug.

### TaskFlow’s services: who needs what

| Service | Lifetime | Needs | Used by |
| --- | --- | --- | --- |
| TimeProvider | singleton | – | repository, controller, component, views |
| ITaskRepository → InMemoryTaskRepository | singleton | TimeProvider | TasksController, OverdueSummary |
| `IOptions<TaskFlowOptions>` | singleton | configuration | layout, OverdueSummary |
| `ILogger<T>` | singleton | – | TasksController, timing middleware |
| TasksController | per request | repository, clock, logger | routing |

Here’s TaskFlow’s services as a map: what each one needs, and who uses it. Drawing a table like this is a good habit, and a quick way to check the lifetime rule. `TimeProvider`: a singleton, needing nothing. The repository: a singleton, needing the `TimeProvider`, which is also a singleton. Allowed: same or longer lifetime. Options and loggers: singletons, provided by the framework. And the controller: ASP.NET Core creates a new one for every request, and it may use any of these, because they all live longer than it does. Every arrow points from a shorter life to an equal or longer one. No captives.

### Program.cs: Chapter 20 > Chapter 21

```text
$ diff ch20/TaskFlow/Program.cs ch21/TaskFlow/Program.cs
1d0
< using System.Diagnostics;
2a2
> using TaskFlow.Middleware;
3a4
> using TaskFlow.Settings;
4a6
> // 1. The builder: configuration, logging and the list of services.
```

Here’s the real difference between TaskFlow’s `Program.cs` at the end of Chapter 20 and now, piece by piece. Lines starting with a less than sign were removed; lines starting with greater than were added. First: the `using` for diagnostics went, with the inline middleware. Two `using` lines came in, for the middleware and settings folders, and the first numbered comment.

```text
9,10c11,12
< // One TaskRepository for the whole app, shared by every request.
< builder.Services.AddSingleton<TaskRepository>();
---
> // Storage: anyone who asks for an ITaskRepository gets the one in-memory repository.
> builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
11a14,26
> // The clock: ask for TimeProvider instead of calling DateTime.Today directly.
```

Then the repository’s registration changed: the old class on its own became the interface and the in-memory class.

Then new services: the `TimeProvider`, and the start of the options registration.

The rest of the options, health checks, and the comment that marks `Build`.

```text
< // Log every request: method, path, status code and the time it took.
< app.Use(async (context, next) =>
< {
<     var timer = Stopwatch.StartNew();
<     await next(context);
<     app.Logger.LogInformation("{Method} {Path}{Query} -> {Status} in {Ms} ms",
<         context.Request.Method, context.Request.Path, context.Request.QueryString,
<         context.Response.StatusCode, timer.ElapsedMilliseconds);
< });
---
> app.UseMiddleware<RequestTimingMiddleware>();
```

In the pipeline, the nine lines of inline middleware were replaced by one line: `UseMiddleware<RequestTimingMiddleware>()`.

```text
> // 4. The endpoints: what can answer a request.
43a53,54
> app.MapHealthChecks("/health");
>
55a67
> // 5. Start listening for requests.
```

And finally, `MapHealthChecks`, and the last two numbered comments. Nothing about routes or controllers changed. This chapter was about the skeleton, not the features.

### Every TaskFlow file this chapter touched

```text
$ diff -rq ch20/TaskFlow ch21/TaskFlow
changed:  Controllers/TasksController.cs
only in ch21: Middleware
changed:  Program.cs
only in ch21/Services: ITaskRepository.cs
only in ch21/Services: InMemoryTaskRepository.cs
only in ch20/Services: TaskRepository.cs
only in ch21/Services: TimeProviderExtensions.cs
only in ch21: Settings
changed:  ViewComponents/OverdueSummaryViewComponent.cs
changed:  Views/Shared/Components/OverdueSummary/Default.cshtml
changed:  Views/Shared/_Layout.cshtml
changed:  Views/Shared/_StatusBadge.cshtml
changed:  Views/Tasks/Details.cshtml
changed:  Views/Tasks/Index.cshtml
changed:  Views/_ViewImports.cshtml
changed:  appsettings.Development.json
changed:  appsettings.json
```

And every file that changed. New folders: `Middleware` and `Settings`. In `Services`: the old `TaskRepository` file was replaced by `ITaskRepository` and `InMemoryTaskRepository`, plus the `TimeProvider` helper. The controller, the view component and its view, the layout, the badge, two task views, `_ViewImports.cshtml`, and both settings files changed too. Most of those changes were small: asking for an interface instead of a class, or a `TimeProvider` instead of `DateTime.Today`. Small, consistent changes like these are what make the bigger change, the database, easy.

### A day in the life of TaskFlow on a server (Chapter 29)

{{picture 21-152-0 | A diagram. The platform starts the app, with ASPNETCORE_ENVIRONMENT=Production and settings from environment variables. ValidateOnStart: a bad setting stops it here, loudly. /health, every few seconds: Healthy means send it visitors. Requests all day, each one timed and logged. A new version: “Stopping”, finish politely. The logs are searched by request id when something goes wrong.}}

To see why all this matters, imagine TaskFlow on a real server, which is where Chapter 29 will take it. The hosting platform starts it, in Production, with settings from environment variables. `ValidateOnStart` checks the settings. If someone typed one wrong, the app stops right here, with a clear message, and the old version keeps running. The platform calls `/health` every few seconds. Healthy: send it visitors. Requests arrive all day. Each one is timed and logged, with its path and id.

When you release a new version, the platform asks the old one to stop. The stopping event and the background services’ token let it finish politely. And when a customer reports a problem, the logs, searchable by request id, are where you start. Every box in this picture is something you built, or saw, in this chapter.

## Guided exercise 4 {: data-t="6567" }

### Guided exercise 4: logs, a background job and /health

> **Log TaskFlow’s three events; add /health; write a small BackgroundService.**
>
> Then: change a log level with an environment variable, and stop the app with Ctrl+C to see the service stop.

Guided exercise four. In TaskFlow, ask for an `ILogger<TasksController>`, and log the three events: a missing task, as a warning; a task created; and a task marked done. Use templates with named placeholders, never dollar signs. Add the two health check lines, and visit `/health`. Then, in `ArchLab` or your own empty project, write a background service that logs a message every five seconds, register it, and watch it in the console. Press Ctrl + C, and check that its last message appears.

Finally, start TaskFlow with the variable `Logging__LogLevel__TaskFlow`, set to Warning, and confirm that the information messages disappear, while the warning stays.

### Recap: logging, background work and health

- `ILogger<T>`: category = your class; six levels; filtered by the Logging section.
- Templates with `{Names}`, never `$"…"`; pass exceptions as the first argument.
- Scopes add context; ASP.NET Core adds the request path and id.
- BackgroundService + AddHostedService; stop politely with the token.
- AddHealthChecks + `MapHealthChecks("/health")`.

And a recap of logging, background work, and health checks. Ask for `ILogger` of your class. Six levels, filtered by the Logging section, per category. Use templates with named placeholders, and pass exceptions as the first argument. Scopes add context to several messages, and ASP.NET Core already adds each request’s path and id. Background services run without requests, and stop politely when the host asks. And two lines give your app a health endpoint.

### Three startup failures you’ve now seen

| First line of the message | Meaning | Where to look |
| --- | --- | --- |
| OptionsValidationException: … 'MaxQueue' with the error … | a setting breaks a rule | configuration |
| Cannot consume scoped service 'Basket' from singleton 'MenuCache' | a captive dependency | lifetimes |
| Cannot resolve scoped service 'OrderSession' from root provider | scoped service where there is no request | constructors |

You’ve now seen three ways an app can refuse to start. They’re good failures: loud, immediate, and precise. Here they are together, so you’ll recognise them. `OptionsValidationException`: a setting breaks one of its rules. Look at the configuration, and the property named in the message. “Cannot consume scoped service from singleton”: a captive dependency. Look at the two lifetimes named in the message. “Cannot resolve scoped service from root provider”: a scoped service requested outside any request, usually in a middleware’s constructor, or a background service.

Look at the constructor. In each case, the message names the exact types. Read it slowly, and it tells you where to go.
