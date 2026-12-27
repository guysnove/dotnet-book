---
chapter: 21
lesson: 7
---

# Logging and background work

## Logging {: data-t="5235" }

> **Messages from your app about what it’s doing, for the people who run it**
>
> `ILogger<T>`: a category, a level, and a message template.

Next, logging. Once your app is on a real server, you can’t watch it, or step through it with a debugger. Logs are your eyes. They’re messages your app writes about what it’s doing: a task created, a payment failed, a request took too long. In ASP.NET Core, you ask for an `ILogger<T>`, where `T` is your class. Each message has three parts: a category, which is the class it came from; a level, which says how important it is; and a message template, which you’ll see is more than just a string.

### Six log levels, from chatty to urgent

| Level | Console shows | Use it for |
| --- | --- | --- |
| Trace | trce | very detailed steps; usually off |
| Debug | dbug | details that help while developing |
| Information | info | normal events: “Task 5 created” |
| Warning | warn | something unexpected, but the app carries on |
| Error | fail | something failed: this request or operation didn’t work |
| Critical | crit | the whole app is in trouble |

There are six levels, from the chattiest to the most urgent. Trace and Debug: detailed messages for developers, usually switched off. Information: normal, useful events, like task five created. Warning: something unexpected that the app survived, like a request for a task that doesn’t exist. Error: something failed. The console shows it as fail. Critical: the whole app is in trouble, for example it can’t reach its database at all.

### Reading one log line

| Part of the line | What it is |
| --- | --- |
| `info:` | the level (here, Information) |
| `TaskFlow.Controllers.TasksController` | the category: the class that wrote it |
| `[0]` | an event id: a number you may give a kind of message; 0 if not |
| `Task 1 marked done` | the message, on the next line, indented |

You’ve been looking at log lines since Chapter 16. Let’s take one apart: `info: TaskFlow.Controllers.TasksController[0]`, and on the next line, a message that task 1 was marked done. `info` is the level. Then comes the category: the full name of the class that wrote it, because the controller asked for `ILogger<TasksController>`. That’s why you can filter by category: it’s just the class name. The number in square brackets is an event id: a number you can give to one kind of message, to find all of them easily. We haven’t used them, so it’s zero.

And finally the message itself, on the next line. That’s the default console format. You saw the JSON format too, with the same information.

### ArchLab: one message at each level

{{code 21/ArchLab/Program.cs 102-111}}

`ArchLab`’s `/log` endpoint writes five messages. Line 104 creates a logger with a category name chosen by hand, `ArchLab.Demo`. In classes, you’d ask for an `ILogger` of your class instead, and the category would be the class’s full name. Then one message per level, trace to error. Look closely at line 107: its message contains `{OrderId}` and `{Customer}`, and is followed by the values 42 and Ana. That’s a message template, not string interpolation: there’s no dollar sign. Hold that thought.

### What the console showed

```text
# the ArchLab.Demo messages
info: ArchLab.Demo[0]
      Order 42 placed by Ana
warn: ArchLab.Demo[0]
      Queue is long: 12 orders
fail: ArchLab.Demo[0]
      Payment failed for order 42
```

Here’s the console. Only three of the five messages appeared: the information, the warning, and the error. Trace and debug were filtered out. Why? Because of the Logging section in `appsettings.json`: under `LogLevel`, `Default` is `Information`. Anything less important than Information is dropped, unless a more specific rule says otherwise. The second rule in that section, `Warning` for `Microsoft.AspNetCore`, is why you don’t see a flood of framework messages for every request.

### The Logging section, in TaskFlow’s appsettings.json

{{code 21/TaskFlow/appsettings.json 1-7}}

Here’s the section that decides. `LogLevel`, then one line per category. `Default` is `Information`: for every category without a more specific rule. And `Microsoft.AspNetCore` is `Warning`: for every category whose name starts with `Microsoft.AspNetCore`, only warnings and worse. The most specific matching name wins. That’s how one line hides hundreds of routine framework messages, while your own information messages stay visible.

### Turning up one category, with one setting

```text
$ Logging__LogLevel__ArchLab.Demo=Trace dotnet run
trce: ArchLab.Demo[0]
      A trace message
dbug: ArchLab.Demo[0]
      A debug message
info: ArchLab.Demo[0]
      Order 42 placed by Ana
warn: ArchLab.Demo[0]
      Queue is long: 12 orders
fail: ArchLab.Demo[0]
      Payment failed for order 42
```

Log levels are configuration, so they can be changed with any configuration source. I started `ArchLab` with an environment variable that sets the level of `ArchLab.Demo` to `Trace`. Now all five messages appear: `trce` and `dbug` too. And only for that one category. Everything else kept its normal level. That’s how you investigate a problem on a real server: turn up the detail for the part you suspect, not for everything, or you drown in messages.

### Structured logging: the same message as JSON

```json
{
  "EventId": 0,
  "LogLevel": "Information",
  "Category": "ArchLab.Demo",
  "Message": "Order 42 placed by Ana",
  "State": {
    "OrderId": 42,
    "Customer": "Ana",
    "{OriginalFormat}": "Order {OrderId} placed by {Customer}"
  }
}
```

