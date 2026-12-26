---
chapter: 21
lesson: 2
---

# The pipeline in depth

{{picture 21-021-0 | The pipeline in depth. Each middleware gets the request, can do something, call the next one, then do something after; Like a set of nested boxes: the first in is the last out.}}

Now the second big idea: the pipeline. You met it in Chapter 18. A request passes through a chain of middleware, one after another, until something answers it. Now let’s look much more closely. Each middleware is a small piece of code that receives the request. It can do something, then call the next middleware, and wait. When everything after it has finished, it gets control back, and can do something more, with the response. So the first middleware to see a request is the last one to touch the response. Let’s prove it.

### ArchLab: two middleware that report what they do

{{code 21/ArchLab/Program.cs 31-46}}

`ArchLab` has three middleware. Look at the first, lines 32 to 37. `app.Use`, with a function that receives the context, the whole request and response, and next: the rest of the pipeline. Line 34: log A, before. Line 35: await next, context. That’s where it hands the request to the next middleware, and waits. Line 36: log A, after.

{{code 21/ArchLab/Program.cs 42-57}}

Lines 52 to 57: the same thing, called B. The middle one, lines 40 to 50, we’ll come back to. Then the request reaches an endpoint, which writes the response.

### The order, as it really happened

{{picture 21-024-0 | The order, as it really happened. Real output - .NET SDK 10.0.114 - ArchLab's console during GET /; $ # one request; info: ArchLab[0]; A: before; info: ArchLab[0]; B: before; info: ArchLab[0]; B: after; info: ArchLab[0]; A: after}}

And here’s the console, for one request. A before. B before. Then the endpoint ran. Then B after. Then A after. Exactly like nested boxes: A wraps B, and B wraps the endpoint. This is why the timing middleware in TaskFlow can measure how long a request took: it starts a stopwatch before calling next, and reads it after next returns, when everything inside has finished.

### Predict: what if B came before A?

{{picture 21-025-0 | Predict: what if B came before A? Swap the two blocks in Program.cs. What does the console show for one request?}}

A quick prediction, to check you’ve got it. Suppose you swap the two blocks in `Program.cs`, so B is added first, then A. What will the console show for one request?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 21-025-2 | Predict: what if B came before A? Swap the two blocks in Program.cs. What does the console show for one request? Answer: B: before A: before: A: after - B: after. The first one added is always the outermost box.}}

B before, A before, A after, B after. The middleware added first is always the outermost box, whatever its name. This is the reasoning; in guided exercise one, you’ll run it and check it for real.

</details>

### In, through, and back out

{{picture 21-026-0 | In, through, and back out. A: before next B: before next endpoint then await next(context) then await next(context) writes the response; retur; A: after B: after last to see it the response is known}}

Here it is as a picture. The request goes in, through A, then B, to the endpoint. Then it comes back out, through B, then A. Each middleware’s code after await next runs on the way back. That’s where you can read the status code, or the time taken, because by then they’re known.

### MoreLab: a middleware that reports before and after

{{code 21/MoreLab/Program.cs 22-29}}

One question about the way back out: what if something throws an exception? `MoreLab`’s middleware logs which endpoint was chosen before calling next, on line 26, and the status code after, on line 28.

### When an exception passes through

