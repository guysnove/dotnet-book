---
chapter: 18
lesson: 5
---

# Friendly error pages

### The journey of a 404 in TaskFlow

{{picture 18-070-0 | The journey of a 404 in TaskFlow. GET /tasks/99 Logging middleware Status code pages; arrives starts its stopwatch waits to see the response; Logged: 404 Re-execute /status/404 Details(99) GET /tasks/99 > 404 in 2 ms the friendly page becomes the body return NotFound(): 404, empty}}

Before we build the friendly error page, let’s follow the journey it will make. GET `/tasks/99` arrives. The logging middleware starts its stopwatch, and passes the request on. The status code pages middleware passes it on too, but it will look at the response on the way back. Routing chooses Details, which finds no task 99 and returns `NotFound`: 404, with an empty body. On the way back, status code pages sees a 404 with no body, and runs the pipeline again, internally, for `/status/4` oh four.

The friendly page becomes the body. And finally, the logging middleware writes its line: GET `/tasks/99`, 404. It logs the original path, because the re-execution happened inside. Let’s build it.

### A page for 404 and other errors

{{picture 18-071-0 | A page for 404 and other errors. // Error status codes without a body (like NotFound()) get a friendly page. app.UseStatusCodePagesWithReExecute("/status/{0}")}}

Next, the blank 404 pages from Chapter 17. One line in `Program.cs` fixes them: use status code pages with re execute, with the address `/status` slash, and curly bracket zero. Here’s what it does. When a response is finishing with an error status, from 400 to 599, and has no body, this middleware runs the pipeline a second time, internally, for the address `/status` slash, followed by the status code, like `/status/4` oh four. Whatever that page produces becomes the body.

The browser’s address bar doesn’t change, and the status code stays 404 which is honest: the page really wasn’t found. That’s what re execute means, compared with a redirect.

### The Status action, and its view

{{code 18/TaskFlow/Controllers/HomeController.cs 25-32}}

The page itself is an ordinary action, in the home controller, with an attribute route: status, /a code, constrained to int. It puts the code in `ViewData`, and shows a view. The view, `Status.cshtml`, says page not found for a 404, and something went wrong, with the code, for anything else. And it offers two links: my tasks, and the home page. A good error page always gives the visitor a way forward. The view is in this chapter’s code folder.

### Views/Home/Status.cshtml

{{code 18/TaskFlow/Views/Home/Status.cshtml 1-15}}

Here’s the view. Lines 1 to 4: read the code from `ViewData`. The exclamation mark tells the compiler: I know this isn’t null. Then choose a title: page not found for 404 something went wrong otherwise. Lines 6 to 15: the message, with an if and an else. Write messages like these for visitors, not developers: say what happened, in plain words, without blaming them.

{{code 18/TaskFlow/Views/Home/Status.cshtml 5-20}}

And lines 17 to 20: a way forward, with two tag helper links. A dead end with no links is the most frustrating kind of error page.

### /tasks/99, now

{{picture 18-075-0 | /tasks/99, now. Screenshot. localhost:5135/tasks/99 Chromium status 404; TaskFlow Home My tasks About; Page not found; Sorry, there's nothing at this address. It may have moved, or there may be a typo. Go to my tasks or the home page. 2026 - TaskFlow - Privacy - Chapter 18}}

And here’s `/tasks/99` in Chromium. Page not found, an explanation, and two links. The tab says Page not found, dash, TaskFlow. Curl confirmed that the status is still 404, and the content type is now HTML. `/tasks/abc`, which the route constraint rejected, showed exactly the same page. So did `/nothing/here`, which matches no route at all. And the POST without a token, from earlier, now shows: something went wrong, the server answered with status code 400. Every error with an empty body gets a page, whichever part of the app produced it.

## Guided exercise 2 {: data-t="3741" }

### Guided exercise 2: filters, logging and a friendly 404

{{picture 18-076-0 | Guided exercise 2: filters, logging and a friendly 404. Add show and sort to the list, the request log, and the status page; Test: the five filter links, a bookmarked filtered list, the console log, /tasks/99, /tasks/abc and /nothing/here.}}

Guided exercise two brings together the last three sections. Add the show and sort parameters to Index, and the five links to the view. Add the logging middleware, and the status code pages line, the Status action, and its view. Then test: click every filter link, and check the address bar each time. Copy a filtered address into a new tab, and check it opens the same view. Watch the console while you click. And try three bad addresses, which should all show your friendly page with status 404.

One thing I expected to be a problem, and tested: what if the status code pages line is written after map controller route, at the bottom of `Program.cs`? I made a copy of TaskFlow called Order Bug, with the line moved there. It still worked: `/tasks/99` showed the friendly page. That’s because map calls don’t put the endpoints at that position. In this style of `Program.cs`, endpoints always run at the very end of the pipeline, after every use line.

The order that matters is between the use lines themselves. Even so, keep middleware above the map calls: it’s how readers expect `Program.cs` to look.

### The experiment: status code pages after the endpoints

{{picture 18-077-0 | The experiment: status code pages after the endpoints. Real output - .NET SDK 10.0.114 - answered by OrderBug; $ curl -i; HTTP/1.1 404 Not Found; Content-Type: text/html; charset=utf-8; $ curl -i http://Localhost :5135/nothing/here; HTTP/1.1 404 Not Found; Content-Type: text/html; charset=utf-8}}

Here’s the evidence from that experiment. `OrderBug` has the status code pages line at the bottom of `Program.cs`, below map controller route. Both requests still got 404 with content type `text/html`: the friendly page. I’m showing you this because I expected the opposite, and many tutorials suggest it matters. Testing beat guessing. What does matter is the order of the use lines among themselves. For example, if the logging middleware came after use routing, it would still log, but it would miss the time spent in the middleware before it.

## Errors in Production {: data-t="3874" }

### An exception: Development and Production

{{picture 18-078-0 | An exception: Development and Production. Screenshot. Real screenshots Chromium ab /lab/crash; RoutingLab — An unhandled exception occurred while processing the request. went wrong, on Error; RoutingLab.Controllers.LabController.Crash() in .cs, line 61; An error occurred while processing your request. Query Cookies Headers Routing; Request ID: 00-cc622fde58987905 fd325ab16cd4 InvalidOperationException: Something went wrong, on purpose. RoutingLab.Controllers.LabController.Crash() in LabController.cs; + 61. … The picture shows more.}}

Finally, real errors: exceptions. RoutingLab’s crash action throws an exception on purpose. On the left, in Development: the developer exception page, with the message, something went wrong, on purpose, and even the line of code, line 61 highlighted in red. On the right, the same app, run in Production. As you learned in Chapter 16 I used dotnet run with no launch profile, and the environment set to Production. Visitors now see the template’s error page instead: Error, an error occurred while processing your request, and a request ID. No code, no file paths. That’s the use exception handler line in `Program.cs`, at work.

But look closely at the right-hand page. Something is wrong with it. The menu is a plain list, the text is in a different font, and there’s no styling at all. The Bootstrap CSS didn’t apply. That’s not what a Production site should look like. Let’s investigate.

### Investigating the missing styles

{{picture 18-079-0 | Investigating the missing styles. How the app ran; Development, dotnet run; Production, dotnet run; Production, published (dotnet publish); bootstrap.min.css, plain; 200, 232,803 bytes; 200, 232,803 bytes; 200, 232,803 bytes; Accept-Encoding: gzip; 200, 232,871 bytes; 200, bytes; 200, 22,709 bytes}}

First theory: the CSS file can’t be found. I asked for it with curl, in Production: status 200, and over 200,000 bytes. So the file is there. Theory rejected. Second theory: the browser asks differently from curl. Browsers send a header called accept encoding, saying they understand compressed files, like gzip. So I sent the same request with that header. Here are the real results, for three ways of running the app. In Development, both requests worked.

In Production, run with dotnet run from the project folder, the plain request worked. But with accept encoding gzip: status 200, and zero bytes. An empty stylesheet. That’s exactly what the browser received, so the page had no styles. The static assets feature prepares compressed copies of your files when you build. In Development, dotnet run serves them from the project’s build folders. In Production, it expects the files laid out the way dotnet publish produces them.

So I published the app, with dotnet publish, and ran the published copy in Production. Both requests worked, and the compressed one was about 22,000 bytes, ten times smaller. The lesson: running the project folder in Production with dotnet run is a shortcut for quick tests, not how real apps are run. Real servers run the published app, which you’ll do properly in Chapter 29. And the method, again: two theories, each tested with real evidence, until the cause was found.

### The published app, in Production

{{picture 18-080-0 | The published app, in Production. Screenshot. Chromium - published RoutingLab, Production; RoutingLab Home Privacy; Error. An error occurred while processing your request. Request ID: 00-3bdd470a9888a62bafe273ce6b6f2d41; Development Mode; Swapping to Development environment will display more detailed information about the error that occurred. The Development environment shouldn't be enabled for deployed applications. It can result in displaying sensitive information from exceptions to end users. … The picture shows more.}}

And here’s the error page from the published app, in Production. Fully styled, with the menu bar, Bootstrap’s fonts, and the red heading. This is what a visitor would see. The page also says: swapping to Development environment will display more detailed information. That text is in the template’s error view, aimed at developers. On a real site, you’d replace it with something friendlier for visitors, as you did with TaskFlow’s status page. And the request ID is useful: a visitor can quote it, and you can find the same ID in your logs.

### Meanwhile, in the Production console

{{picture 18-081-0 | Meanwhile, in the Production console. Real output - .NET SDK 10.0.114 - RoutingLab's console, Production; # GET in Production; fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]; An unhandled exception has occurred while executing the request. throw new InvalidOperationException("Something went wrong, on purpose."); at RoutingLab.Controllers.LabController.Crash() in; 61}}

The visitor sees no details, but you still need them. They’re in the console, or wherever your logs go. Here’s the real log from Production: fail, from the `ExceptionHandlerMiddleware`. An unhandled exception has occurred. The exception’s type and message. And the first line of the stack trace, with the file and line number: `LabController.cs`, line 61. So in Production, visitors get a safe page, and developers get the details in the logs. That’s the right split. Never show exception details to visitors: they can reveal file paths, code, and sometimes even passwords from connection strings.

### An error-handling checklist for every app

{{picture 18-082-0 | An error-handling checklist for every app. Development: the developer exception page (automatic); Production: UseExceptionHandler("/Home/Error") — a safe, friendly page; Error status codes without a body: UseStatusCodePagesWithReExecute; Log every error with its details; show visitors only a request ID; Test Production behaviour with the published app, not dotnet run; Never show exception details or stack traces to visitors}}

Let’s turn this section into a checklist you can use for every app you build. In Development, the developer exception page shows you everything. The template sets that up for you. In Production, use exception handler sends visitors to a safe, friendly page. Status codes like 404, with no body, get a page from use status code pages with re execute. Every error is logged with its details, and visitors see only a request ID, which connects their report to your log.

When you check how your app behaves in Production, use the published app. You saw what can go wrong otherwise. And never, ever, show exception details to visitors. Chapter 27, on security, explains the risks in detail.

### TaskFlow’s Program.cs, complete

{{code 18/TaskFlow/Program.cs 1-16}}

Let’s finish this part by reading TaskFlow’s complete `Program.cs`, top to bottom, because now you understand every line of it. Lines 1 to 3: using lines. Lines 5 to 12: the builder, MVC, the singleton repository, and building the app.

{{code 18/TaskFlow/Program.cs 14-28}}

Lines 14 to 18: in Production only, the exception handler and HSTS. Lines 20 to 29: our request logging middleware.

{{code 18/TaskFlow/Program.cs 29-44}}

Line 31: friendly pages for error status codes. Then HTTPS redirection, routing, and authorization. Then the endpoints: static assets, and the default conventional route. The attribute routes need no line here: `MapControllerRoute` finds them on the controllers.

{{code 18/TaskFlow/Program.cs 41-53}}

And finally the debug routes endpoint, in Development only, and `app.Run`. Every request TaskFlow receives passes through this file, in this order.