Now, why templates instead of interpolation? I started `ArchLab` once more, with the console’s formatter set to JSON. This is the same information message. Real hosting platforms usually collect logs in a format like this. Look at `State`: `OrderId`, 42, and `Customer`, Ana, are stored as separate fields, with names, alongside the finished message. That’s called structured logging. A log search tool can now answer questions like: show me every message about order 42, or every failed payment for customer Ana, without guessing at text.

If you’d written a `$` string, with the values already filled in, the template would be lost. The logger would only get finished text, and those fields wouldn’t exist. So the rule is: in log messages, never use dollar-sign strings. Use a template with named placeholders, and pass the values after it.

### Logging an exception

{{code 21/MoreLab/Program.cs 47-58}}

One more logging skill: recording an exception you’ve caught. `MoreLab`’s `/fail` endpoint tries to turn the text “twelve” into a number, which throws a `FormatException`. Line 55: `LogError`, with the exception as the first argument, then the template, then the value. Passing the exception itself, rather than just its message, keeps its type and its stack trace in the log, which is what you’ll need when investigating.

### What it wrote

```text
# GET /fail
info: MoreLab[0]
      Chosen endpoint: HTTP: GET /fail
fail: Program[0]
      Could not read the quantity twelve
      System.FormatException: The input string 'twelve' was not in a correct format.
info: MoreLab[0]
      Response sent: 200
```

The console shows `fail`, the category, then our message, that the quantity “twelve” couldn’t be read. Then the exception’s type and message: a `System.FormatException`, because the text wasn’t in a correct format. I’ve left out the stack trace lines that followed, to save space, but they were there. And then the response was sent, with status 200: the app caught the problem, logged it, and carried on. Catching an exception isn’t enough on its own: if you catch it and say nothing, nobody will ever know it happened. Catch it, log it with the exception, and decide what the visitor should see.

### Log scopes: context for several messages

{{code 21/MoreLab/Program.cs 71-81}}

One more logging tool: scopes. Often, several messages belong to the same piece of work: one order, one import. Line 74: `BeginScope`, with the order number, 17, inside a `using` block. Every message written inside the block carries that information. Lines 76 and 77 are inside the scope. Line 79 is after it. Scopes aren’t shown by default, so I started `MoreLab` with a logging setting called `IncludeScopes`, set to true.

### Every message inside the scope carries ’Order 17’

```text
# GET /checkout, with Logging__Console__IncludeScopes=true (long lines shortened with …)
      => … => RequestPath:/checkout
      Chosen endpoint: HTTP: GET /checkout
info: Program[0]
      => … => RequestPath:/checkout => Order 17
      Payment accepted
info: Program[0]
      => … => RequestPath:/checkout => Order 17
      Receipt sent
info: Program[0]
      => … => RequestPath:/checkout
      Checkout finished
```

The messages about the payment and the receipt both end their scope line with order 17. The last message, after the block, doesn’t. And a pleasant surprise: even without our scope, every message carried the request’s path, and request id, plus trace ids, which I shortened here. ASP.NET Core adds them for you. So on a busy server, you can pick out every message from one particular request, even when hundreds are mixed together. That’s exactly what you’d need to investigate a bug like the case study’s.

### Where logs go on a real server

- **The console:** hosting platforms collect what the app writes to the console. Often all you need.
- **A log service:** searchable, with alerts: “tell me when errors jump”. Structured logs shine here.
- **Never in logs:** passwords, secret keys, full card numbers, or more personal data than needed.

Where do logs go once the app leaves your computer? Most hosting platforms collect whatever the app writes to the console, and show it in a web page. For a small app, that’s often all you need. Bigger apps send logs to a log service, where you can search them, and set alerts, for example, email me if errors suddenly increase. That’s where structured fields, like `OrderId`, make the difference. Chapter 29 shows a real setup.

And wherever they go, logs are read by people and kept for a long time. Never write passwords, secret keys, full card numbers, or more personal data than you need. Log the task’s id, not the contents of a private note.

### TaskFlow’s own log messages

{{code 21/TaskFlow/Controllers/TasksController.cs 55-63}}

TaskFlow’s tasks controller now logs three events. Here’s the first, on line 60: a warning, when someone asks for a task that doesn’t exist. The `{TaskId}` in the message is filled in with the task’s id. It’s a warning, not an error: the app answered correctly, with a 404. But if it happens a lot, someone may be following an old link, or trying addresses on purpose. The other two are information messages: task created, with its id and title, and task marked done.

You saw all three in TaskFlow’s console earlier. Good log messages answer: what happened, to what, and with which id. They never contain passwords, secret keys, or more personal data than needed.

{{ask ch21-log}}

## Background services {: data-t="5878" }

> **Work that runs without a request: BackgroundService**
>
> Sending reminders, cleaning up old data, checking a queue. The host starts and stops them.

