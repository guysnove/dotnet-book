---
chapter: 21
lesson: 1
---

# The host and environments

## Why this matters {: data-t="221" }

### Four questions you may have had since Chapter 17

{{picture 21-006-0 | Four questions you may have had since Chapter 17. Why AddSingleton for the repository? What would AddScoped or AddTransient have changed? Where does 'Development' come from? And how does appsettings.Development.json get used? Does the order of app.Use... lines matter? What happens if UseRouting comes later? Who prints 'Now listening on...'? And how write my own messages there?}}

Let’s start with four questions. You may have asked yourself some of them while typing TaskFlow’s `Program.cs`. Why did the repository use add singleton? What would add scoped, or add transient, have changed? The answer explains a bug you’ll see later in this chapter, where one visitor gets another visitor’s greeting. Does the order of the `app.Use` lines matter? Yes, very much, and you’ll see exactly why. Where does the word Development come from, and how does the app know to read `appsettings.Development.json`?

And who prints those lines in the terminal, like now listening on? How do you add your own? By the end of this chapter, you’ll be able to answer all four, and you’ll read `Program.cs` like a map.

## The big picture {: data-t="280" }

### From dotnet run to a response

{{picture 21-007-0 | From dotnet run to a response. CreateBuilder(args) builder.Build() configuration, logging, services the app: services fixed; each request for ever app.Use... app.Map... goes through the pipeline middleware and endpoints}}

Here’s the whole story of a web app’s life, in six boxes. Every ASP.NET Core app follows it, including TaskFlow. First, `CreateBuilder`. It reads the configuration, sets up logging, and starts a list of services, with many already in it. Then your own lines add services to that list: controllers, the repository, options. Then build. It creates the app, and from this point, the list of services can’t change. Then `app.Use` and `app.Map` lines describe the pipeline: the middleware each request passes through, and the endpoints that can answer it.

Then `app.Run` starts the web server, Kestrel, which listens for requests, and doesn’t return until the app stops. And from then on, every request goes through the pipeline. The first five boxes happen once, when the app starts. The last one happens thousands of times. Keep this picture in mind: each section of this chapter zooms into one box.

## The host {: data-t="357" }

