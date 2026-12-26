---
chapter: 18
lesson: 2
---

# Constraints and attribute routes

## Route constraints {: data-t="1107" }

### Route constraints you’ll use most

{{picture 18-019-0 | Route constraints you’ll use most. Constraint Matches; int whole numbers, like 42; min(1), max(...), range(1,10) numbers in limits; alpha letters only (any case); length(3), minlength(...), maxlength(...) text of a certain length; datetime, bool, guid, values that convert to that type; regex(...) a pattern you write; Example pattern; {id:int} {id:int:min(1)} {name:alpha} {code:length(3)} {day:datetime}; {level:regex(*(highlow)}}

Here are the constraints you’ll use most. They go after the parameter’s name, following a colon, and you can combine several, each with its own colon. Int: whole numbers only. The most common constraint of all, for ids. Min, max, and range: numbers within limits. TaskFlow will use int, colon, min one, because no task has an id of zero or less. Alpha: letters only. Length, min length, and max length: text with a certain number of characters. Datetime, bool, guid, decimal, and others: values that can be converted to that type.

And regex: a regular expression, which is a mini-language for describing text patterns. You’ll use a simple one in the independent practice. Now let’s test them for real.

### ConstraintsController: one action per constraint

{{code 18/RoutingLab/Controllers/ConstraintsController.cs 5-19}}

This controller uses attribute routes, which we’ll study properly in a moment. For now, just read the address on each action. Line 6: every address in this controller starts with `/c`. Then one action for each constraint. Int, range one to ten, alpha, and length three. Each action just repeats the value it received.

{{code 18/RoutingLab/Controllers/ConstraintsController.cs 17-32}}

Datetime, which receives a date time, and writes it out in full. Then three special cases. Line 24: a question mark makes the value optional. Line 27: an equals sign gives a default value, hello. And line 30: a star makes a catch-all parameter, which receives the whole rest of the path, slashes included.

### Constraints, tested

{{picture 18-022-0 | Constraints, tested. Real output - .NET SDK 10.0.114 - answered by RoutingLab; $ GET /c/int/42; 200 OK int: 42; $ GET /c/int/4.5; 404 Not Found; $ GET /c/range/7; 200 OK range: 7; $ GET /c/range/11; 404 Not Found; $ GET /c/alpha/Ana; 200 OK alpha: Ana; $ GET /c/alpha/Ana3; 404 Not Found}}

Here are the real results, in pairs: one address that matches, and one that doesn’t. Int, 42: OK. 4.5: 404. It’s a number, but not a whole number. Range seven: OK. Range 11: 404 outside one to ten. Alpha, Ana: OK, capital letters are fine. Ana three: 404 because of the digit.

{{picture 18-023-0 | Constraints, tested. Real output - .NET SDK 10.0.114 - answered by RoutingLab; $ GET /c/code/TEA; 200 OK code: TEA; $ GET /c/code/TEAS; 404 Not Found}}

Code, TEA: OK, three characters. TEAS: 404 four characters.

### Dates, optional values, defaults and catch-all

{{picture 18-024-0 | Dates, optional values, defaults and catch-all. Real output - .NET SDK 10.0.114 - answered by RoutingLab; $ GET /c/date/2026-11-07; 200 OK date: Saturday 7 November 2026; $ GET /c/date/someday; 404 Not Found; $ GET /c/optional; 200 OK optional: (none); $ GET /c/optional/hi; 200 OK optional: hi; $ GET /c/default; 200 OK default: hello; $ GET /c/default/bye; 200 OK bye}}

Date, `2026-11-07`: OK, and the action received a real date: Saturday seven November 2026. Someday: 404. Optional, with nothing after it: OK, and the word is null, so the action wrote none. `optional/hi`: the word is hi. Default, with nothing: the word is hello, the default. `default/bye`: bye.

{{picture 18-025-0 | Dates, optional values, defaults and catch-all. Real output - .NET SDK 10.0.114 - answered by RoutingLab; $ GET /c/docs/guide/routing/intro; 200 OK docs: guide/routing/intro}}

And docs, `/guide`, `/routing`, `/intro`. The catch-all received `guide/routing/intro`: everything after docs, in one value. Catch-alls are useful for things like documentation pages, or file paths.

### Which route wins?

{{code 18/RoutingLab/Controllers/ItemsController.cs 1-14}}

Here’s a question routing has to answer often. The items controller has two actions. Line 9: items, /a name, which could match any word. Line 12: `items/special`, a fixed word. The address `/items/special` matches both. Which wins?

### A fixed word beats a parameter

{{picture 18-027-0 | A fixed word beats a parameter. Real output - .NET SDK 10.0.114 - answered by RoutingLab; $ GET /items/special; 200 OK the special offer; $ GET /items/tea; 200 OK item: tea}}

`/items/special`: the special offer. The fixed word won, and there was no ambiguous match error. `/items/tea`: item tea, from the parameter. Routing ranks routes by how specific they are: fixed words beat parameters, and parameters with constraints beat parameters without. That’s why TaskFlow’s `/tasks/new` and `/tasks/{id}` can live side by side. Only when two routes are equally specific, like the two actions with the same address earlier, does routing give up with an error.

### How routing chooses, in order

{{picture 18-028-0 | How routing chooses, in order. Find the candidates whose pattern fits the path's shape; Remove candidates whose constraints reject a value; Remove candidates for other methods (GET, POST...); Prefer the most specific: fixed words, then constrained values; One left: run it. None: 404. A tie: AmbiguousMatchException}}

Let’s put together what we’ve seen into the steps routing follows for every request. You saw these steps in the debug log too. One: find the candidates, the routes whose patterns fit the shape of the path. Two: remove the candidates whose constraints reject a value, like abc for an int. Three: remove the candidates for other methods, like a POST-only action when the request is a GET. Four: among those left, prefer the most specific: fixed words beat parameters, and constrained parameters beat unconstrained ones. Five: if exactly one is left, run it.

If none, 404. And if two are equally good, the `AmbiguousMatchException`. Keep these five steps in mind, and routing will rarely surprise you.

### Constraints are for matching, not for validation

{{picture 18-029-0 | Constraints are for matching, not for validation. Good use Poor use; {id:int:min(1)}: 'abc' or can never be a {title:maxlength(80)}: a too-long title task, so don't even try to match. deserves a helpful message, not a 404.}}

One important piece of advice, which also appears in Microsoft’s documentation. Constraints decide whether a route matches. When they fail, the visitor gets 404 not found, with no explanation. That’s perfect for values that can never be right, like a task id of abc, or zero. No such task can exist, so not found is the honest answer. But it’s the wrong tool for checking things a visitor typed, like the length of a title.

If someone types a title that’s too long, they deserve a clear message saying so, and a chance to fix it, not a page that says not found. That’s validation, and it’s the subject of Chapter 19.

### The constraints TaskFlow will use, and why

{{picture 18-030-0 | The constraints TaskFlow will use, and why. Pattern Rejects Why; tasks/{id:int:min(1)} abc, 4.5, 0, -3 no task can have such an id; tasks/{id:int:min(1)}/done the same the same rule, for the POST; anything but a whole; tat de:int number; status codes are numbers; Tasks/Details/{id:int} non-numbers only real old addresses get a 301}}

Here are the constraints TaskFlow will use by the end of the chapter, and the reason for each one. Notice that every one of them rejects values that could never be valid, rather than values a visitor typed by mistake. The task id must be a whole number, at least one, for the details page, and for marking a task done. The friendly error page takes a status code, which is always a number. And the old address for a task’s details only redirects when the id is a number, because only those addresses ever existed.

A rule of thumb: add a constraint whenever a value has an obvious type. It costs nothing, and protects your actions from nonsense.

{{sim routes}}

## Attribute routes {: data-t="1550" }

### Writing attribute routes

{{picture 18-031-0 | Writing attribute routes. Attribute [Route("tasks")] [HttpGet("")]; [HttpGet("{id:int:min(1)}")]; [HttpGet("new")] [HttpPost("new")]; [HttpPost("{id:int:min(1)}/done")]; [Route("[controller]")]; Where; class; action; action; action; action; class; Means; every address here starts with /tasks; GET /tasks itself; GET /tasks/3; GET and POST /tasks/new; POST /tasks/3/done; a token: the controller's name, 'Tasks'}}

Now, attribute routes. You write them in square brackets, on the controller class, and on each action. On the class, Route, with tasks, sets the start of every address in this controller. On each action, HTTP Get, or HTTP Post, does two jobs at once: it says which method the action answers, and it adds the rest of the address. An empty string means the address is just `/tasks`. Curly brackets work exactly as in conventional routes, with constraints: `/tasks/3`.

A literal word, like new, is just part of the address. The GET and the POST can share it, because their methods differ. And parameters can sit in the middle of an address: `/tasks/3/done`. Finally, a token: controller in square brackets, inside the quotes. It’s replaced by the controller’s name. Some teams like this, because renaming the class renames the addresses. TaskFlow writes tasks explicitly instead, because I want the addresses to stay the same, even if the code changes.

### A mistake on purpose: two actions, one address

{{picture 18-032-0 | A mistake on purpose: two actions, one address. Screenshot. localhost:5256/lab/same Chromium RoutingLab /lab/same; An unhandled exception occurred while processing the request. AmbiguousMatchException: The request matched multiple endpoints. Matches: RoutingLab.Controllers.LabController.First (RoutingLab) RoutingLab.Controllers.LabController.Second (RoutingLab); candidateState); Query Cookies Headers' Routing; AmbiguousMatchException: The request matched multiple endpoints. … The picture shows more.}}

With attribute routes, you choose every address yourself, so it’s possible to give two actions the same one. RoutingLab’s Lab controller does that on purpose: two actions, First and Second, both with HTTP Get, same. Here’s what really happened when I opened `/lab/same`. `AmbiguousMatchException`: the request matched multiple endpoints. And it names them: `LabController.Second`, and `LabController.First`. Routing found two equally good matches, and refused to guess. Notice that this error only appears when someone requests that address.

The app built and started without any complaint. So whenever you add or change routes, request every address at least once. In this chapter’s case study, you’ll write a small program that does exactly that, automatically.

## TaskFlow’s new addresses {: data-t="1697" }

### TasksController: attribute routes

{{code 18/TaskFlow/Controllers/TasksController.cs 6-21}}

Now let’s give TaskFlow its new addresses. Here’s the top of the tasks controller. Line 7: Route, tasks, on the class. In small letters, which is the usual style for addresses on the web. Line 20: HTTP Get with an empty string, on Index. So Index answers GET `/tasks`. Its parameters have changed too, for filtering and sorting, which you’ll see later in the chapter. The comments above it list the addresses it answers. Keep comments like these up to date: they’re the quickest way for a reader to see the addresses.

### TasksController: the other actions

{{code 18/TaskFlow/Controllers/TasksController.cs 47-62}}

And the other actions. Their code is unchanged from Chapter 17. Only the attributes are new. Line 48: Details, at curly bracket id, colon int, colon min one. So `/tasks/1` matches, but `/tasks/0`, and `/tasks/abc`, don’t. The comma, `Name = "TaskDetails"`, gives this route a name. You’ll use that name for a redirect soon.

{{code 18/TaskFlow/Controllers/TasksController.cs 75-90}}

Lines 60 and 67: the two Create actions, GET and POST, both at `/tasks/new`. Why new, instead of create? It’s just a choice, and a common one: `/tasks/new` reads naturally as the new task page.

### The new addresses, tested

{{picture 18-036-0 | The new addresses, tested. Real output - .NET SDK 10.0.114 - answered by TaskFlow (status lines); $ curl -i ../tasks; 200 OK; $ curl -i ../Tasks; 200 OK; curl -i ../tasks/1; 200 OK; $ curl -i ../tasks/0; 404 Not Found; $ curl -i ../tasks/abc; 404 Not Found; $ curl -i ../tasks/new; 200 OK}}

And line 82: Done, a POST to `/tasks`, `/an` id, `/done`. Each attribute route is in one place, right next to the code that answers it.

Here are the real status codes. `/tasks`: 200. And `/tasks` with a capital T: also 200. Attribute routes ignore capital letters too. `/tasks/1`: 200, the details page. `/tasks/0`, and `/tasks/abc`: 404. The constraints stopped them, so the Details action never ran. That’s the improvement over Chapter 17, where abc reached the action as zero. `/tasks/new`: 200, the form.

{{picture 18-038-0 | The new addresses, tested. Real output - .NET SDK 10.0.114 - answered by TaskFlow (status lines); $ curl -i ../Tasks/Index; 404 Not Found}}

And `/Tasks/Index`: 404. In Chapter 17, this address worked, through the default conventional route. But Index now has an attribute route, and remember the rule: an action with an attribute route can only be reached through its attribute route. The default route no longer leads there. That rule will matter again in the case study.

### The right address, the wrong method

{{picture 18-039-0 | The right address, the wrong method. Real output - .NET SDK 10.0.114 - answered by TaskFlow; $ curl -i; HTTP/1.1 404 Not Found; Content-Type: text/html; charset=utf-8 (the friendly page)}}

One more test. The Done action only accepts POST. What happens with a GET to `/tasks/1/done`, as if someone typed it in the address bar? In Chapter 16, a minimal API in the same situation answered 405, method not allowed. I expected the same here. But the real answer was 404 `NotFound`, with TaskFlow’s friendly page. So don’t rely on a 405 to tell you that you used the wrong method. When an address you know exists says not found, check whether the action accepts GET or POST.

### The views didn’t change at all

{{picture 18-040-0 | The views didn’t change at all. In the view (unchanged); <a asp-action="Details" asp-route-id="@task.Id">; <a asp-action="Create">; <form asp-action="Create" method="post">; <form asp-action="Done" asp-route-id="@task.Id">; RedirectToAction(nameof(Index)); Chapter 17 HTML; /Tasks/Details/2; /Tasks/Create; /Tasks/Create; /Tasks/Done/1; /Tasks; Chapter 18 HTML; /tasks/2; /tasks/new; /tasks/new; /tasks/1/done; /tasks}}

Now for the best part. I didn’t change a single line in TaskFlow’s views. Yet every link, and every form, now uses the new addresses. Here’s what Chromium really found, compared with Chapter 17. The task title link: `/tasks/2`, instead of `/Tasks/Details/2`. The add a task link, and the form’s action: `/tasks/new`. The Done button’s form: `/tasks/1/done`. And after adding a task, `RedirectToAction` took the browser to `/tasks`. Tag helpers and `RedirectToAction` don’t contain addresses. They contain the names of controllers and actions, and ask the routing system to write the address.

When the routes changed, the addresses changed with them. This is the reverse direction of routing that I mentioned earlier: generating addresses, as well as matching them. It’s why, in Chapter 17 I asked you to use tag helpers rather than typing addresses.

### A task’s page, at its new address

{{picture 18-041-0 | A task’s page, at its new address. Screenshot. Chromium after clicking 'Call supplier'; TaskFlow Home My tasks About; Call supplier Priority High Due Sunday 8 November 2026; Status To do; Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 18}}

And here’s the result in the browser. I clicked call supplier in the list, and the address bar shows `/tasks/2`. The page is exactly the same as before: the same view, the same model, the same layout. Only the address changed. That’s a good sign of a well-organised app: you could redesign every address without touching a single view. Routing is a separate concern from what the pages show.

## Guided exercise 1 {: data-t="2038" }

### Guided exercise 1: TaskFlow’s new addresses

{{picture 18-042-0 | Guided exercise 1: TaskFlow’s new addresses. Give TasksController attribute routes, and test every address; [Route("tasks")]; [HttpGet("")], [HttpGet("{id:int:min(1)}")], [HttpGet("new")], [HttpPost("new")], [HttpPost("{id:int:min(1)}/done")]}}

Guided exercise one. Open your TaskFlow project from Chapter 17, and give the `TasksController` attribute routes, exactly as you’ve just seen. Don’t touch the views. Then run it, and test: `/tasks`, `/tasks/1`, `/tasks/0`, `/tasks/abc`, `/tasks/new`, and a POST, by adding a task and clicking Done. Open the page source, and check that the links use the new addresses. If you can, also add the debug `/routes` endpoint to `Program.cs`, inside the is development check, and compare its list with mine.

And try one experiment: give two actions the same attribute route, request that address, and read the ambiguous match error. Then put it back.
