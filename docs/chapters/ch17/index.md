---
chapter: 17
lesson: 0
---

# 17. Building Your First ASP.NET Core Web Application

In the last chapter, you met the server side of the web. You created small ASP.NET Core apps, sent them requests, and read exactly what came back. In this chapter, TaskFlow, the project that runs through the whole book, becomes a real web application. Its pages will be built by the server, in C#, using a pattern called MVC: model, view, controller. It’s one of the most widely used ways to organise a web application, and once you understand it, you’ll recognise it in many other frameworks and languages. As always, everything you’ll see was really run.
{ .lead }

The apps were built with .NET 10, run with `dotnet run`, and visited with the Chromium browser, and with curl. Every page, every error message, and every line of console output in this chapter is real. Where something didn’t go as planned, I’ll show you that too, because those moments teach the most.

## What you will be able to do

- Create an ASP.NET Core MVC project and explain every folder in it
- Explain the Model-View-Controller pattern, and how a URL reaches an action
- Write controllers and actions that return views, text, JSON, 404s and redirects
- Write Razor views: expressions, @if, @foreach, models and tag helpers
- Use a shared layout, \ViewStart and _ViewImports for consistent pages
- Build TaskFlow’s list, details and add-task pages, and find common bugs

{{lessons}}
