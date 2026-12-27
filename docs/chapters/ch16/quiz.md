---
chapter: 16
---

# Quiz and summary for chapter 16

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- HTTP: requests (method, path, headers, body) and responses (status, headers, body)
- .NET is a runtime and an SDK; ASP.NET Core is its web framework, with the Kestrel server
- `dotnet new web` and `dotnet run`; Program.cs has a builder, Build, MapGet and Run
- Endpoints return text, JSON or HTML; route parameters, constraints, query strings, Results
- The pipeline: middleware in order; static files from wwwroot
- Settings (appsettings.json, environment variables), environments, services

Let’s sum up. The web runs on HTTP: requests with a method, a path, and headers, and responses with a status code, headers, and a body. .NET is the runtime plus the SDK, and ASP.NET Core is its web framework, with the Kestrel web server built in. `dotnet new web` creates an app, and `dotnet run` starts it. `Program.cs` creates a builder, builds the app, maps endpoints, and runs. Endpoints return text, JSON, or HTML, read route parameters and query strings, and use `Results` for the right status code. Every request passes through the pipeline of middleware, in order. Static files are served from wwwroot.

And apps read settings from `appsettings.json` and environment variables, behave differently in Development and Production, and get their services by dependency injection.
