---
chapter: 16
lesson: 5
---

# Templates and packages

## Project templates {: data-t="3175" }

### The MVC template: what’s inside

{{picture 16-063-0 | The MVC template: what’s inside. Real output - .NET SDK 10.0.114 - dotnet new mvc -n MvcPeek $ # the files (not counting bin, obj and wwwroot/lib) MvcPeek/MvcPeek.csproj MvcPeek/Program.cs MvcPeek/appsettings.Development.json MvcPeek/appsettings. json MvcPeek/Controllers/HomeController.cs MvcPeek/Models/ErrorViewModel.cs MvcPeek/Properties/LaunchSettings. json MvcPeek/Views/_ViewImports.cshtml MvcPeek/Views/_ViewStar…}}

The empty template is perfect for learning, but real web sites usually start from a bigger template. Here are the files of a new MVC project, from dotnet new MVC. There are more of them, but you already recognise `Program.cs`, the project file, the settings, and wwwroot. The new folders are the letters of MVC. Controllers: C# classes whose methods answer requests. Views: Razor files, ending in `.cshtml`, which are HTML with C# mixed in.

And Models: classes that hold the data passed between them. Model, View, Controller. The layout file, `_Layout.cshtml`, holds the HTML shared by every page: the head, the navigation, and the footer. It includes the viewport line from Chapter 14. wwwroot also has a folder called lib, not shown here, with about nine and a half megabytes of ready-made libraries: Bootstrap, for styling, and j Query. You’ll learn this structure step by step in the next chapter, because it’s how TaskFlow will be built.

### MvcPeek: Program.cs

{{code 16/MvcPeek/Program.cs 1-16}}

And the MVC template’s `Program.cs`. It’s longer, but it uses exactly the ideas from this chapter. Line 4 registers a service: controllers with views, the MVC framework itself. Lines 9 to 14: only when the environment is not Development, use an exception handler, a friendly error page at `/Home/Error`, instead of the developer page. And HSTS, a security header which tells browsers to always use HTTPS.

{{code 16/MvcPeek/Program.cs 14-29}}

Then more middleware, in order: redirect to HTTPS, routing, and authorization, which you’ll use for logins in Chapter 25. `MapStaticAssets` serves wwwroot’s files, with extra optimisations. And `MapControllerRoute`: a pattern for turning paths into controllers and methods. `/home` `/Privacy` runs the Home controller’s Privacy method. Chapter 18 is all about routing.

### MVC and Razor Pages: the same starting page

{{picture 16-066-0 | MVC and Razor Pages: the same starting page. e e localhost:5266/ MvcPeek Home Privacy Welcome Learn about building Web apps with ASP.NET Core. © 2026 - MvcPeek - Privacy}}

Here’s the MVC template, really running: a navigation bar, a welcome heading, and a footer, styled with Bootstrap. I also ran the Razor Pages template, and its first page looks exactly the same, apart from the name in the corner. The difference is inside. In MVC, a request goes to a controller, which chooses a view. In Razor Pages, each page is a file in a Pages folder, with its own small C# class next to it. Both are good, and both use Razor.

This course uses MVC for TaskFlow, because it separates the parts clearly, which helps as an application grows, and because it’s the most common style in job adverts and existing projects.

### A first look at publishing

{{picture 16-067-0 | A first look at publishing. Real output - .NET SDK 10.0.114 $ dotnet publish -c Release -o publish # in HelloWeb Determining projects to restore... ALL projects are up-to-date for restore. HelloWeb -> ../HeLLoWeb/bin/Release/net10.0/HelloWeb.dLL HelloWeb -> ../publish/}}

Before we move to the exercises, a first look at where all this ends up. Dotnet publish, with `-c` Release, builds an optimised version of the app, and copies everything a server needs into one folder. Here’s the real output for HelloWeb.

{{picture 16-068-0 | A first look at publishing. Real output - .NET SDK 10.0.114 $ # the files in publish HeLLoWeb HeLLoWeb.deps.json HelloWeb. dll HeLLoWeb. pdb HeLLoWeb.runtimeconfig.json HeLLoWeb.staticwebassets.endpoints.json appsettings.DeveLopment. json appsettings. json web.config (105 KB in total)}}

And the files: 9 of them, about 105 kilobytes. `HelloWeb.dll` is your compiled code, plus a small launcher, the settings files, and files that describe the app’s dependencies. There’s no C# source code at all. Copy this folder to a server with the .NET runtime, and it runs. Chapter 29 does this for real, for TaskFlow.

### Working in VS Code

{{picture 16-069-0 | Working in VS Code. C# Dev Kit Microsoft's VS Code extension for C#: errors as you type, Intellisense, and a Solution Explorer F5 starts the app with the debugger, so breakpoints from Run and debug Chapter 10 work in endpoints Terminal Ctrl+* opens a terminal inside VS Code, for dotnet run and curl on Windows, Visual Studio (Community edition is free) does Visual Studio all of this too}}

A few tips for working on web apps in VS Code. If you haven’t already, install the C# Dev Kit extension from Microsoft. It shows errors as you type, suggests names, and adds a Solution Explorer. F5 starts the app with the debugger attached. Set a breakpoint inside an endpoint, as you learned in Chapter 10 then send a request from the browser or curl: the app pauses on that line, and you can inspect the request’s values. Control and the backtick key opens a terminal inside VS Code, where you can run dotnet run in one terminal, and curl in another.

And on Windows, Visual Studio, whose Community edition is free for learning, does all of this too, with more built-in tools. Everything in this course works with either. I’m describing these editors rather than recording them.

### Which template, when?

{{picture 16-070-0 | Which template, when?. Template Short name Use it for ASP.NET Core Empty web learning; tiny services; full control Web App mvc web sites with many pages: TaskFlow (Model-View-Controller) (Chapter 17) Web App (Razor Pages) webapp page-focused sites; a simpler structure Web API webapi JSON for apps and JavaScript (Chapter 26) interactive pages written in C# instead of Blazor Web App blazor JavaScript}}

Here’s a summary of when to use each template. Empty, for learning and very small services, as in this chapter. MVC, for web sites with many pages. That’s TaskFlow, from the next chapter. Razor Pages, for page-focused sites, with a simpler structure. Web API, for applications that only send and receive JSON, for phone apps, or for JavaScript in the browser. That’s Chapter 26. And Blazor, which lets you write interactive pages in C# instead of JavaScript. It’s outside this course, but worth knowing about. All of them are the same ASP.NET Core underneath: the same builder, pipeline, settings, and services.

### You’ve already used ASP.NET Core: ServeHere

{{code 15/ServeHere/Program.cs 4-19}}

Here’s a nice surprise: you’ve already used two ASP.NET Core apps. FormEcho in Chapter 12, and ServeHere in Chapter 15. Here’s ServeHere’s `Program.cs` again. Now you can read every line. Line 7: `CreateBuilder`. Line 8 sets the address in code, instead of in launch settings, so it’s always port 5090. Line 9 clears the logging providers, to keep its console quiet. Line 10: build. Lines 13 to 16: default files and static files, but from a different folder: the folder above the project, so it can serve every example in Chapter 15’s code folder. A file provider says where the files are.

{{code 15/ServeHere/Program.cs 14-29}}

And lines 19 to 25: `MapPost`, `/echo`, which reads the request body, prints it, and answers with a small JSON object. Then `app.Run`. Builder, middleware, endpoints, run: the same shape as everything in this chapter.

## Packages {: data-t="3650" }

### NuGet: adding a library

{{picture 16-073-0 | NuGet: adding a library. Real output - .NET SDK 10.0.114 $ dotnet add package Humanizer.Core info : Adding PackageReference for package 'Humanizer.Core' into project '‘../PackageDemo/PackageDemo.csproj'. info : Restoring packages for ../PackageDemo/PackageDemo.csproj... info : PackageReference for package 'Humanizer.Core' version '3.0.10' added to file '../PackageDemo/PackageDemo.csproj'. log : Restored ../PackageDem…}}

One more tool you’ll use constantly: NuGet, the package manager for .NET. A package is a library: code written by someone else, which you can use in your project. There are hundreds of thousands, on `nuget.org`, including Entity Framework Core, which you’ll use for databases in Chapter 23. Here’s a real example. Humanizer is a popular, free package that turns values into friendly English. In the project folder: dotnet add package `Humanizer.Core`. It downloaded version 3.0.1 oh, added a reference to the project file, and restored it.

### PackageDemo: the project file and Program.cs

{{code 16/PackageDemo/Program.cs 1-14}}

The project file gained three lines: an item group, with a package reference, `Humanizer.Core`, version 3.0.1 oh. That’s all a package is to your project: a name and a version. Anyone who builds the project gets the same version automatically. Line 2: using Humanizer. Line 9: `TimeSpan.FromMinutes`, then `.Humanize`, with two, meaning up to two parts. And line 12: the word item, `.ToQuantity`, with a count.

### PackageDemo, really running

{{picture 16-075-0 | PackageDemo, really running. Cx x) Real output - .NET SDK 10.0.114 - answered by PackageDemo $ GET /wait/90 Your table will be ready in 1 hour, 30 minutes. $ GET /wait/5 Your table will be ready in 5 minutes. $ GET /items/1 You ordered 1 item. $ GET /items/3 You ordered 3 items.}}

The real answers. 90 minutes: your table will be ready in one hour, 30 minutes. Five minutes: five minutes. And one item, three items: singular and plural, handled for you. A small thing, but writing and testing it yourself would take time. Before adding a package to a real project, check that it’s popular, still maintained, and has a licence that allows your use. Every package you add is code you’re trusting.
