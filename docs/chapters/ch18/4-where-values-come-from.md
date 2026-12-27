---
chapter: 18
lesson: 4
---

# Where values come from

### Binding sources: where a parameter’s value comes from

| Attribute | Reads from | Example |
| --- | --- | --- |
| `[FromRoute]` | the route values | `{id}` in `/tasks/3` |
| `[FromQuery]` | the query string | `?sort=due` |
| `[FromForm]` | a posted form’s fields | `title=…` |
| `[FromHeader]` | a request header | `User-Agent` |
| `[FromBody]` | the body, usually JSON | web APIs, Chapter 26 |
| (none) | ASP.NET Core searches: form, route, query | most parameters |

So far, model binding has found parameter values for us automatically. You can also say exactly where a value must come from, with these attributes. `[FromRoute]`, `[FromQuery]`, and `[FromForm]`: the route values, the query string, and a posted form. `[FromHeader]`: one of the request’s headers, like the user agent, which identifies the browser. `[FromBody]`: the body of the request, usually JSON. You’ll use it for Web APIs in Chapter 26. And without any attribute, for simple values like these, ASP.NET Core searches the posted form, the route values, and the query string, in that order. That’s why TaskFlow’s actions have worked without attributes. Adding them makes your intentions clear, and prevents surprises when two places contain a value with the same name.

### Route or query string?

| Put it in the route when… | Put it in the query string when… |
| --- | --- |
| it identifies the thing: `/tasks/3` | it changes how a list is shown: `?sort=priority` |
| it’s required: no id, no task | it’s optional, with a sensible default |
| it’s part of the page’s identity | several can be combined: `?show=open&sort=title` |
| example: `/blog/2026/11/opening-day` | example: `/tasks/search?q=report` |

When should a value go in the route, and when in the query string? A simple rule of thumb. If the value identifies the thing, like which task, put it in the route. If it changes how something is shown, like the sort order, put it in the query string. Required values belong in the route: without an id, there’s no task page. Optional values, with sensible defaults, belong in the query string. And options that combine freely, like filter and sort together, fit naturally in a query string, in any order.

{{ask ch18-where}}

### LabController: Bind and Context

{{code 18/RoutingLab/Controllers/LabController.cs 7-22}}

RoutingLab’s Lab controller has two actions that show what’s in a request. Lines 10 to 18: Bind. Its `id` is from the route, its `sort` is from the query string, and its `agent` is from the header called `User-Agent`. It writes all three back as text.

{{code 18/RoutingLab/Controllers/LabController.cs 22-38}}

Lines 22 to 38: Context. Every controller has a property called `HttpContext`, which holds everything about the current request and its response. This action reads the request’s method, scheme, host, path, query string, and how many headers it has. `RouteData.Values` holds the route values that routing found. And line 36 adds a header to the response, called `X-Lab`.

### Inside a request

```text
$ curl http://localhost:5256/lab/bind/7?sort=due
id (from the route): 7
sort (from the query string): due
User-Agent (from a header): curl/8.5.0
```

The address is `/lab/bind/7?sort=due`. The id, 7, came from the route. The sort, due, came from the query string. And the user agent came from a header: curl, version 8.5. When I opened the same address in Chromium, its user agent was much longer, and even included the word HeadlessChrome, because Chromium was being driven by a test program.

```text
$ curl -i http://localhost:5256/lab/context?x=1
HTTP/1.1 200 OK
Content-Length: 172
Content-Type: text/plain; charset=utf-8
Server: Kestrel
X-Lab: set by LabController

Method:       GET
Scheme:       http
Host:         localhost:5256
Path:         /lab/context
QueryString:  ?x=1
Headers:      3
Route values: action=Context, controller=Lab
```

And `/lab/context`. The response has our extra header: `X-Lab`, set by the Lab controller. Then the body: method GET, scheme http, host localhost with the port, path `/lab/context`, query string `?x=1`, three headers, which is all curl sends, and the route values that routing found: `action=Context`, `controller=Lab`. Even attribute routes record which controller and action were chosen. You’ll use `HttpContext` more and more: it’s where ASP.NET Core keeps everything about the current request.

### A closer look at query strings

```text
$ curl "http://localhost:5256/lab/query?tag=tea&tag=cake&name=Ana%20Lee&empty="
tag = [tea, cake]
name = [Ana Lee]
empty = []
tag, bound to string[]: 2 values
```

