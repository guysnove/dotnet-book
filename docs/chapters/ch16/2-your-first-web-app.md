---
chapter: 16
lesson: 2
---

# Your first web app

### Project templates

{{picture 16-017-0 | Project templates. Real output - .NET SDK 10.0.114 $ dotnet new list # (the lines used in this course) Template Name Short Name Language Tags ASP.NET Core Empty web [c#] ,F# Web/Empty ASP.NET Core Web API webapi [c#] ,F# Web/Web API/API/Service ASP.NET Core Web App (Model-View-Controller) mvc [c#] ,F# Web/MVC ASP.NET Core Web App (Razor Pages) webapp, razor [c#] Web/MVC/Razor Pages Blazor Web App blazor [c#] Web/Blaz…}}

Let’s create a web application. In Chapter 1, you created console apps with dotnet new console. The SDK includes many more templates: starting points for different kinds of project. Here’s part of the real list, from dotnet new list. The ones that matter for this course: ASP.NET Core Empty, short name web, the smallest possible web app. Web API, for apps that send and receive JSON. Model View Controller, short name MVC, and Razor Pages, short name webapp: two ways of building web sites whose pages are made by C#.

And Console App, Class Library, and xUnit Test Project, which you know or will meet in Chapter 28. Today we start with the empty one, because it has the least code, so you can see every part clearly.

### dotnet new web

{{picture 16-018-0 | dotnet new web. Real output - .NET SDK 10.0.114 $ dotnet new web -n HelloWeb The template 'ASP.NET Core Empty' was created successfully. Processing post-creation actions... Restoring ../HeLloWeb/HeLLoWeb.csproj: Determining projects to restore... Restored ../HelloWeb/HelLoWeb.csproj (in 384 ms). Restore succeeded.}}

In a terminal, in the folder where you keep your projects, type dotnet new web, `-n`, HelloWeb. Dash n gives the project its name, and a folder with the same name. Here’s the real output: the template was created successfully, and then the packages it needs were restored.

{{picture 16-019-0 | dotnet new web. Real output - .NET SDK 10.0.114 $ # the files it created HelloWeb/HeLLoWeb.csproj HelloWeb/Program.cs HeLLoWeb/Properties/LaunchSettings.json HelloWeb/appsettings.Development.json HeLloWeb/appsettings. json}}

And here are the five files it created. Just five. A project file, `Program.cs`, two settings files, and `launchSettings.json`, in a folder called Properties. Let’s look at each one. Open the folder in VS Code.

### HelloWeb.csproj

{{code 16/HelloWeb/HelloWeb.csproj 1-9}}

First, the project file. You’ve seen project files since Chapter 1, and this one is almost the same. The one difference is on line 1: the SDK is `Microsoft.NET.Sdk.Web`, instead of plain `Microsoft.NET.Sdk`. That single word, web, gives the project everything ASP.NET Core needs. There’s nothing else to install. Line 4: the target framework is net10.0. Lines 5 and 6 switch on nullable checking and implicit usings, as in your console apps. `ImplicitUsings` is why `Program.cs` needs no using lines at the top.

### Program.cs: the whole application

{{code 16/HelloWeb/Program.cs 1-6}}

And here’s the whole application: `Program.cs`. Five lines of code. Let’s read them carefully, because every ASP.NET Core application starts this way. Line 1: `WebApplication.CreateBuilder`. A builder is an object for setting things up before the app starts. `CreateBuilder` reads the settings files, sets up logging, and prepares the Kestrel web server. Args are the command-line arguments, passed in so they can change settings too. Line 2: `builder.Build` creates the application itself, called app. Between these two lines is where you’ll later add services, like a database connection.

Line 4 is an endpoint: `MapGet`. It means: when a GET request arrives for the path slash, run this lambda, and send back what it returns: the text hello world. Lambdas, with the arrow, are exactly like the ones you wrote in C#, and like the arrow functions in JavaScript. And line 6: `app.Run` starts the web server, and waits for requests, forever, until you stop it. Any code after Run would only run when the server stops.

### Properties/launchSettings.json

{{code 16/HelloWeb/Properties/launchSettings.json 1-16}}

`launchSettings.json` says how dotnet run should start the app on your computer. It’s only used during development: it isn’t used on a real server. It has two profiles: HTTP, starting at line 4, and HTTPS, starting at line 13. When you type dotnet run, the first profile is used. Line 8: the application URL: localhost, port 5020. The template chose this number at random when it created the project, so your port will almost certainly be different. Check your own file.

Line 7, `LaunchBrowser`, asks dotnet run to open a browser for you. And lines 9 to 11 set an environment variable, `ASPNETCORE_ENVIRONMENT`, to Development. You’ll see what that changes later in this chapter.

### dotnet run

{{picture 16-023-0 | dotnet run. Real output - .NET SDK 10.0.114 $ cd HelloWeb dotnet run Using Launch settings from /home/claude/course/chapters/ch16/code/HelloWeb/Properties/LaunchSettings.json... info: Microsoft.Hosting.Lifetime[14] Now listening on: http://localhost:5020 info: Microsoft.Hosting.Lifetime[0] Application started. Press Ctrl+C to shut down. info: Microsoft.Hosting.Lifetime[0] Application is shutting down...}}

Now run it. In the terminal, go into the project folder, and type dotnet run. It builds the project, then starts it. Here’s the real output, from start to finish. Using launch settings: it found the profile. Then four messages from the app itself. Now listening on: `http://localhost:5020`. That’s the address to use. Application started: press Control C to shut down. Hosting environment: Development, from the launch settings. And the content root path: the project’s folder.

Notice that the command doesn’t finish, like a console app does. The server keeps running, waiting for requests. When you press Control and C, it stops, and prints application is shutting down, which is the last line here. While it’s running, open a second terminal, or the browser, to send it requests.

### localhost, ports, and Kestrel

{{picture 16-024-0 | localhost, ports, and Kestrel. localhost a name that always means 'this same computer' a number from 1 to 65535 that picks one program ona Port computer; web sites normally use 80 (http) and 443 (https) Kestrel the web server inside every ASP.NET Core app: it listens on the port and receives requests an app on localhost can't be reached from other computers; Only you that's what deployment is for}}

A few words in that output deserve a clear explanation. Localhost is a special name that always means this same computer. A request to localhost never leaves your machine. The number after the colon is the port. A computer can run many programs that talk over the network, and the port number picks which one should receive a request. Real web sites use port 80 for HTTP, and 443 for HTTPS. Browsers add those for you, which is why you never type them. During development, each project uses its own random port, so several can run at once. Kestrel is the web server inside every ASP.NET Core app.

It listens on that port, receives each request, and hands it to your code. In older Windows applications, a separate server program called IIS did this job. Kestrel is built in, and runs everywhere. And because it’s on localhost, only you can visit it. Putting it on a server that the world can reach is called deployment, and it’s Chapter 29.

### Where’s Main?

{{picture 16-025-0 | Where’s Main?. Top-level statements Program.cs has no class and no Main: the compiler writes them for you The same in Chapter1 your first console apps worked the same way can still go at the bottom of Program.cs, or in their classes and records own files the command-line arguments still exist, as a variable called args args}}

You may have noticed that `Program.cs` has no class, and no Main method. Where does the program start? This style is called top-level statements. The compiler wraps your lines in a hidden class and Main method, so the first line of the file is where the program starts. Your console apps from Chapter 1 worked exactly the same way. You can still add classes and records at the bottom of the file, as CafeApi does, or better, in their own files as the app grows.

And the command-line arguments are still available, in a variable called args, which is why the first line passes args to create builder.

### Three real requests

{{picture 16-026-0 | Three real requests. Cx x) Real output - .NET SDK 10.0.114 - answered by HelloWeb $ curl -i http://localhost:5020/nothing HTTP/1.1 404 Not Found Content-Length: 0 Date: (the date and time) Server: Kestrel $ curl -i -X POST http://Localhost:5020/ HTTP/1.1 405 Method Not Allowed Content-Length: 0 Date: (the date and time) Server: Kestrel Allow: GET}}

You’ve already seen the response for `/`: 200 OK, hello world. Here are two more real requests to the same app. Slash nothing: 404 not found, with a content length of zero: no body at all. There’s no endpoint for that path, so ASP.NET Core answered not found by itself. And a POST to slash. Dash capital X POST tells curl to use the POST method. The answer: 405 method not allowed, with a header called allow: GET.

The path exists, but only for GET, because the endpoint was created with map get. Even this tiny app follows the HTTP rules exactly.

### The https profile

{{picture 16-027-0 | The https profile. Real output - .NET SDK 10.0.114 $ dotnet run --launch-profile https warn: Microsoft.AspNetCore.Server.KestreL.Core.KestrelServer[8] The ASP.NET Core developer certificate is not trusted. For information about trusting the ASP.NET Core developer certificate, see https://aka.ms/aspnet/https-trust-dev-cert info: Microsoft.Hosting.Lifetime[14] Now Listening on: https://localhost: 7144 info: Microsoft.H…}}

Real web sites use HTTPS: the same HTTP, but encrypted, so nobody between the browser and the server can read or change it. You can try it locally with the second launch profile: dotnet run, `--launch-profile`, HTTPS. Now the app listens on two addresses: HTTPS on port 7144 and HTTP on port 5020. And a warning: the ASP.NET Core developer certificate is not trusted. Encryption needs a certificate. The SDK creates one for localhost, but your computer must be told to trust it. On Windows and Mac, the command dotnet `dev-certs` HTTPS `--trust` does that, once. Until then, browsers show a warning page.

{{picture 16-028-0 | The https profile. Real output - .NET SDK 10.0.114 $ curl -ik https://localhost: 7144/ HTTP/2 200 content-type: text/plain; charset=utf-8 date: (the date and time) server: Kestrel Hello World!}}

And curl, with `-k`, which tells curl to accept the untrusted certificate. The answer: HTTP/2, 200 hello world. Over HTTPS, curl and Kestrel agreed to use HTTP version two, a faster version, so the headers are written in lower case. The content is identical. In this course, the HTTP profile is enough on your own computer, and Chapter 29 sets up HTTPS for real.
