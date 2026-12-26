---
chapter: 16
lesson: 1
---

# Servers, HTTP and .NET

## Why a server? {: data-t="137" }

### What a server can do that a folder of files can’t

{{picture 16-002-0 | What a server can do that a folder of files can’t. Keep shared data Check and decide one list of tasks or orders, seen by every validate input, apply business rules, and visitor, on every device refuse bad requests Keep secrets Build pages database passwords and private logic stay make HTML for each visitor: their name, on the server, never sent to browsers their tasks, today's menu}}

Why do we need a server at all, when the browser can run JavaScript? Because a server can do four things that a folder of files can’t. It can keep shared data: one list of tasks or orders, seen by every visitor, on every device. Local storage, in Chapter 15, belonged to one browser only. It can check and decide: validate what people send, and apply business rules, in a place that visitors can’t change.

It can keep secrets: database passwords and private logic stay on the server. Everything sent to a browser, including JavaScript, can be read by anyone. And it can build pages for each visitor: with their name, their tasks, or today’s menu. That’s what you’ll do from the next chapter.

### Sunny Café, served by its own C# server

{{picture 16-003-0 | Sunny Café, served by its own C# server. e e localhost:5270/ Real screenshot - Chromium - served by ASP.NET Core Home Menu Sunny Café | | Contact Fresh coffee, homemade cake I// ( Sunny Café has served the town since 2019. Every cake is baked here, every morning. See today's menu Wiha naanlia nama hack}}

Here’s where we’re heading. This is Sunny Café’s website, exactly as you built it in the last chapters. But it isn’t a file opened from a folder any more. It’s being sent by a small ASP.NET Core application, written in C#, running on this computer at localhost. And that server can do things that a folder of files never could. It answers a question from the contact page: is the café open right now? It receives the order form and reads every field. These are small steps, but they’re the start of every real web application.

### What happens when you visit a page

{{picture 16-004-0 | What happens when you visit a page. Browser Request Server (ASP.NET Core) you type an address, or click GET /menu.html finds or builds the answer Browser draws it Response 200 OK + the HTML then asks for CSS, images, scripts}}

Let’s be precise about what happens when you visit a page. You type an address, or click a link. The browser sends a request: a short message saying what it wants. For example: get, `/menu.html`. The server receives it, and decides how to answer. It might send a file from its disk, or build the answer with C# code, perhaps using a database. It sends back a response: a status code, like 200 which means OK, plus the content.

And the browser draws the page. While it reads the HTML, it finds the stylesheet, the images, and the scripts, and sends a separate request for each one. A single page can mean dozens of requests. This conversation follows a set of rules called HTTP: the HyperText Transfer Protocol.

### The parts of an address

{{picture 16-005-0 | The parts of an address. Part In http://localhost:5270/menu.html?size=large#cakes Meaning Scheme http the protocol: http, or https (encrypted) which computer: a name like Host localhost sunnycafe.example, or localhost Port 5270 which program on that computer (80 and 443 are left out) Path /menu.html what you want from that program Query string ?size=large extra name=value pairs, joined with & a place in the page; nev…}}

Before we look at a real request, let’s take an address apart, because every part of it matters to a server. The scheme, HTTP or HTTPS. The host: which computer to contact, like a domain name, or localhost. The port: which program on that computer. For normal web sites, 80 or 443 which browsers hide. The path: what you want from that program. The query string, after a question mark: extra name and value pairs, joined with ampersands, as you saw with GET forms in Chapter 12.

And the fragment, after a hash: a place inside the page, like the skip link’s hash main in Chapter 14. The fragment is never sent to the server: the browser keeps it for itself.

## HTTP {: data-t="364" }

### A real request and response

{{picture 16-006-0 | A real request and response. Real output - .NET SDK 10.0.114 - the app from this chapter, asked with curl $ curl -i http://localhost:5020/ HTTP/1.1 200 OK Content-Type: text/plain; charset=utf-8 Date: (the date and time) Server: Kestrel Transfer-Encoding: chunked Hello World!}}

Here’s a real response, from the first app you’ll create in a moment. Curl is a small command-line program, included with Windows, Mac, and Linux, that sends a request and shows the answer. Dash i asks it to include the response’s headers. Let’s read it line by line. The first line is the status line: the HTTP version, then 200 OK. The request succeeded. Then come the headers: extra information about the response, one per line, as a name and a value. Content type says what kind of content follows: plain text, encoded as UTF-8, which is how the browser knows how to show it. Date is when it was sent: I’ve hidden the exact time.

Server says Kestrel, which is the name of the web server inside ASP.NET Core. And transfer encoding chunked is a technical detail about how the body is sent. Then an empty line, which marks the end of the headers. And finally, the body: hello world. That’s the actual content. When the content is HTML, the body is the whole page. Requests have the same shape: a first line, headers, an empty line, and sometimes a body.

### Requestinfo: what’s inside a request?

{{code 16/RequestInfo/Program.cs 3-18}}

That was a response. What does a request contain? This small app, RequestInfo, answers by sending the request back as text. You’ll write endpoints like these yourself soon, so don’t worry about every detail yet. Line 5: an endpoint whose lambda asks for two things: the `HttpRequest` itself, and a logger, which you’ll see in a moment. ASP.NET Core passes both in automatically. Lines 8 to 12 list the method, the path, and the query string. Then lines 13 to 16 add every header the request carried.

### A request from curl, and one from a browser

{{picture 16-008-0 | A request from curl, and one from a browser. Cx x) Real output - .NET SDK 10.0.114 - answered by Requestinfo $ curl '../info?g=tea' Method: GET Path: /info Query string: ?q=tea Accept: x*/x* Host: Localhost:5273 User-Agent: curl/8.5.0}}

Here’s a real request from curl. Method GET. Path `/info`. Query string: question mark, `q=tea`. And just three headers: accept, star `/*`, meaning any kind of content is fine. Host, the server’s name and port. And user agent: curl, version 8.5.

{{picture 16-009-0 | A request from curl, and one from a browser. Real output - .NET SDK 10.0.114 - answered by Requestinfo $ # the same address, opened in Chromium (first lines) Method: GET Path: /info Query string: ?from=browser Accept: text/html, application/xhtml+xmL, application/xm1l;q=0.9, image/avif ,image/webp, image/apng ,* /*;q=0.8,application/signed- exchange; v=b3;q=0.7 Connection: keep-alive Host: Localhost:5273 User-Agent: …}}

And the same address, opened in Chromium. The browser sent many more headers, and these are just the first few. Its accept header lists the formats it prefers, with HTML first. Its user agent is a long string that identifies the browser. In total, Chromium sent 13 headers, including which compressed formats it understands. Servers use headers like these to decide what to send back.

### Methods and status codes you’ll meet

{{picture 16-010-0 | Methods and status codes you’ll meet. GET please send me this a page, an image, /api/tasks POST here's some data: please create or process it a form, a new task PUT / DELETE replace / remove this used by web APIs (Chapter 26) 200 OK it worked; here's the content most responses 201 Created the new thing was created POST /api/tasks 400 Bad Request your request doesn't make sense a task with no title 404 Not Found nothi…}}

Every request has a method, which says what kind of request it is. You met two in Chapter 12. Get means: please send me this. Post means: here’s some data, please create or process it. Put and delete replace and remove things. You’ll use them when you build web APIs. And every response has a status code, a three-digit number. Codes in the two hundreds mean success: 200 OK, and 201 created, for something new. Codes in the four hundreds mean the request has a problem. 400 bad request. 404 not found, which you’ve certainly seen on websites. 405 method not allowed.

And codes in the five hundreds mean the server itself failed: 500 internal server error, usually an exception in the code. You’ll see every one of these for real in this chapter.

### Every file is its own request

{{picture 16-011-0 | Every file is its own request. Real requests made by Chromium, loading Sunny Café's home page from its server $ # method, path, status, content type GET / 200 text/html GET /css/style.css 200 text/css GET /images/coffee.png 200 image/png}}

Remember that one page means several requests. I recorded every request Chromium made while loading Sunny Café’s home page from its C# server. Here they are, for real. 3 requests. First, slash, which became `index.html`, with content type `text/html`. Then, while reading the HTML, the browser found the image and the stylesheet, and asked for each one: `image/png`, and `text/css`. All 200 OK. You can watch this yourself in any browser: open the developer tools, choose the Network panel, and reload the page. Every request appears as a row, with its method, status, type, size, and how long it took.

When a stylesheet or image doesn’t appear on your page, the Network panel usually shows a red 404, with the exact path the browser asked for.

### HTTP has no memory

{{picture 16-012-0 | HTTP has no memory. each request stands alone: the server doesn't remember the Stateless previous one So how do logins work? the browser sends a small token with every request: a cookie set by the server in a response header; sent back by the Cookies browser automatically ASP.NET Core manages cookies for logins in Chapter Later in the course 25}}

One more property of HTTP that shapes every web application: it has no memory. Each request stands alone. When your browser asks for the menu, the server doesn’t automatically know that the same browser asked for the home page a second ago. This is called being stateless. So how does a site remember that you’re logged in? The browser sends a small piece of identifying information with every request. That’s usually a cookie: a small value that the server sets in a response header, and that the browser then sends back, automatically, with every request to that site.

You won’t need cookies yet. In Chapter 25 ASP.NET Core will create and check them for you, to handle TaskFlow’s logins securely.

## .NET {: data-t="745" }

### .NET, the SDK, the runtime, and ASP.NET Core

{{picture 16-013-0 | .NET, the SDK, the runtime, and ASP.NET Core. -NET Runtime Microsoft's free, open source platform for running C# programs, on Windows, macOS what runs a finished program. A server needs it, and nothing else. and Linux. SDK ASP.NET Core the Software Development Kit: the runtime the part of .NET for web applications: a plus the tools to build programs, like the web server (Kestrel), routing, pages, APIs, dotnet command…}}

You’ve used .NET since Chapter 1, but let’s name its parts properly, now that we need them. `.NET` is Microsoft’s free and open source platform for running C# programs. It runs on Windows, Mac, and Linux. The runtime is the part that runs finished programs. A server that only runs your finished application needs only the runtime. The SDK, the software development kit, contains the runtime, plus the tools for building programs, like the dotnet command, the compiler, and the project templates.

You installed the SDK in Chapter 1. And ASP.NET Core is the part of .NET for web applications. It includes a fast web server called Kestrel, and everything needed to answer requests: routing, pages, APIs, security, and much more. It’s already included in the SDK: there’s nothing extra to install.

### A short history, and which version to use

{{picture 16-014-0 | A short history, and which version to use. 2002 .NET Framework and ASP.NET: Windows only 2016 .NET Core and ASP.NET Core: rebuilt, open source, cross-platform 2020 .NET 5: one name again, 'Core' dropped from .NET (but kept in ASP.NET Core) Every a new version: even numbers are LTS (long-term support), odd numbers STS November Nov 2025 .NET 10, an LTS version: the one this course uses}}

A little history explains the names you’ll see in documentation and job adverts. In 2002 Microsoft released the .NET Framework, and ASP.NET. They only ran on Windows. You’ll still find many older applications built with them. In 2016 came .NET Core and ASP.NET Core: a complete rebuild, open source, and able to run on Windows, Mac, and Linux. In 2020 the word Core was dropped from .NET itself, starting with .NET 5, so there’s just one .NET again.

But the web framework kept its name: ASP.NET Core. Since then, a new version has come out every November. Even-numbered versions are long-term support, LTS, with security updates for three years. Odd-numbered ones are standard-term support, for a shorter time. This course uses .NET 10, released in November 2025 a long-term support version. When you search for help, check that an answer is about ASP.NET Core and a recent .NET, not the old Framework, which works differently.

### What’s installed on this computer

{{picture 16-015-0 | What’s installed on this computer. Real output - .NET SDK 10.0.114 $ dotnet --version 10.0.114 $ dotnet --list-sdks 10.0.114 [/usr/lib/dotnet/sdk] $ dotnet --list-runtimes Microsoft.AspNetCore.App 10.0.14 [/usr/lib/dotnet/shared/Microsoft.AspNetCore.App] Microsoft.NETCore.App 10.0.14 [/usr/lLib/dotnet/shared/Microsoft.NETCore. App]}}

You can check what’s installed with three commands. Here’s their real output on the computer I used. Dotnet `--list-sdks`: one SDK, version 10.0 point 114. The numbers after the first ten change with each monthly update, which includes security fixes. And `--list` dash runtimes shows two runtimes: `Microsoft.NETCore.App`, for every .NET program, and `Microsoft.ASP`.`NETCore` dot App, for web applications. Both version ten. Your exact numbers may be a little different, and that’s fine, as long as they start with ten.

### The dotnet commands you’ll use

{{picture 16-016-0 | The dotnet commands you’ll use. dotnet new <template> -n Name create a project from a template dotnet build compile the project, and show any errors dotnet run build, then start the app dotnet watch run, and restart or reload when files change dotnet add package <Name> add a NuGet package (a library) to the project dotnet test run the tests (Chapter 28) dotnet publish -c Release prepare the finished app for a server …}}

Here are the dotnet commands you’ll use in the rest of the course. You already know three of them from the first chapters. Dotnet new, with a template, creates a project. Dotnet build compiles it and shows any errors. Dotnet run builds and starts it. Dotnet watch runs the app, and watches your files, restarting or updating the app when you save a change. Dotnet add package adds a library, which you’ll see in a moment. Dotnet test runs automated tests, in Chapter 28 and dotnet publish prepares the finished app for a real server, in Chapter 29.
