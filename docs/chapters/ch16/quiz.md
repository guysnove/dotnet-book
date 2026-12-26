---
chapter: 16
---

# Quiz and summary for chapter 16

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 16-107-0 | What you learned in this chapter. HTTP: requests (method, path, headers, body) and responses (status, headers, body); = runtime + SDK; ASP.NET Core is its web framework, with the Kestrel server; dotnet new web dotnet run; Program.cs: builder, Build, MapGet, Run; Endpoints return text, JSON or HTML; route parameters, constraints, query strings, Results; The pipeline: middleware in order; static files from wwwroot; Settings (appsettings.json, env vars), environments, services}}

Let’s sum up. The web runs on HTTP: requests with a method, a path, and headers, and responses with a status code, headers, and a body. `.NET` is the runtime plus the SDK, and ASP.NET Core is its web framework, with the Kestrel web server built in. Dotnet new web creates an app, and dotnet run starts it. `Program.cs` creates a builder, builds the app, maps endpoints, and runs. Endpoints return text, JSON, or HTML, read route parameters and query strings, and use Results for the right status code. Every request passes through the pipeline of middleware, in order. Static files are served from wwwroot.

And apps read settings from `appsettings.json` and environment variables, behave differently in Development and Production, and get their services by dependency injection.

