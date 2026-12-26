---
chapter: 21
lesson: 8
---

# Putting it together

### One TaskFlow request, start to finish: POST /tasks/1/done

{{picture 21-143-0 | One TaskFlow request, start to finish: POST /tasks/1/done. Kestrel RequestTimingMiddleware; receives the bytes; makes an; starts its stopwatch; scope ends timing logs it; scoped services are disposed 'POST /tasks/1/done > 302 in... ms'; UseRouting; chooses TasksController.Done; 302 /tasks; the redirect goes back out; DI creates the controller; TimeProvider, ILogger; Done(1) runs; MarkDone, logs 'Task 1 marked done'}}

Let’s put the whole chapter together, by following one real request, from the console you saw earlier: clicking Done on write report, which sends POST `/tasks/1/done`. Kestrel receives the request, and creates an `HttpContext` for it, along with a new scope for scoped services. The `RequestTimingMiddleware` starts its stopwatch, and calls next. Routing looks at the method and the path, and chooses the tasks controller’s Done action. Dependency injection creates a tasks controller, giving it the singleton repository, the time provider, and a logger. Done runs, with id one from the route.

It marks the task done, and logs, task one marked done. It returns a redirect, 302 to `/tasks`, which travels back out through the pipeline. The timing middleware gets control back, and logs: POST `/tasks/1/done`, 302 in 14 milliseconds. You saw that exact line earlier. And the scope ends: any scoped services are disposed. Then the browser follows the redirect, and the whole journey starts again, for GET `/tasks`. Every part of that journey is something you can now name, change, and debug.

### TaskFlow’s services: who needs what

{{picture 21-144-0 | TaskFlow’s services: who needs what. Service Lifetime; TimeProvider singleton ITaskRepository > sinaleton InMemoryTaskRepository; IOptions<TaskFlowOptions> singleton singleton; TasksController per request; Needs; TimeProvider; configuration; repository, clock, logger; Used by; repository, controller, component, views; TasksController, OverdueSummary; layout, OverdueSummary; TasksController, timing middleware; routing}}

Here’s TaskFlow’s services as a map: what each one needs, and who uses it. Drawing a table like this is a good habit, and a quick way to check the lifetime rule. `TimeProvider`: a singleton, needing nothing. The repository: a singleton, needing the time provider, which is also a singleton. Allowed: same or longer lifetime. Options and loggers: singletons, provided by the framework. And the controller: ASP.NET Core creates a new one for every request, and it may use any of these, because they all live longer than it does. Every arrow points from a shorter life to an equal or longer one. No captives.

### Program.cs: Chapter 20 > Chapter 21

