---
chapter: 21
lesson: 0
---

# 21. Understanding ASP.NET Core Architecture

For five chapters, you’ve been building TaskFlow. Along the way, you’ve typed lines like `builder.Services.AddSingleton`, `app.UseRouting`, and edited files called `appsettings.json`, often with a promise that we’d explain them later. This is that chapter. You’ll learn what the host is, how the middleware pipeline really works, how dependency injection decides which object to give you and when to create a new one, where settings come from, and how logging works.
{ .lead }

And TaskFlow will change in ways that prepare it for the database, two chapters from now. As always, everything was really built and run, on .NET 10, including several mistakes, so you’ll see the real error messages, and one bug that only appears when two people use the app at the same moment.

You’ll need TaskFlow, as you left it at the end of Chapter 20. And a new project called `ArchLab`. It was made with `dotnet new web`, the empty template, so there’s nothing in it except the experiments for this chapter. An empty project is the clearest place to see the architecture, without views or controllers in the way. Two small projects for the case study, which differ by one line. And the solutions to the independent exercises. Everything here comes with ASP.NET Core: nothing to install.

Here’s the first part of `ArchLab`’s `Program.cs`, so you know your way around it. It follows the same shape as every app. Line 4: `CreateBuilder`.

Line 29: `Build`. Below it, which we’ll see later, come three middleware and a set of small endpoints, one per experiment. Each experiment is switched on by a request to its own address, or by a setting, so you can repeat every one of them yourself.

## What you will be able to do

- Explain what WebApplication.CreateBuilder and Build() set up
- Order middleware correctly, write it as a class, and short-circuit
- Register services with the right lifetime, behind an interface
- Spot a captive dependency and per-request data in a singleton
- Read settings from files, environment variables and the command line
- Use the options pattern, with validation at startup
- Write useful, structured log messages, and filter them
- Add a background service and a health check

{{lessons}}