{{picture 21-008-0 | The host. The host: the object that owns your app's configuration, logging, services and web server; WebApplication.CreateBuilder(args) creates it with sensible defaults; builder.Build() finishes it.}}

Let’s zoom into the first box. ASP.NET Core calls the thing that runs your app the host. You never see it named in `Program.cs`, but it’s there. The host owns four things that every request will need: the configuration, the logging system, the list of services, and the web server. Create builder makes a host with sensible defaults for all four, and build finishes it. Let’s see the defaults.

### What WebApplication.CreateBuilder(args) sets up for you

{{picture 21-009-0 | What WebApplication.CreateBuilder(args) sets up for you. Part Default (what you've been using); Environment from ASPNETCORE_ENVIRONMENT (Production if not set); appsettings.json, appsettings.{Environment}.json, user secrets; Configuration (Development), environment variables, command line; console, debug output and a few others; levels from the Logging; Logging section; a dependency injection container, already holding the framework's; Services own services; Web server Kestrel, on the addresses from launchSettings.json or --urls}}

Here’s what create builder sets up, without you writing a line. The environment: a name, usually Development or Production, read from a variable called `ASPNETCORE_ENVIRONMENT`. If it isn’t set, the answer is Production. That’s on purpose: forgetting to set it should never accidentally show developer error pages to the public. The configuration: settings read from five kinds of places, in this order. You’ll see each of them later. Logging, writing to the console, which is why you see messages in the terminal, among other places.

A dependency injection container: the list of services, which already holds the framework’s own services before you add any. And Kestrel, ASP.NET Core’s web server, listening on the addresses from `launchSettings.json`.

### Kestrel signs every response

{{picture 21-010-0 | Kestrel signs every response. Real output - .NET SDK 10.0.114 - the headers of ArchLab's GET / (curl -i); $ curl -i Localhost:5301/; HTTP/1.1 200 OK; Content-Type: text/plain; charset=utf-8; Date: (the date and time); Server: Kestrel; Transfer-Encoding: chunked; ArchLab is running.}}

You’ve seen Kestrel’s name before, without noticing. Here’s a real response from `ArchLab`, with its headers. Server: Kestrel. Every response you’ve received with curl in this course was sent by Kestrel. Kestrel is ASP.NET Core’s own web server, built in, and it runs on Windows, Mac, and Linux. On your computer, it talks to the browser directly. On many real servers, another program sits in front of it, called a reverse proxy, which handles things like certificates, and passes requests on to Kestrel. Chapter 29 shows a real example. Your code doesn’t change either way.

### ArchLab: asking the host about itself

{{code 21/ArchLab/Program.cs 66-70}}

`ArchLab` has an endpoint that asks the host about itself. Line 66: `MapGet`, `/host`, with a parameter of type `IWebHostEnvironment`. Minimal API endpoints can ask for services as parameters, and dependency injection fills them in. It returns four lines: the environment’s name, the application’s name, the content root, the folder the app runs from, and a number: how many services were registered before build. That number was saved on line 28 of `Program.cs`, just before `builder.Build`.

### GET /host

{{picture 21-012-0 | GET /host. Real output - .NET SDK 10.0.114 - ArchLab, dotnet run (path shortened); curl Localhost:5301/host; Environment: Development; Application: ArchLab; Content root: /home/you/projects/ArchLab; Services registered before Build(): 120}}

And here’s the real answer. Environment: Development, from the launch profile, which sets that variable for you when you use dotnet run. Application: `ArchLab`. The content root: the project folder. That’s where the app looks for `appsettings.json`, and the reason dotnet run should be started in the project folder, or with the project option. And the surprise: 120 services were registered before build. `ArchLab`’s own lines add only a few. Almost all the others were added by ASP.NET Core: logging, configuration, routing, the options system, and many more. That’s the hidden work behind one line, `CreateBuilder`.

### The lines you see every time you start an app

{{picture 21-013-0 | The lines you see every time you start an app. Real output - .NET SDK 10.0.114 - ArchLab's first lines in the terminal; $ dotnet run; info: Microsoft.Hosting.Lifetime[14]; Now Listening on: info: Microsoft.Hosting.Lifetime[0]; Application started. Press Ctrl+C to shut down. info: Microsoft.Hosting.Lifetime[0]; Hosting environment: info: Microsoft.Hosting.Lifetime[0]; Content root path: /home/you/projects/ArchLab}}

Now we can read the lines every app prints at startup. They’re log messages, written by the host itself, with the category `Microsoft.Hosting.Lifetime`. Now listening on: Kestrel has started, at this address. Application started: the pipeline is ready, and requests can arrive. Hosting environment: Development. And `ContentRootPath`: the folder you just saw. So whenever something about settings seems wrong, read these four lines first. They tell you which environment, and which folder, the app is really using.

### Two phases: the builder, then the app

{{picture 21-014-0 | Two phases: the builder, then the app. builder (before Build) app (after Build); builder.Services, builder.Configuration, app.Use..., app.Map..., app.Run(): describe builder.Logging, builder.Environment: what happens to each request. Services describe what the app needs. can be used, not added.}}

So `Program.cs` has two phases, separated by `builder.Build`. Before build, you work with the builder: you add services, adjust configuration, and set up logging. You’re describing what the app will need. After build, you work with the app: you add middleware and endpoints, and finally run it. You can use services here, but not add new ones. If you try to add a service after build, you get an error: the list is read-only by then. That’s why TaskFlow’s `Program.cs` always has the services first, and the pipeline second.

### In older tutorials: Startup.cs

{{picture 21-015-0 | In older tutorials: Startup.cs. Before .NET 6 Since .NET 6 (this course); Program.cs created the host; a Startup Everything in Program.cs: class had ConfigureServices (services) and builder.Services... for services, app.Use... Configure (pipeline). for the pipeline. Same ideas, less code.}}

A note for when you search the web. Many tutorials, and many existing projects, were written for older versions of ASP.NET Core, and they look different. Before .NET 6, a class called Startup had two methods: `ConfigureServices`, where services were added, and Configure, where the pipeline was built. `Program.cs` only created the host. Since .NET 6, which this course uses, all of it lives in `Program.cs`: `builder.Services` for the services, and `app.Use` for the pipeline.

The ideas are exactly the same, so when you see a Startup class, translate: `ConfigureServices` is the part before build, and Configure is the part after. Older projects still work. They’re just organised differently.

## Environments {: data-t="747" }

### Where ’Development’ comes from: launchSettings.json

{{code 21/TaskFlow/Properties/launchSettings.json 1-12}}

Now, environments. Remember the startup line, hosting environment: Development? Here’s where it comes from: `Properties/LaunchSettings.json`. It describes launch profiles: ways to start the app from your computer. The http profile, on lines 4 to 12: the address to listen on, line 8, and line 10: an environment variable, `ASPNETCORE_ENVIRONMENT`, equals Development. Dotnet run uses the first profile by default, so every time you’ve started TaskFlow, it ran in Development. `launchSettings.json` is only for your own computer: it isn’t used when an app is published and runs on a server.

There, the environment comes from a real environment variable, and if none is set, it’s Production. That’s the safe default you saw earlier.

### Changing the address: --urls

{{picture 21-017-0 | Changing the address: --urls. Real output - .NET SDK 10.0.114 - MoreLab, whose launch profile says port 5304; $ dotnet run -- --urls http://Localhost:5399; info: Microsoft.Hosting.Lifetime[14]; Now Listening on: http://localhost:5399; curl Localhost:5399/ HTTP/1.1 200 OK}}

Launch settings also gives the address. You can override it, because the address is configuration too: a key called urls. I started `MoreLab` with `--urls`, and a different port, on the command line. The host said: now listening on, port 5399, and a request to that port got 200 OK. That’s useful when a port is already taken by another app, which happened to me several times while making this course. And it’s how hosting platforms tell an app where to listen: often with an environment variable, `ASPNETCORE_URLS`, which is the same setting, from a different source.

### TaskFlow’s /debug/routes, Development only

{{picture 21-018-0 | TaskFlow’s /debug/routes, Development only. Real output - .NET SDK 10.0.114 - TaskFlow, GET /debug/routes; $ curl Localhost:5135/debug/routes; {controller=Home}/{action=Index}/{id?}; status/{code:int}; tasks; tasks/{id:int:min(1)}; tasks/{id:int:min(1)}/done; tasks/{id:int:min(1)}/edit; Tasks/Create; Tasks/Details/{id:int}; tasks/new}}

Environments are also a way to keep developer tools away from the public. TaskFlow’s `/debug/routes`, from Chapter 18, is only mapped when Is Development is true. Here’s its real output today: every controller route. Notice what isn’t listed: `/health`, and `/debug/routes` itself. They aren’t controller actions, so the list, which only keeps endpoints with a controller action descriptor, leaves them out. A tool only shows what it was written to show. And in Production, the map get line never runs, so this address isn’t part of the app at all.

### Three environment names you’ll meet

{{picture 21-019-0 | Three environment names you’ll meet. Name Where Typical differences; developer error pages, detailed logs, user; secrets, service checks like Production, but with test data and its Staging a test copy of the real site own settings the real site friendly error pages, HSTS, real secrets; the default}}

There are three conventional environment names. Development, on your own computer, with all the help switched on. Staging: a test copy of the real site, which behaves like Production, but uses test data. Teams try a new version there before visitors see it. And Production: the real site. You can invent other names too. The environment is just a word, and your code, and your settings files, decide what it changes.

### MoreLab in Development, then in Staging

{{picture 21-020-0 | MoreLab in Development, then in Staging. Real output .NET SDK 10.0.114 - MoreLab (a second small lab), GET / and GET /boom; $ dotnet run #; Environment: Development (IsDevelopment: True); Open 8:00 to 17:00; "Banner": "Welcome to Sunny Café", GET /boom HTTP/1.1 500 Internal Server Error (developer error details); $ ASPNETCORE_ENVIRONMENT=Staging dotnet run; Environment: Staging (IsDevelopment: False); Open 8:00 to 17:00; "Banner": "STAGING: test data only"; GET /boom HTTP/1.1 500 Internal Server Error body)}}

To show more ideas without crowding Arch Lab, I made a second small lab, called `MoreLab`. It has a settings file just for Staging, `appsettings.Staging.json`, with a different banner. Here it is in Development: `IsDevelopment`, true, and the normal banner, welcome to Sunny Café. A request to `/boom`, which throws an exception on purpose, got a 500 with the developer’s error details, including the file and line number. Then in Staging. `IsDevelopment` is false. The banner came from the Staging file: staging, test data only.

And `/boom` still gave 500 but with an empty body: no details for strangers. `MoreLab` has no friendly error page, which is why the body is empty. TaskFlow’s exception handler would show its error page here. One app, three environments, and none of the code checks the name, except through `IsDevelopment`.