Query strings have a few details worth knowing. RoutingLab has an action that lists every value in the query string. I sent it four interesting things. Here’s the real answer. `tag` appears twice, with tea and cake. A key can repeat, and both values are kept. A parameter of type string array, with `[FromQuery]`, received both: two values. That’s how checkboxes with the same name arrive, as you saw in Chapter 12. `name` was sent as `Ana%20Lee`. Spaces aren’t allowed in addresses, so they’re encoded as `%20`. ASP.NET Core decoded it for us: Ana Lee, with a real space. Tag helpers do the encoding for you when they build addresses.

And `empty`, with nothing after the equals sign: the key is there, with no value. Your code should cope with that, just as it copes with a missing key. One more observation. Curl sent just three headers. When I opened `/lab/context` in Chromium, the same action counted 13 headers. Browsers send much more information than you might think: languages, accepted formats, compression, and more.

### What HttpContext holds

| Property | What it gives you |
| --- | --- |
| `Request` | method, path, query, headers, cookies, body, form |
| `Response` | status code, headers, cookies, body |
| `User` | who is signed in (Chapter 25) |
| `RequestServices` | the services registered in Program.cs |
| `TraceIdentifier` | an ID for this request, useful in logs |
| `Items` | a place to share values during one request |

`HttpContext` is the object that represents one request, and its response, from start to finish. Here’s what it holds. `Request`: everything the browser sent. `Response`: everything you’ll send back. You used both in the Lab controller. `User`: who is signed in. That’s for Chapter 25. `RequestServices`: the services from `Program.cs`. Dependency injection uses it behind the scenes. `TraceIdentifier`: an ID for this request, like the request ID on the Production error page. And `Items`: a small dictionary, for passing values between middleware and your code during one request. Every middleware, and every controller, receives the same `HttpContext` for a request. That’s how they cooperate.

## Logging every request {: data-t="3119" }

### Middleware that logs every request

{{code 18/TaskFlow/Program.cs 21-28}}

Now let’s look at requests from the server’s side. While building and debugging, it’s very useful to see every request in the console: what was asked for, what the answer was, and how long it took. So TaskFlow gets a small piece of middleware of its own, near the top of `Program.cs`. Line 21: `app.Use`, with a lambda that receives `context`, and `next`, the rest of the pipeline, exactly as in Chapter 16. Line 23 starts a stopwatch.

Line 24 lets the rest of the pipeline run: routing, the controller, the view, everything. And when it’s finished, lines 25 to 27 write one log line: the method, the path, the query string, the status code, and the milliseconds it took. The names in curly brackets are placeholders, filled in from the values that follow, in order. This is structured logging, from Chapter 16: the values are kept separately, so logging tools can search and count them later. Where it goes matters. It’s the first middleware in the pipeline, apart from the Production error handler, so it sees every request, and it measures the time of everything that runs after it.

### The log, while I tested with curl

```text
# 14 requests sent with curl
GET /tasks -> 200 in 292 ms
GET /Tasks -> 200 in 7 ms
GET /tasks/1 -> 200 in 21 ms
GET /tasks/0 -> 404 in 191 ms
GET /tasks/abc -> 404 in 21 ms
GET /tasks/99 -> 404 in 2 ms
GET /tasks/new -> 200 in 46 ms
GET /Tasks/Details/1 -> 301 in 12 ms
GET /Tasks/Create -> 301 in 1 ms
GET /Tasks/Index -> 404 in 2 ms
GET /tasks?show=open&sort=priority -> 200 in 6 ms
GET /nothing/here -> 404 in 1 ms
GET /tasks/1/done -> 404 in 1 ms
POST /tasks/1/done -> 400 in 7 ms
```

Here’s the real log, while I sent 14 requests with curl. I’ve left out the line above each message, which just says `info` and TaskFlow. Every request is there, with its status code. Look at the very first line: GET `/tasks`, 200 in 292 ms. The next request took a few milliseconds. The first request after starting is always slow, because .NET is compiling code, and preparing routes and views, for the first time. That’s normal. Never judge an app’s speed by its first request.

You can see the 404s for `/tasks/0` and abc, the 301s for the old addresses, and the 400 for the POST without a token. When a visitor reports a problem, a log like this tells you what really happened, instead of what they remember.

### The log, when Chromium opened one page

