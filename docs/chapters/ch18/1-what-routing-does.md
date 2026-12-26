---
chapter: 18
lesson: 1
---

# What routing does

## Why this matters {: data-t="177" }

### TaskFlow’s addresses: before and after this chapter

{{picture 18-003-0 | TaskFlow’s addresses: before and after this chapter. What Chapter 17 Chapter 18 The list /Tasks /tasks One task /Tasks/Details/1 /tasks/1 Add a task /Tasks/Create /tasks/new Mark done POST /Tasks/Done/1 POST /tasks/1/done /tasks/abc reached Details, with id 0 never reaches the code: 404 A missing task a blank page a friendly 'Page not found' An old bookmark 301: moved permanently}}

Here’s what will change in TaskFlow, so you know where we’re going. The addresses get shorter and cleaner. The list is `/Tasks`. One task is `/tasks/1`, instead of `/Tasks/Details/1`. The form is `/tasks/new`. And marking task one as done is a POST to `/tasks/1/done`. Addresses like these are easier to read, to type, and to share. Bad addresses are stopped earlier. In Chapter 17 `/Tasks` `/details/abc` reached the Details action with an id of zero. From this chapter, an address like that never reaches your code at all.

A missing task shows a friendly page instead of a blank one. And old addresses, from Chapter 17 keep working: anyone with an old bookmark is sent to the new address automatically.

### What makes a good address?

{{picture 18-004-0 | What makes a good address?. Readable Lowercase, hyphens Stable /tasks/3 says what it is. /tasks/new, once shared, an address Nouns for things, not /blog/opening-day: easy to should keep working, or verbs. type and say aloud. redirect. Hackable No secrets Changes use POST the address names the remove the end of /tasks/3 addresses end up in logs, and you get /tasks: the list. histories and screenshots. thing; the metho…}}

Before we start, what makes a good address? Here are six guidelines that most experienced web developers agree on. Readable: `/tasks/3` says what it is. Use nouns for things, like tasks, not verbs, like get task. Lowercase, with hyphens between words: easy to type, and easy to read out loud on a phone call. Stable: once an address has been shared, it should keep working forever, or redirect to its new home. Hackable: if you remove the end of `/tasks/3`, you get `/tasks`, the list. Visitors can guess their way around. No secrets: addresses are saved in browser histories, server logs, and screenshots, so never put passwords or private information in them.

And changes use POST: the address names the thing, like task three’s done status, and the method says what to do with it.

## What routing does {: data-t="312" }

### Where routing fits in the pipeline

{{picture 18-005-0 | Where routing fits in the pipeline. Request arrives UseRouting() Middleware in between GET /tasks/1 matches it to an endpoint e.g. UseAuthorization() Response The endpoint runs back through the middleware TasksController.Details(1)}}

First, let’s be precise about what routing is. When a request arrives, it travels through the middleware in `Program.cs`, in order, as you saw in Chapter 16. Use routing is the middleware that looks at the request’s method and path, and chooses the endpoint that should answer it. An endpoint is anything that can answer a request: a controller action, a map get, or a static file. Use routing only chooses. It doesn’t run anything yet.

Then other middleware can run, already knowing which endpoint was chosen. Use authorization, for example, will check whether the visitor is allowed to use that endpoint, from Chapter 25. At the end of the pipeline, the chosen endpoint runs: here, the Details action, with an id of one. And the response travels back out. If no endpoint matched, there’s nothing to run, and the answer is 404. So routing has two jobs: matching incoming requests to code, and, as you’ll see later, the reverse: generating addresses for links.

### Every route TaskFlow has, at the end of this chapter

