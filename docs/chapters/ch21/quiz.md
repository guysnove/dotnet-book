---
chapter: 21
---

# Quiz and summary for chapter 21

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 21-181-0 | What you learned in this chapter. CreateBuilder sets up configuration, logging, services and Kestrel; Build() fixes the services Middleware: nested boxes; order matters; Use, Run, Map, classes; short-circuits; DI: register behind interfaces; transient, scoped, singleton; Never: per-request data in singletons, or singletons depending on scoped services Configuration: files, user secrets, environment variables, command line (later wins) Options: typed settings, validated at startup; Logging: levels, categories, templates; hosted services; /health}}

Let’s sum up. Create builder sets up configuration, logging, services, and the web server. Build fixes the list of services. Middleware works like nested boxes, so order matters. You can use, run, map, write classes, and stop a request early. Dependency injection gives your classes what they ask for, ideally through interfaces, with one of three lifetimes. And there are two lifetime mistakes to avoid: per-request data in singletons, and captive dependencies. Configuration comes from several sources, and later ones win.

The options pattern gives you typed settings, checked when the app starts. And logging, background services, and health checks help you, and your hosting platform, see what the app is doing.

### Reading any Program.cs: a checklist

{{picture 21-182-0 | Reading any Program.cs: a checklist. Find builder.Build(): services above, pipeline below; List the services: what lifetime, behind which interface? Read the middleware top to bottom: what wraps what? Find the endpoints: MapControllerRoute, MapGet, MapHealthChecks... Check the settings: which sections, validated on start? Check the environment-specific parts: IsDevelopment()}}

Finally, a checklist for reading any ASP.NET Core project, whether it’s yours, a colleague’s, or one from a tutorial. Find `builder.Build`. Services are above it, the pipeline below. List the services: what lifetime does each have, and is it registered behind an interface? Read the middleware from top to bottom, and picture the nested boxes. Find the endpoints: controller routes, `MapGet`, health checks. Check the settings classes, and whether they’re validated on start. And look for `IsDevelopment`: what changes between your computer and the real site? With these six questions, `Program.cs` stops being a list of magic lines, and becomes a map of the app.

### Three habits to keep

{{picture 21-183-0 | Three habits to keep. Read the startup lines; environment, content root, listening address: check them first when something seems odd; Predict, then run; write down what you expect, then compare with the real console; Fail early, loudly; ValidateOnStart, Development's checks, clear log messages}}

And three habits from this chapter, which will save you hours. Read the startup lines. Hosting environment, content root path, and now listening on answer half of all it doesn’t work questions before you’ve written a line of debugging code. Predict, then run. Before an experiment, write down what you expect. When reality disagrees, as it did with the command-line provider appearing twice, that’s exactly where you learn something. And fail early, and loudly. Validate settings on start, develop in Development so service problems are caught at startup, and write log messages that say what happened, to what. An app that refuses to start with a clear message is far better than one that starts, and quietly does the wrong thing.

### Promises kept, and promises made

{{picture 21-184-0 | Promises kept, and promises made. Topic Chapter; AddSingleton explained; lifetimes; middleware order; Development; kept logging 21 next SQL and databases 22 next a database behind ITaskRepository; ConnectionStrings 23 later sign-in; context.User; UseAuthorization in action 25 later tests with a fake TimeProvider and a fake repository 28; later Production settings, logs and /health on a real server 29}}

Finally, let’s check our promises. Several earlier chapters said: we’ll explain this later. This chapter explained add singleton, lifetimes, middleware order, the Development environment, and logging. And it made new promises. Next chapter: databases and SQL. Chapter 23: a database behind the `ITaskRepository` interface, found through a connection string. Chapter 25: sign-in, the user on the context, and authorization doing real work. Chapter 28: tests, with a fake time provider and a fake repository. And Chapter 29: production settings, logs, and health checks on a real server.