```text
# Chromium opens /, then clicks 'See my tasks'
GET / -> 200 in 8 ms
GET /css/site.css?v=… -> 200 in 14 ms
GET /TaskFlow.styles.css?v=… -> 200 in 0 ms
GET /lib/jquery/dist/jquery.min.js -> 200 in 4 ms
GET /lib/bootstrap/dist/js/bootstrap.bundle.min.js -> 200 in 0 ms
GET /lib/bootstrap/dist/css/bootstrap.min.css -> 200 in 26 ms
GET /js/site.js?v=… -> 200 in 0 ms
GET /tasks -> 200 in 1 ms
GET /css/site.css?v=… -> 200 in 2 ms
GET /TaskFlow.styles.css?v=… -> 200 in 0 ms
GET /lib/bootstrap/dist/css/bootstrap.min.css -> 304 in 9 ms
GET /lib/jquery/dist/jquery.min.js -> 304 in 18 ms
GET /js/site.js?v=… -> 304 in 1 ms
GET /lib/bootstrap/dist/js/bootstrap.bundle.min.js -> 304 in 92 ms
```

And here’s what happened when Chromium opened the home page, and then clicked See my tasks. The page itself, then six more requests: two stylesheets, the scoped stylesheet, and three scripts. The middleware logs every request, including files, because every request passes through the whole pipeline until something answers it. Then, for `/tasks`, some files answered 304 not modified. The browser already had a copy, and asked: has this changed? The server answered: no, use your copy. That saves sending the file again. A log like this is a great way to understand what a browser really does.

### Why don’t we see ASP.NET Core’s own messages?

{{code 18/TaskFlow/appsettings.Development.json 1-8}}

You might wonder why the console shows our own log lines, but very little from ASP.NET Core itself. The answer is in `appsettings.Development.json`. Under `LogLevel`, `Default` is `Information`. So messages at information level and above are shown. But `Microsoft.AspNetCore` is `Warning`. For everything inside ASP.NET Core, only warnings and errors are shown, which keeps the console quiet. Each part of ASP.NET Core logs under a category name, and you can change the level for any category, without changing any code. Let’s use that to watch routing think.

### Watching routing decide: GET /tasks/1

```text
$ Logging__LogLevel__Microsoft.AspNetCore.Routing=Debug dotnet run
dbug: …Routing.Matching.DfaMatcher[1001]
      2 candidate(s) found for the request path '/tasks/1'
dbug: …Routing.Matching.DfaMatcher[1005]
      Endpoint 'TaskFlow.Controllers.TasksController.Details (TaskFlow)' with route pattern
        'tasks/{id:int:min(1)}' is valid for the request path '/tasks/1'
dbug: …Routing.Matching.DfaMatcher[1003]
dbug: …Routing.Matching.DfaMatcher[1004]
dbug: …Routing.EndpointRoutingMiddleware[1]
      Request matched endpoint 'TaskFlow.Controllers.TasksController.Details (TaskFlow)'
```

As you learned in Chapter 16, settings can come from environment variables, with double underscores between the parts. I set the routing category to debug, the most detailed level, and requested `/tasks/1`. Here are the real routing messages, a little shortened. Two candidates found for the request path `/tasks/1`. The Details endpoint, with its pattern, is valid. The second candidate was the static files fallback, which checks whether a file with that name exists in wwwroot.

It doesn’t, so it was rejected. I’ve left those lines out to save space. Then: request matched endpoint, `TasksController.Details`. And: executing endpoint. So you can see exactly which code was chosen, and why. When routing surprises you, this is how you find out what it was thinking.

### Watching routing decide: GET /tasks/abc

```text
# then GET /tasks/abc
dbug: …Routing.Matching.DfaMatcher[1001]
      2 candidate(s) found for the request path '/tasks/abc'
dbug: …Routing.Matching.DfaMatcher[1003]
      Endpoint 'TaskFlow.Controllers.TasksController.Details (TaskFlow)' with route pattern
        'tasks/{id:int:min(1)}' was rejected by constraint
        'id':'…Routing.Constraints.IntRouteConstraint' with value 'abc' for the request path
        '/tasks/abc'
dbug: …Routing.Matching.DfaMatcher[1004]
      Endpoint 'TaskFlow.Controllers.TasksController.Details (TaskFlow)' with route pattern
        'tasks/{id:int:min(1)}' is not valid for the request path '/tasks/abc'
dbug: …Routing.Matching.DfaMatcher[1003]
dbug: …Routing.Matching.DfaMatcher[1004]
dbug: …Routing.EndpointRoutingMiddleware[2]
      Request did not match any endpoints
```

And `/tasks/abc`. The Details endpoint was rejected by the constraint on `id`, the `IntRouteConstraint`, with the value abc. Then: request did not match any endpoints. That’s the 404, explained in plain words. Debug logging is very detailed, so switch it on only while you investigate a problem, and switch it off again. The environment variable makes that easy: no code changes, and nothing to forget to undo in your files.
