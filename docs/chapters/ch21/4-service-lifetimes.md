---
chapter: 21
lesson: 4
---

# Service lifetimes

{{picture 21-061-0 | Service lifetimes. Transient: new every time - Scoped: one per request - Singleton: one for the whole app Choosing the lifetime is choosing who shares an object, and for how long.}}

Now, lifetimes. When you register a service, you choose how often the container makes a new one. There are three choices. Transient: a new object every single time someone asks. Scoped: one object per request, shared by everything that handles that request. Singleton: one object for the whole life of the app, shared by every request from every visitor. Choosing the lifetime means choosing who shares an object, and for how long. Let’s see it, not just hear it.

### ArchLab: three services with an id

{{code 21/ArchLab/Services/Lifetimes.cs 3-18}}

`ArchLab` has three tiny classes, on lines 5 to 7. Each one gets a random id, the first eight characters of a `NewGuid`, a globally unique identifier, when it’s created. So if two ids match, it’s the same object. If they differ, the container made a new one. And lines 10 to 19: a reporter class that asks for all three in its constructor, and remembers their ids. This lets one request receive each service twice: once directly, and once through the reporter.

### Registered with three lifetimes

{{picture 21-063-0 | Registered with three lifetimes. ArchLab/Program.cs builder .Services .AddTransient<TransientThing>(); builder .Services . AddScoped<ScopedThing>(); builder .Services .AddSingleton<SingletonThing>(); builder Services -AddTransient<Reporter>}}

Line 7: add transient. Line 8: add scoped. Line 9: add singleton. The reporter on line 10 is transient. And the endpoint, `/lifetimes`, asks for all four as parameters, and prints both sets of ids side by side.

### GET /lifetimes, twice