Everything so far happened because a request arrived. But some work has no request: sending a reminder email every morning, deleting old data at night, or checking a queue every few seconds. The host can run that work too, as a hosted service. The easiest way is to inherit from `BackgroundService`, and write one method, `ExecuteAsync`. The host starts it with the app, and asks it to stop when the app stops.

### ArchLab: Services/QueueWatcher.cs

{{code 21/ArchLab/Services/QueueWatcher.cs 5-20}}

Here’s `ArchLab`’s queue watcher. Line 5: it inherits from `BackgroundService`. Line 9: it asks for a logger, like any service. Line 11: `ExecuteAsync`, with a cancellation token, called `stoppingToken`. The token is how the host says: please stop now. Lines 14 to 20: a loop, while no stop has been requested. Each round logs a message, and waits three seconds.

{{code 21/ArchLab/Services/QueueWatcher.cs 8-23}}

Line 18: `Task.Delay` also receives the token. When the app stops, the delay ends early, with a `TaskCanceledException`, which we catch, and leave the loop. Line 21: a last message. And in `Program.cs`, one line registers it: `AddHostedService<QueueWatcher>()`. Without that line, it never runs.

### It starts before the first request

```text
$ dotnet run   # the first lines
info: ArchLab.Services.QueueWatcher[0]
      Queue checked (round 1)
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5301
# …later, Ctrl+C
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
info: ArchLab.Services.QueueWatcher[0]
      Queue watcher stopped after 5 rounds
```

Here’s the start of `ArchLab`’s console. Look at the very first message: the first round of the queue check, even before “Now listening on”. The host starts hosted services first, then the web server. So a background service can’t assume that any request has happened. And at the end, when my script stopped the app, the host said that the application was shutting down. Then the token was cancelled, the delay ended, and the watcher logged its last line, saying that it stopped after 5 rounds.

It stopped cleanly, instead of being cut off halfway. Background services are how Chapter 25 could, for example, clean up expired sign-ins, or how a real TaskFlow could email reminders about overdue tasks.

### The host’s own events

{{code 21/MoreLab/Program.cs 98-101}}

The host also announces moments in its own life, which your code can react to. `app.Lifetime` gives you three: `ApplicationStarted`, `ApplicationStopping`, and `ApplicationStopped`. `MoreLab` registers a small function for the first two, each writing a log message.

### Started, stopping

```text
$ dotnet run … Ctrl+C
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /home/you/projects/MoreLab
info: MoreLab[0]
      Started: ready for requests
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
info: MoreLab[0]
      Stopping: finish what you're doing
```

Here they are, in the real console. The first comes after the “Content root path” line: the app is ready for requests. The second comes at the end, right after “Application is shutting down”: it’s time to finish what you’re doing. When a hosting platform restarts your app, for example to install a new version, it asks it to stop, and gives it a little time. The stopping event, and the cancellation token in background services, are how your code finishes its work politely, instead of being cut off in the middle of saving something.

## Health checks {: data-t="6088" }

> **GET /health answers: Healthy**
>
> A tiny endpoint that hosting platforms call to ask: is this app alive and working?

One last architecture feature, which you’ll need when you deploy in Chapter 29. Hosting platforms regularly ask each copy of your app: are you all right? If the answer is no, or no answer comes, they restart it, or stop sending visitors to it. ASP.NET Core answers with health checks. Two lines in TaskFlow: `AddHealthChecks`, in the services, and `MapHealthChecks("/health")`, in the endpoints. The real response from TaskFlow was the word Healthy, with status 200.

### TaskFlow’s /health

```text
$ curl -i localhost:5135/health
HTTP/1.1 200 OK
Content-Type: text/plain
Date: (the date and time)
Server: Kestrel
Cache-Control: no-store, no-cache
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Transfer-Encoding: chunked

Healthy
```

Here’s the full response. Status 200, content type `text/plain`, and three headers that tell browsers and proxies never to store the answer: `no-store`, `no-cache`, and an `Expires` date in 1970. A health answer must always be fresh. Right now, it only proves that the app is running, and can answer a request. You can add your own checks, for example: can I reach the database? In the independent practice, you’ll write one for TaskFlow, which reports Degraded while there are overdue tasks, so you’ll see a different answer.

### Everything TaskFlow’s architecture gained in this chapter

| Change | Why |
| --- | --- |
| ITaskRepository + InMemoryTaskRepository | swap the storage in Chapter 23 with one line |
| TimeProvider instead of DateTime.Today | tests can choose “today” (Chapter 28) |
| TaskFlowOptions, validated on start | settings in one typed place; bad values stop the app |
| RequestTimingMiddleware class | a named, reusable piece of the pipeline |
| ILogger in TasksController | a record of what happened, with ids |
| /health | hosting platforms can check the app (Chapter 29) |

Let’s collect what TaskFlow gained in this chapter. Visitors will barely notice: one more line in the menu, and the site name. But underneath, it’s a much better-built app. An interface for the repository, so the database can arrive with a one-line change. A `TimeProvider`, so tests can choose what today is. Typed settings, checked at startup. A middleware class. Log messages with ids. And a health endpoint. Every one of these prepares for a later chapter. That’s what architecture is: arranging the pieces so the next change is easy.