{{picture 21-145-0 | Program.cs: Chapter 20 > Chapter 21. Real output - diff, the two versions of TaskFlow's Program.cs; $ diff ch20/TaskFlow/Program.cs ch21/TaskFlow/Program.cs; 1d0; using System.Diagnostics; 2a2; using TaskFlow.Middleware; using TaskFlow.Settings; // 1. The builder: configuration, logging and the list of services.}}

Here’s the real difference between TaskFlow’s `Program.cs` at the end of Chapter 20 and now, piece by piece. Lines starting with a less than sign were removed; lines starting with greater than were added. First: the using for diagnostics went, with the inline middleware. Two usings came in, for the middleware and settings folders, and the first numbered comment.

{{picture 21-146-0 | Program.cs: Chapter 20 > Chapter 21. Real output - diff, the two versions of TaskFlow's Program.cs; $ #; < // One TaskRepository for the whole app, shared by every request. builder.Services.AddSingleton<CurrentVisitor>(); // Storage: anyone who asks for an ITaskRepository gets the one in-memory repository. builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>(); // The clock: ask for TimeProvider instead of calling DateTime.Today directly.}}

Then the repository’s registration changed: the old class on its own became the interface and the in memory class.

{{picture 21-147-0 | Program.cs: Chapter 20 > Chapter 21. Real output - diff, the two versions of TaskFlow's Program.cs; $ #; // Logs every request: method, path, status code and the time it took. app.Use(async (context, next) =>; var timer = Stopwatch.StartNew(); await next(context); _logger.LogInformation("{Method} {Path}{Query} -> {Status} in {Ms} ms", context.Request.Method, context.Request.Path, context.Request.QueryString, context.Response.StatusCode, timer.ElapsedMilliseconds); app.UseMiddleware<RequestTimingMiddleware>(); 56a45}}

Then new services: the time provider, and the start of the options registration.

The rest of the options, health checks, and the comment that marks build.

{{picture 21-149-0 | Program.cs: Chapter 20 > Chapter 21. Real output - diff, the two versions of TaskFlow's Program.cs; $ #; // 4. The endpoints: what can answer a request. 43a53,54; app.MapHealthChecks("/health"); 95a67; // 5. Start listening for requests.}}

In the pipeline, the nine lines of inline middleware were replaced by one line: use middleware, request timing middleware.

### Every TaskFlow file this chapter touched

{{picture 21-150-0 | Every TaskFlow file this chapter touched. Real output - diff Chapter 20's TaskFlow vs Chapter 21's (wording shortened); $ diff -rq ch20/TaskFlow ch21/TaskFlow; changed: Controllers/TasksController.cs; only in ch21: Middleware; changed: Program.cs; only in ch21/Services: ITaskRepository.cs; only in ch21/Services: InMemoryTaskRepository.cs; only in ch20/Services: TaskRepository.cs; only in ch21/Services: TimeProviderExtensions.cs; only in ch21: Settings; TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs … The picture shows more.}}

And finally, map health checks, and the last two numbered comments. Nothing about routes or controllers changed. This chapter was about the skeleton, not the features.

And every file that changed. New folders: Middleware and Settings. In Services: the old `TaskRepository` file was replaced by `ITaskRepository` and `InMemoryTaskRepository`, plus the time provider helper. The controller, the view component and its view, the layout, the badge, two task views, view imports, and both settings files changed too. Most of those changes were small: asking for an interface instead of a class, or a time provider instead of `DateTime.Today`. Small, consistent changes like these are what make the bigger change, the database, easy.

### A day in the life of TaskFlow on a server (Chapter 29)

{{picture 21-152-0 | A day in the life of TaskFlow on a server (Chapter 29). The platform starts it; ASPNETCORE_ENVIRONMENT=Production; settings from environment variables; The logs; searched by request id when something goes wrong; ValidateOnStart; a bad setting stops it here, loudly; A new version finish politely; /health, every few seconds 'Healthy' > send it visitors; Requests all day each one timed and logged}}

To see why all this matters, imagine TaskFlow on a real server, which is where Chapter 29 will take it. The hosting platform starts it, in Production, with settings from environment variables. `ValidateOnStart` checks the settings. If someone typed one wrong, the app stops right here, with a clear message, and the old version keeps running. The platform calls `/health` every few seconds. Healthy: send it visitors. Requests arrive all day. Each one is timed and logged, with its path and id.

When you release a new version, the platform asks the old one to stop. The stopping event and the background services’ token let it finish politely. And when a customer reports a problem, the logs, searchable by request id, are where you start. Every box in this picture is something you built, or saw, in this chapter.

## Guided exercise 4 {: data-t="6567" }

### Guided exercise 4: logs, a background job and /health

{{picture 21-153-0 | Guided exercise 4: logs, a background job and /health. Log TaskFlow's three events; add /health; write a small BackgroundService; Then: change a log level with an environment variable, and stop the app with Ctrl+C to see the service stop.}}

Guided exercise four. In TaskFlow, ask for `ILogger` of tasks controller, and log the three events: a missing task, as a warning; a task created; and a task marked done. Use templates with named placeholders, never dollar signs. Add the two health check lines, and visit `/health`. Then, in Arch Lab or your own empty project, write a background service that logs a message every five seconds, register it, and watch it in the console. Press control C, and check that its last message appears.

Finally, start TaskFlow with the variable `Logging__LogLevel__TaskFlow`, set to Warning, and confirm that the information messages disappear, while the warning stays.

### Recap: logging, background work and health

{{picture 21-154-0 | Recap: logging, background work and health. ILogger<T>: category = your class; six levels; filtered by the Logging section; Templates with {Names}, never $"..."; pass exceptions as the first argument; Scopes add context; ASP.NET Core adds the request path and id; BackgroundService + AddHostedService; stop politely with the token; AddHealthChecks + MapHealthChecks("/health")}}

And a recap of logging, background work, and health checks. Ask for `ILogger` of your class. Six levels, filtered by the Logging section, per category. Use templates with named placeholders, and pass exceptions as the first argument. Scopes add context to several messages, and ASP.NET Core already adds each request’s path and id. Background services run without requests, and stop politely when the host asks. And two lines give your app a health endpoint.

### Three startup failures you’ve now seen

{{picture 21-155-0 | Three startup failures you’ve now seen. First line of the message Meaning Where to look; OptionsValidationException: 'MaxQueue'; a setting breaks a rule configuration Cannot consume scoped service 'Basket' lifetimes from singleton 'MenuCache' Cannot resolve scoped service scoped service where there; constructors; from root provider is no request}}

You’ve now seen three ways an app can refuse to start. They’re good failures: loud, immediate, and precise. Here they are together, so you’ll recognise them. `OptionsValidationException`: a setting breaks one of its rules. Look at the configuration, and the property named in the message. Cannot consume scoped service from singleton: a captive dependency. Look at the two lifetimes named in the message. Cannot resolve scoped service from root provider: a scoped service requested outside any request, usually in a middleware’s constructor, or a background service.

Look at the constructor. In each case, the message names the exact types. Read it slowly, and it tells you where to go.