{{picture 21-064-0 | GET /lifetimes, twice. Real output - .NET SDK 10.0.114 - ArchLab, two requests one after the other $ curl LocaLhost:5301/lifetimes # first request asked directly via Reporter Transient 416e451a 738bdc53 Scoped 59be8at5 S9be8at5 Singleton 49380bca 49380bca $ curl LocaLhost:5301/Lifetimes # second request asked directly via Reporter Transient 90b5306e 1907541b Scoped 62b0c534 62b0c534 Singleton 49380bca 49380bca}}

Here are two real requests. In the first, look at each row. Transient: two different ids. Asked for twice, created twice, even within one request. Scoped: the same id twice, because both were in the same request. Singleton: the same id twice too. Now the second request. Transient: two new ids again. Scoped: one id, but a different one from the first request. A new request means a new scoped object. And singleton: exactly the same id as in the first request. One object, for the whole life of the app, until it stops.

### Which lifetime should I choose?

{{picture 21-065-0 | Which lifetime should I choose?. Lifetime Good for Example shared, thread-safe things with no per-request TimeProvider, settings, Singleton data today's in-memory tasks Scoped anything about the current request or visitor; the current visitor; EF Core's database connections DbContext (Ch. 23) Transient small, cheap, stateless helpers a formatter, a calculator}}

So how do you choose? Here’s a simple guide. Singleton: for things that are shared by everyone, and safe to use from many requests at the same time. TaskFlow’s in-memory repository must be a singleton, or each request would get its own empty list. That’s also why it has a lock: many requests can use it at once. Scoped: for anything about the current request, or the current visitor. And for database connections: in Chapter 23 Entity Framework Core’s database context will be scoped, one per request. Transient: for small helpers that keep no data between calls.

If you’re unsure, and the class keeps no data at all, transient is safe. And if it’s about one visitor, never choose singleton. The case study will show you what happens if you do.

### MoreLab: a scoped service that reports its life

{{code 21/MoreLab/LabTypes.cs 13-26}}

Lifetimes also decide when an object is cleaned up. Some objects hold resources that must be released: a database connection, an open file. In C#, such classes implement `IDisposable`, with a Dispose method. `MoreLab`’s order session is scoped, and logs a message when it’s created, on line 22, and when it’s disposed, on line 25.

### Created for the request, disposed after the response

{{picture 21-067-0 | Created for the request, disposed after the response. Cx x) Real output - .NET SDK 10.0.114 - MoreLab's console, GET /order $ # one request to /order info: MoreLab[0] Chosen endpoint: HTTP: GET /order info: MoreLab.OrderSession[0] Session ada50a25 created info: Program[0] Endpoint is using session ada50a25 info: MoreLab[0] Response sent: 200 info: MoreLab.OrderSession[0] Session ada50a25 disposed}}

Here’s one request. The endpoint was chosen. The session was created, the first time something in this request asked for it: here, a small middleware that runs only for `/order`, which you’ll meet in a moment. The endpoint then used the very same session. The response was sent. And then, after everything else, the session was disposed. You never called Dispose yourself. The container created the scoped object, so the container disposed of it, at the end of the request. This is why, in Chapter 23, the database context will be registered as scoped: each request gets a connection, and gives it back automatically when the request ends. A second request got a different session, with its own id.

### A middleware class that needs a scoped service

{{code 21/MoreLab/SessionMiddleware.cs 1-14}}

Remember: a middleware class is created once, for the whole app. So how can it use a scoped service, like the order session, which must be new for each request? Here’s the right way. The constructor, on line 7, only takes next. The scoped service is an extra parameter of `InvokeAsync`, on line 9. ASP.NET Core fills `InvokeAsync`’s parameters from the current request’s services, every time it’s called. Line 11 puts the session’s id in a response header, so we can check it.

### The middleware and the endpoint got the same session

{{picture 21-069-0 | The middleware and the endpoint got the same session. Real output - .NET SDK 10.0.114 - curl -i localhost:5304/order (some headers left out) $ curl -i Localhost:5304/order HTTP/1.1 200 OK X-Order-Session: ada50a25 Your order session: ada50a25}}

And the proof. The header, X `OrderSession`, set by the middleware, and the body, written by the endpoint, show the same id. Scoped means one per request, shared by everything in that request: middleware, endpoint, and any service they use. By the way, this middleware only runs for `/order`, because of `app.UseWhen`, in `Program.cs`. Use when adds middleware to a branch for some requests only, and unlike map, the request then rejoins the main pipeline afterwards. That’s why the endpoint still ran.

### The wrong way: a scoped service in the constructor

{{code 21/MoreLab/SessionMiddleware.cs 16-31}}

And here’s the wrong way. Same idea, but the order session is a constructor parameter, line 22, stored in a field on line 25. If that worked, the one middleware object would keep the first session for ever: a captive dependency, again.

### Caught at startup

{{picture 21-071-0 | Caught at startup. Real output - .NET SDK 10.0.114 - MoreLab with Demo_CtorScoped=true (Development) $ Demo__CtorScoped=true dotnet run crit: Microsoft.AspNetCore.Hosting.Diagnostics[6] Application startup exception System. InvaLidOperationException: Cannot resolve scoped service 'MoreLab.OrderSession' from root provider. fail: Microsoft.Extensions.Hosting.Internal.Host[11] Hosting failed to start Unhandled exception…}}

With the wrong version switched on, the app didn’t start. And notice the first line’s level: crit, critical, the most urgent level, which you saw in the table but hadn’t met for real yet. Application startup exception: cannot resolve scoped service, `OrderSession`, from root provider. Root provider means the container for the whole app, outside any request. There’s no request, so there’s no scope, so there can’t be a scoped service. The fix is the one you just saw: move it to `InvokeAsync`. And the same rule explains the case study’s middleware, which used `context.RequestServices`: that’s the current request’s container.

### Background services and scoped services

{{picture 21-072-0 | Background services and scoped services. The problem The solution A BackgroundService is a singleton, and Ask for IServiceScopeFactory, and create a runs outside any request: there's no scope scope for each piece of work, with using. for scoped services. Dispose it when the work is done.}}

The same root-provider rule applies to background services, which you’ll meet later in this chapter. A background service is created once, like a singleton, and its work happens outside any request. So it can’t ask for a scoped service in its constructor either: you’d get this same message. When a background job needs a scoped service, for example a database context, it asks for something called `IServiceScopeFactory`, and creates its own small scope for each piece of work, inside a using block, so everything is disposed when that work is done. It’s the background equivalent of a request. I mention it so you’ll recognise the pattern; we won’t need it in TaskFlow yet.

### Why TaskFlow’s singleton repository has a lock

{{code 21/TaskFlow/Services/InMemoryTaskRepository.cs 9-24}}

Now look again at TaskFlow’s repository, which is a singleton. One list of tasks, used by every request. And requests can run at the same time, on different threads. What if two people add a task at the same moment?

{{code 21/TaskFlow/Services/InMemoryTaskRepository.cs 10-31}}

Without protection, both could read the list while it’s half changed, or get the same new id. That’s why line 10 has a lock object, and every method wraps its work in lock, opening bracket, `_lock`. Only one request at a time may be inside. The others wait their turn, for a tiny fraction of a second. So a singleton that holds changing data must be thread-safe. That’s the honest price of sharing. The database, in Chapter 23, handles this for you, which is one reason real apps keep data in a database rather than in a list.

### A mistake: the captive dependency

{{picture 21-075-0 | A mistake: the captive dependency. A singleton that asks for a scoped service keeps that one scoped object for ever ArchLab: MenuCache (singleton) asks for Basket (scoped). Switched on with Demo:Captive=true.}}

There’s one combination you must never use, and it has a memorable name: the captive dependency. A singleton is created once. If its constructor asks for a scoped service, that scoped object is created once too, and then kept, captive, inside the singleton, for ever. Every request after that sees the same old object, which was supposed to belong to just one request. `ArchLab` can switch this mistake on, with a setting called `Demo:Captive`. A menu cache, registered as a singleton, asks for a basket, registered as scoped. Let’s see what ASP.NET Core does about it.

### The mistake in code

{{picture 21-076-0 | The mistake in code. ArchLab/Program.cs if (builder.Configuration.GetValue<bool>('Demo:Captive') ) i builder. Services. AddScoped<Basket>(); builder. Services. AddSingleton<MenuCache>(Q : Ip}}

Line 24: the basket, scoped. Line 25: the menu cache, singleton. And the menu cache’s constructor takes a basket. On their own, each line looks perfectly reasonable. That’s what makes this mistake easy to make.

### In Development: the app refuses to start

{{picture 21-077-0 | In Development: the app refuses to start. Real output - .NET SDK 10.0.114 - ArchLab with Demo_Captive=true (Development) $ dotnet run ---> Cannot consume scoped service 'ArchLab.Services.Basket' from singleton 'ArchLab.Services.MenuCache'.}}

In Development, the app didn’t start at all. `builder.Build` threw an exception, and here’s its key line: cannot consume scoped service, Basket, from singleton, `MenuCache`. That’s ASP.NET Core protecting you. In Development, it checks every registration when the app is built, a feature called service validation. It’s one more reason to develop in the Development environment: mistakes like this are caught at startup, before any visitor arrives.

### In Production: it starts, and the bug is real

{{picture 21-078-0 | In Production: it starts, and the bug is real. Real output - .NET SDK 10.0.114 - ArchLab with Demo_Captive=true, ASPNETCORE_ENVIRONMENT=Production $ curl /basket (three times) Basket in this request: 6eaa4b75 Basket inside MenuCache: 3cc4e4f8 Basket in this request: f7f3af2c Basket inside MenuCache: 3cc4e4f8 Basket in this request: 43e60a9Ff Basket inside MenuCache: 3cc4e4f8}}

In Production, those checks are off by default, because they take time at startup. So the app started, and I requested `/basket` three times. Each request got its own basket: three different ids. But the basket inside the menu cache was the same in all three: the one created for the very first request, captured for ever. Imagine that basket held one customer’s order: every customer after them would see it. The rule is simple: a service may only depend on services that live at least as long as it does.

A singleton may use other singletons. A scoped service may use scoped or singleton ones. And a transient one may use anything.

{{sim lifetimes}}

## Guided exercise 2 {: data-t="3522" }

### Guided exercise 2: TaskFlow behind an interface

{{picture 21-079-0 | Guided exercise 2: TaskFlow behind an interface. ITaskRepository, InMemoryTaskRepository, TimeProvider and @inject Then check: no DateTime. Today left anywhere in TaskFlow (Ctrl+Shift+F), and every page still works.}}

Guided exercise two, in TaskFlow. Create the `ITaskRepository` interface, rename the repository class to in memory task repository, make it implement the interface, and register it with both types. Change every constructor that asked for the old class to ask for the interface. Then register `TimeProvider.System`, add the today extension method, and replace every `DateTime.Today`: in the controller and the repository through constructors, and in the views with `@inject`. Use Find in Files, control shift F, to check that none are left.

Then run the app, and test the list, a details page, adding a task with a past date, and the overdue badge.

### Recap: dependency injection

{{picture 21-080-0 | Recap: dependency injection. Register: AddSingleton / AddScoped / AddTransient<IService, Implementation>() Receive: constructors, endpoint parameters, @inject, InvokeAsync Same interface twice: the last wins; IEnumerable<T> gets all Scoped and transient objects are disposed for you Lifetime rule: depend only on equal or longer lifetimes Development checks registrations at startup}}

Before we move on to configuration, a quick recap of dependency injection, because it’s the idea you’ll use most for the rest of the course. You register a service with a lifetime, ideally behind an interface. Classes receive services through constructors, endpoint parameters, `@inject`, or `InvokeAsync`. With two registrations for one interface, the last wins, and `IEnumerable` gives you all of them. The container disposes of the objects it creates. A service may only depend on services that live as long as it does, or longer. And Development checks your registrations when the app starts, which is why you should always develop in Development.