{{picture 21-028-0 | When an exception passes through. Real output - .NET SDK 10.0.114 - MoreLab's console: GET /fail (handled), then GET /boom (thrown); $ # GET /boom; info: MoreLab[0]; Chosen endpoint: HTTP: GET /boom; fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]; An unhandled exception has occurred while executing the request.}}

For `/boom`, the console shows: chosen endpoint, GET `/boom`. Then the `DeveloperExceptionPageMiddleware` reports an unhandled exception. And the line response sent, from our middleware’s after part, never appeared. The exception travelled back out through our middleware, and skipped the rest of its code, the same way an exception skips the rest of any C# method. That’s why an exception handler must be the outermost box: it’s the one that catches the exception and turns it into a response.

If your own middleware must always do something afterwards, even after an error, put that code in a finally block, which you met in Chapter 10.

## Short-circuits and branches {: data-t="1263" }

### A middleware that stops the request

{{code 21/ArchLab/Program.cs 32-50}}

Now the middle one. A middleware doesn’t have to call next. If it doesn’t, the request stops there, and the rest of the pipeline never sees it. That’s called short-circuiting. Line 42: if a setting called `Maintenance:Enabled` is true, then line 45: status 503 Service Unavailable. Line 46: write a friendly message. Line 47: return, without calling next. Otherwise, line 49: call next, as normal. Static files are similar, by the way: when the file you asked for exists, it’s sent straight back, and the request never reaches your controllers.

### Maintenance mode, switched on with one setting

{{picture 21-030-0 | Maintenance mode, switched on with one setting. Real output - .NET SDK 10.0.114 - ArchLab with Maintenance__Enabled=true; $ curl -i Localhost:5301/; HTTP/1.1 503 Service Unavailable; Back soon: we're updating the café's system. # the console; info: ArchLab[0]; A: before; info: Maintenance: stop here; info: ArchLab[0]; A: after}}

I started `ArchLab` with an environment variable, `Maintenance__Enabled=true`. You’ll learn that naming later in the chapter. Every address now returns 503 with the message. And the console proves where it stopped: A before, then maintenance, stop here, then A after. B never ran, and neither did any endpoint. And A after still ran, because A had called next, and next returned. That’s why middleware that must see every request, like logging, goes first.

### A branch: app.Map

{{code 21/ArchLab/Program.cs 59-64}}

One more shape. Line 60: `app.Map`, `/branch`. This splits the pipeline. Requests whose path starts with `/branch` go down a separate, small pipeline, here just one Run, which always answers. Run is a middleware with no next: it always ends the request. The real response to `/branch/x` was: Answered by the branch.. You won’t use Map often, because endpoint routing does this job better, but it’s good to recognise it. Line 64 is a normal endpoint, which you’ve used since Chapter 16.

### Three ways to add middleware

{{picture 21-032-0 | Three ways to add middleware. Method What it does Calls next? app.Use(...) does something, then usually calls next usually app.Run(...) always ends the request: the end of a pipeline never app.Map("/path", a separate pipeline for paths starting with /path; app.UseMiddleware<T>() like Use, with the code in a class (next) usually}}

So there are three basic ways to add middleware, plus one you’ll use in TaskFlow. Use: does something, and usually calls next. Run: never calls next. It’s the end of a pipeline. Map: a separate pipeline for one group of paths. And `UseMiddleware`, with a type: the same as Use, but with the code in its own class, which is cleaner, and easier to test. All the built-in Use something methods, like use routing, are short ways of writing exactly this.

### Built-in middleware you’ve already used

{{picture 21-033-0 | Built-in middleware you’ve already used. Line in Program.cs What it does Since; app.UseExceptionHandler("/Home/Error") catches exceptions; shows a friendly page Ch. 17 app.UseHsts() tells browsers: only use HTTPS here Ch. 17 app.UseHttpsRedirection() sends http:// visitors to https:// Ch. 17 app.UseStatusCodePagesWithReExecute(...) friendly pages for empty 404s Ch. 18 app.UseRouting() chooses the endpoint Ch. 17 app.UseAuthorization() checks who may use it Ch. 25; app.MapStaticAssets() serves CSS, JavaScript, images Ch. 17}}

With this picture in mind, here’s every built-in piece of TaskFlow’s pipeline, and the chapter where you met it. Each one is middleware, or in the last case an endpoint, added by one line. The exception handler, HSTS, and HTTPS redirection, from the template in Chapter 17. HSTS tells browsers to use only HTTPS for this site in future, which is why it’s only switched on outside Development. Status code pages, from Chapter 18. Routing, and authorization, which will finally do real work in Chapter 25.

And `MapStaticAssets`, which serves the CSS, JavaScript and images from the wwwroot folder. Seven lines, seven nested boxes, each with one job. When you read `Program.cs` now, you can picture the request passing through each of them.

### Routing chooses the endpoint before it runs

{{picture 21-034-0 | Routing chooses the endpoint before it runs. Real output - .NET SDK 10.0.114 - MoreLab's console, one request; $ # GET /greet; info: MoreLab[0]; Chosen endpoint: HTTP: GET /greet; info: MoreLab[0]; Response sent: 200}}

`MoreLab`’s middleware also shows something about routing. Before calling next, it asked the context for the endpoint, and the answer was already known: HTTP, GET, `/greet`. So routing had already looked at the address and chosen the endpoint, before our middleware ran, even though the endpoint itself runs later, at the end of the pipeline. `MoreLab` never calls use routing. When you don’t call it yourself, `WebApplication` adds it for you at the start of the pipeline, and adds the endpoints at the end. TaskFlow calls use routing explicitly, so that it can control what comes before routing, and put authorization after it. Both are fine. What matters is the idea: routing decides, and the endpoint runs later, so middleware in between can see the decision.

### HttpContext: everything about one request

{{picture 21-035-0 | HttpContext: everything about one request. context.Request method, path, query, headers, cookies, body context.Response status code, headers, body (what you write) context.RequestServices the services for this request (scoped ones included) a small dictionary for passing data along this request context.User who is signed in (Chapter 25); context.GetEndpoint() the endpoint routing chose}}

Every middleware received a context. It’s an `HttpContext` object, and it holds everything about one request. Here are its most useful parts. Request: what the browser sent. The method, the path, the query string, headers, cookies, and the body. Response: what you send back. The status code, the headers, and the body. `RequestServices`: the dependency injection container for this request, including this request’s scoped services. You’ll see it in the case study. Items: a small dictionary where middleware can leave a note for code later in the same request. User: who is signed in, which arrives in Chapter 25.

And `GetEndpoint`, the endpoint routing chose. A new context is created for every request, and thrown away afterwards. Nothing in it is shared between visitors.

## TaskFlow’s pipeline {: data-t="1630" }

### TaskFlow’s Program.cs, reorganised

{{code 21/TaskFlow/Program.cs 6-31}}

Now let’s apply this to TaskFlow. I reorganised its `Program.cs` into numbered parts, matching the picture: one, the builder and its services; two, build; three, the pipeline; four, the endpoints; and five, run. The comments make the structure visible to the next person who opens the file.

{{code 21/TaskFlow/Program.cs 29-43}}

The services part has new lines, which we’ll go through one at a time in this chapter: an interface for the repository on line 12, a clock on line 15, settings on lines 18 to 21, and health checks on line 24.

### Why TaskFlow’s middleware is in this order

{{picture 21-038-0 | Why TaskFlow’s middleware is in this order. Line Middleware Why here}}

And in the pipeline, line 36: use middleware, `RequestTimingMiddleware`. Chapter 18’s logging middleware, which was written inline, is now a class of its own.

{{picture 21-039-0 | Why TaskFlow’s middleware is in this order. Line Middleware Why here; 32 first: it must wrap everything, to catch any exception 36 RequestTimingMiddleware early: so it times, and logs, every request; 39 UseStatusCodePagesWithReExecute the endpoints whose empty 404s it replaces 41 UseHttpsRedirection before anything sends a page over plain HTTP 42 UseRouting chooses the endpoint... 43 UseAuthorization this can check who may use it (Chapter 25)}}

Let’s check TaskFlow’s order, line by line, using what you now know about nested boxes. The exception handler, outside Development, comes first. To catch an exception from anything, it must wrap everything. The timing middleware next, so it sees every request, including ones that end in errors. Status code pages: on the way back out, it sees an empty 404 from the endpoints, and replaces it with the friendly page. It must be outside the endpoints to do that. HTTPS redirection: in the first box, before anything sends a page. Use routing looks at the address, and chooses which endpoint will answer.

It doesn’t run the endpoint yet. So that use authorization, after it, can look at the chosen endpoint, and decide whether this visitor may use it. If these two were swapped, authorization wouldn’t know which endpoint it was protecting. That will matter a lot in Chapter 25 when TaskFlow gets sign-in.

### Middleware/RequestTimingMiddleware.cs

{{code 21/TaskFlow/Middleware/RequestTimingMiddleware.cs 9-24}}

Here’s the middleware class. A middleware class has two parts. A constructor, on line 12, which receives next, a request delegate, meaning the rest of the pipeline, and any services it needs, here a logger. And a method called `InvokeAsync`, on line 18, which receives the context, once per request. The name matters: ASP.NET Core looks for a method called exactly `InvokeAsync`, or Invoke. Inside: start a stopwatch, await next, everything after this middleware, and then log the method, path, query, `StatusCode`, and milliseconds.

The same work as before, but now it has a name, its own file, and it can be reused or tested. One important detail: a middleware class is created once, when the app starts, not once per request. So never keep data about a request in its fields. You’ll see why that matters in this chapter’s case study.

### TaskFlow’s console, while I used it

{{picture 21-041-0 | TaskFlow’s console, while I used it. Real output - .NET SDK 10.0.114 - TaskFlow (CSS and script requests left out); curl: /tasks, /health, /tasks/99, /debug/routes; TaskFlow/Middleware/RequestTimingMiddleware.cs; GET /tasks -> 200 in 557 ms; TaskFlow/Middleware/RequestTimingMiddleware.cs; GET /health -> 200 in 18 ms; warn: TaskFlow.Controllers.TasksController[0]; Task 99 was requested but doesn't exist; TaskFlow/Middleware/RequestTimingMiddleware.cs; GET /tasks/99 -> 404 in 121 ms; TaskFlow/Middleware/RequestTimingMiddleware.cs … The picture shows more.}}

And here’s TaskFlow’s real console, while curl and Chromium used it. I’ve left out the lines for CSS and script files, to keep it short. Each request gets one line from the timing middleware: GET `/tasks`, 200 in 557 milliseconds. The first request is always slower, because the app is still warming up. Later requests to the same page took under ten. And there’s a new kind of line, from the tasks controller itself: a warning, task 99 was requested but doesn’t exist, just before the 404.

Then Chromium’s visit: the list, the add form, task five created, Book dentist, a redirect, and task one marked done. Those messages come from logging, later in this chapter. Together, they tell the story of what happened in the app, which is exactly what logs are for.

### A warning you’ve been seeing since Chapter 17

{{picture 21-042-0 | A warning you’ve been seeing since Chapter 17. Real output - .NET SDK 10.0.114 - TaskFlow's console, at the first request; $ # just after startup; warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]; Failed to determine the https port for redirect.}}

While we’re reading the console: this warning appears in every TaskFlow run. Failed to determine the https port for redirect. Now you can understand it. Use HTTPS redirection wants to send visitors to the HTTPS address. But we’re running the http launch profile, which only has an http address, so the middleware doesn’t know where to send them, says so once, and lets requests through. It’s harmless while developing. Starting the app with the https launch profile makes it go away. Real hosting, and HTTPS, are in Chapters 27 and 29. Reading warnings instead of ignoring them is a good habit: most are telling you something useful.

## Guided exercise 1 {: data-t="1961" }

### Guided exercise 1: the pipeline, by experiment

{{picture 21-043-0 | Guided exercise 1: the pipeline, by experiment. Add A and B middleware, a maintenance switch, and TaskFlow's timing class; Then swap the A and B blocks, and predict the console before you run it.}}

Guided exercise one. In a new empty project, made with dotnet new web, or in Arch Lab, add the A and B middleware, and the maintenance one between them. Request the home page, and read the console. Then start the app with the setting `Maintenance:Enabled` set to true, and check that B never runs. Then swap the A and B blocks in `Program.cs`, and before you run it, write down what you expect the console to show. Prediction first, then the experiment: that’s how you really learn how a pipeline behaves. Finally, in TaskFlow, move the inline logging middleware into a `RequestTimingMiddleware` class, and add it with use middleware.

### Recap: the host and the pipeline

{{picture 21-044-0 | Recap: the host and the pipeline. CreateBuilder: environment, configuration, logging, services, Kestrel; Build(): services fixed; then middleware and endpoints; Run(): listen; Middleware are nested boxes: before next on the way in, after next on the way out; Not calling next short-circuits; exceptions skip the code; Routing chooses the endpoint early; the endpoint runs at the end; Order: exception handler first; routing before authorization}}

Let’s recap the first half of the chapter, before dependency injection. Create builder sets up the environment, configuration, logging, services, and Kestrel. Build fixes the services. Then come the middleware and endpoints, and run starts listening. Middleware are nested boxes: code before next runs on the way in, code after next on the way out. Not calling next stops the request. An exception skips the code after next, unless you use finally. Routing chooses the endpoint early, and the endpoint runs at the end. And so the order matters: the exception handler first, routing before authorization.