{{picture 18-006-0 | Every route TaskFlow has, at the end of this chapter. Cx x) Real output - .NET SDK 10.0.114 - answered by TaskFlow's /debug/routes $ curl http://Localhost:5135/debug/routes (controLler=Home)/(action=Index)/(id?) status/(code:int) tasks tasks/(id:int:min(1)) tasks/(id:int:min(1))/done Tasks/Create Tasks/Details/(id:int) tasks/new}}

It helps enormously to see every route an app has. I added a small endpoint to TaskFlow, called `/debug/routes`, which lists them. Here’s its real answer, at the end of this chapter. We’ll build every line of this together. The first line is the default conventional route, from Chapter 17, still used by the home controller. Then status `/code`: the friendly error page. Then five routes starting with tasks: the list, one task with a number, marking a task done, and the form, at `tasks/new`.

And two with a capital T: `Tasks/Create`, and Tasks `/Details/an` id. Those are Chapter 17’s old addresses, kept alive so that old bookmarks still work. Notice the curly brackets: they mark the parts that change, like the id, and some have extra rules after a colon, like int, and min one. Those rules are called constraints, and they’re coming up soon.

### Without the filter: RoutingLab’s full list

{{picture 18-007-0 | Without the filter: RoutingLab’s full list. Real output - .NET SDK 10.0.114 - answered by RoutingLab's /debug/routes (first lines) $ curl http://localhost :5256/debug/routes (xxpath: file) (controller=Home)/(action=Index)/(id?) (controller=Home)/(action=Index)/(id?) (controller=Home)/(action=Index)/(id?) (controller=Home)/(action=Index)/(id?) (controller=Home)/(action=Index)/(id?) /debug/routes blog/(year:int)/(month…}}

For comparison, here’s the playground’s version, which lists every endpoint without filtering. The first line, path, colon file, with two stars, is the static files fallback. Then the conventional routes, repeated once for each action they can reach. And then, further down, the attribute routes, and line after line of file names: every file in wwwroot, each with a compressed copy. In total, 406 lines, most of them files. That’s why TaskFlow’s version keeps only the controller actions. Endpoints really are everywhere: every file and every action is one.

### How /debug/routes works

{{code 18/TaskFlow/Program.cs 44-54}}

Here’s that small endpoint, at the end of TaskFlow’s `Program.cs`. You don’t need to write this yourself, but it’s a useful tool, so let’s read it. Line 45: only in Development. A list of every route is useful for you, but it’s information that strangers shouldn’t see, so in Production, this endpoint doesn’t exist. I checked this with the RoutingLab playground, which you’ll meet in a moment and has the same kind of endpoint: run in Production, `/debug/routes` answered 404.

Line 47: a map get, whose lambda asks for an `EndpointDataSource`. That’s a service, provided by ASP.NET Core, which knows every endpoint in the app. Lines 48 to 53: LINQ, from Chapter 9. Take the endpoints that have a route pattern, keep only those that belong to controller actions, take each pattern’s text, remove duplicates, and sort them. Then join them with new lines. Why only controller actions? Because the static assets middleware creates an endpoint for every file in wwwroot, including compressed copies. In the RoutingLab playground, which lists everything, the list starts with dozens of file names. Filtering keeps it readable.

### Which parts of an address does routing use?

{{picture 18-009-0 | Which parts of an address does routing use?. Part Example Used by scheme http Kestrel, HTTPS redirection host and port localhost:5135 Kestrel (which app?) path /tasks/1 routing: chooses the endpoint query string ?show=open&sort=due model binding (not routing) fragment #notes the browser only: never sent}}

A quick reminder of the parts of an address, from Chapter 16, and which of them routing looks at. The scheme and the host and port decide which server, and which app, receives the request. Routing doesn’t use them. The path is what routing matches: `/tasks/1`. Together with the method, GET or POST, it decides the endpoint. The query string is not used for choosing the endpoint. It’s read later, by model binding, as you’ll see when we filter TaskFlow’s list.

And the fragment, after a hash sign, is never sent to the server at all. The browser uses it to jump to a part of the page.

### Two ways to define routes

{{picture 18-010-0 | Two ways to define routes. Conventional routes Attribute routes e@ Defined once, in Program.cs e@ Written on each controller and action e@ One pattern serves many controllers e [Route('tasks')], [HttpGet('(id:int)')] e@ (controller)/(action)/(id?) e Every address chosen exactly e@ Good for simple, regular sites @ Good for clean addresses and APIs}}

There are two ways to define routes for controllers, and you’ll use both in this chapter. Conventional routes are defined once, in `Program.cs`, as patterns. One pattern serves every controller that follows the convention. The default route is one. They’re quick, and work well for simple sites where every address has the same shape. Attribute routes are written directly on the controller and its actions, in square brackets. Each address is chosen exactly, so you can design clean addresses like `/tasks/1`. They’re also what Web APIs use, in Chapter 26.

One important rule: an action with an attribute route can only be reached by its attribute route. The conventional routes no longer apply to it. You’ll see that rule in action.

### Which kind should you use?

{{picture 18-011-0 | Which kind should you use?. Conventional Attribute Both, in one app many controllers with the addresses you design: normal and fine: TaskFlow same address shape; quick /tasks/1, /tasks/new; keeps the default route for admin pages; the home anything public and HomeController. page. shareable; Web APIs.}}

So which should you use? There’s no single right answer, but here’s a practical guide. Conventional routes suit apps where many controllers share the same shape of address, and you don’t mind that shape. They’re quick, and every new controller works without extra attributes. Attribute routes suit addresses you want to design carefully: public pages, addresses people share, and Web APIs. Microsoft’s documentation recommends them for APIs. And it’s perfectly normal to use both in one app. By the end of this chapter, TaskFlow’s tasks controller uses attribute routes, while the home controller still uses the default conventional route. Each controller, or even each action, can choose.

## Conventional routes {: data-t="775" }

### A playground: RoutingLab

{{picture 18-012-0 | A playground: RoutingLab. dotnet new mvc -n RoutingLab Three small controllers (Blog, Constraints, Lab), for trying every routing feature safely.}}

As in the last chapter, we’ll experiment in a playground first, and then apply what we learn to TaskFlow. I created RoutingLab, with dotnet new MVC, and added three small controllers: Blog, Constraints, and Lab. It’s in this chapter’s code folder. Every answer you’ll see comes from running it, and asking it with curl. To keep the screens readable, I’ll show just the status, and the body of each response.

### RoutingLab: a second conventional route

{{code 18/RoutingLab/Program.cs 20-35}}

Here’s RoutingLab’s `Program.cs`. It’s the template’s, with two additions. Lines 24 to 27: a second conventional route, called blog. Its pattern is blog, `/year`, `/month`, `/slug`. Slug is a common name for the readable part of an address, like `opening-day`. Year is constrained to int. Month must be an int, and in the range 1 to 12. Line 27: defaults. This pattern has no controller or action part, so the defaults say which ones to use: the blog controller, and its Post action. Every address matching the pattern goes there.

Then the default route, as usual. The blog route is added first. When several conventional routes could match the same address, the order matters, so the official guidance is to put specific routes before general ones. The comment on line 23 reminds us.

{{code 18/RoutingLab/Program.cs 29-44}}

And lines 35 to 42: the same `debug/routes` endpoint, but listing everything, including all the static files.

### BlogController

{{code 18/RoutingLab/Controllers/BlogController.cs 1-13}}

The blog controller is tiny. Its Post action has three parameters: year, month, and slug. Their names match the names in the route pattern, so model binding fills them in from the address. It answers with a sentence, as text.

### The blog route, tested

{{picture 18-016-0 | The blog route, tested. Cx x) Real output - .NET SDK 10.0.114 - answered by RoutingLab $ GET /blog/2026/11/opening-day 200 OK Blog post ‘opening-day', from 11/2026 $ GET /blog/2026/13/opening-day 404 Not Found $ GET /blog/next/11/opening-day 404 Not Found}}

Slash blog, `/2026`, `/11`, `/opening-day`. 200: blog post opening day, from 11 2026. The three values travelled from the address into the action. Month 13: 404. The range constraint refused it, so the blog route didn’t match, and neither did anything else. And the year as the word next: 404 because next isn’t an int. In both cases, the blog controller’s code never ran. That’s the job of a constraint: decide whether a route matches, before any of your code runs.

## Generating addresses {: data-t="959" }

### Routing in reverse: Url.Action

{{code 18/RoutingLab/Controllers/LinksController.cs 9-24}}

Routing works in two directions. So far, we’ve matched addresses to code. The other direction is generating addresses from the names of controllers and actions. Tag helpers do it in views. In C# code, you can do it with `Url.Action`. RoutingLab’s links controller asks for seven addresses, and writes them out. `Url.Action` takes an action name, a controller name, and optionally an object with route values. `Url.RouteUrl` uses a route’s name instead, here, the blog route.

And the last one is a trick question: it asks for the Int action, with an id of abc, which the int constraint would never accept. What will it produce? Let’s see.

### The addresses it generated

{{picture 18-018-0 | The addresses it generated. Real output - .NET SDK 10.0.114 - answered by RoutingLab /links $ curl http://Localhost:5256/Links Home/Index: / Home/Privacy: /Home/Privacy Blog/Post: /blog/2026/11/opening-day route 'blog': /blog/2026/12/winter-menu Constraints/Int: /c/int/5 Lab/Bind + sort: /lab/bind/7?sort=due Constraints/Int, id='abc': /Constraints/Int/abc}}

Here’s the real answer. Home Index: just slash, because both are defaults. Home Privacy: `/Home/Privacy`, from the default route. Blog Post, with a year, a month, and a slug: `/blog/2026/11/opening-day`. The routing system chose the blog route, because it fits those values. And the route name gives the same shape, for December. Constraints Int with id five: `/c/int/5`, from the attribute route. And Lab Bind with an id and a sort: the id went into the path, and sort, which isn’t in the route, became a query string.

And the trick question. With id abc, the attribute route couldn’t be used, because of its int constraint. So the routing system fell back to the default conventional route, and produced `/Constraints/Int/abc`. But that address won’t work: the Int action has an attribute route, so the conventional route can’t reach it. I’d guessed it would return nothing, and I was wrong. The lesson: a generated address isn’t guaranteed to work. Generate addresses from correct values, and test them, as the case study will show.
