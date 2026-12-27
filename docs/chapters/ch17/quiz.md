---
chapter: 17
---

# Quiz and summary for chapter 17

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- MVC: the controller decides, the model is the data, the view displays it
- `dotnet new mvc`: Controllers, Models, Views, wwwroot, Program.cs
- The default route `{controller=Home}/{action=Index}/{id?}`
- Action results: View, Content, Json, NotFound, RedirectToAction
- Razor: `@value` (encoded), `@{ }`, `@if`, `@foreach`, `@model`, tag helpers
- `_Layout` with `@RenderBody`, `_ViewStart`, `_ViewImports`, ViewData, TempData
- Forms: `[HttpGet]` and `[HttpPost]`, anti-forgery tokens, Post-Redirect-Get
- Services: AddSingleton or AddScoped, and how to debug by logging

Let’s sum up. MVC splits the work: the controller receives the request and decides, the model is the data, and the view displays it. `dotnet new mvc` creates the project, with folders for controllers, models, views, and public files. The default route turns an address into a controller, an action, and an optional id. Actions return results: a view, text, JSON, `NotFound`, or a redirect. Razor mixes HTML and C#, encodes every value, and uses tag helpers to write addresses for you.

The layout gives every page the same frame, chosen by `_ViewStart`, with shared `using` lines in `_ViewImports`. `ViewData` passes small values, like the title, and `TempData` survives one redirect. Forms use separate GET and POST actions, an anti-forgery token, and the Post, Redirect, Get pattern. And a service’s lifetime matters: singleton for TaskFlow’s in-memory repository. When something mysterious happens, log, and look at the evidence.

### TaskFlow’s journey so far

| Chapter | TaskFlow became… |
| --- | --- |
| 11 and 12 | an HTML page, and an add-task form that went nowhere |
| 13 and 14 | styled, responsive and accessible |
| 15 | interactive in the browser, with JavaScript and localStorage |
| 16 | served by ASP.NET Core, with a JSON API in memory |
| 17 | an MVC application: pages built by the server, add and done |
| Next | better addresses, validation, reusable views, then a database |

Let’s look back at how far TaskFlow has come, because it’s worth noticing your progress. In Chapters 11 and 12, it was a single HTML page, with a form that didn’t send anything anywhere. In 13 and 14, you styled it, made it work on phones, and checked its accessibility. In 15, JavaScript made it interactive, saving tasks in the browser. In 16, it got its first server, with a small JSON API. And now, in 17, it’s a real MVC application, with pages built by the server, a form that adds tasks, and buttons that change them. Coming up: better addresses, proper validation, reusable pieces of views, and then, from Chapter 22, a real database, so that tasks finally survive a restart.
