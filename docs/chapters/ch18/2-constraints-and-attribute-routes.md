---
chapter: 18
lesson: 2
---

# Constraints and attribute routes

## Route constraints {: data-t="1107" }

### Route constraints you’ll use most

| Constraint | Matches | Example pattern |
| --- | --- | --- |
| `int` | whole numbers, like 42 | `{id:int}` |
| `min(1)`, `max(…)`, `range(1,10)` | numbers in limits | `{id:int:min(1)}` |
| `alpha` | letters a to z only (any case) | `{name:alpha}` |
| `length(3)`, `minlength(…)`, `maxlength(…)` | text of a certain length | `{code:length(3)}` |
| `datetime`, `bool`, `guid`, `decimal` | values that convert to that type | `{day:datetime}` |
| `regex(…)` | a pattern you write | `{level:regex(^(high\|low)$)}` |

Here are the constraints you’ll use most. They go after the parameter’s name, following a colon, and you can combine several, each with its own colon. `int`: whole numbers only. The most common constraint of all, for ids. `min`, `max`, and `range`: numbers within limits. TaskFlow will use `int:min(1)`, because no task has an id of zero or less. `alpha`: letters only. `length`, `minlength`, and `maxlength`: text with a certain number of characters. `datetime`, `bool`, `guid`, `decimal`, and others: values that can be converted to that type.

And `regex`: a regular expression, which is a mini-language for describing text patterns. You’ll use a simple one in the independent practice. Now let’s test them for real.

### ConstraintsController: one action per constraint

{{code 18/RoutingLab/Controllers/ConstraintsController.cs 5-19}}

This controller uses attribute routes, which we’ll study properly in a moment. For now, just read the address on each action. Line 6: every address in this controller starts with `/c`. Then one action for each constraint: `int`, `range(1,10)`, `alpha`, and `length(3)`. Each action just repeats the value it received.

{{code 18/RoutingLab/Controllers/ConstraintsController.cs 17-32}}

`datetime`, which receives a `DateTime`, and writes it out in full. Then three special cases. Line 24: a question mark makes the value optional. Line 27: an equals sign gives a default value, hello. And line 30: a star makes a catch-all parameter, which receives the whole rest of the path, slashes included.

### Constraints, tested

| Request | Answer |
| --- | --- |
| `GET /c/int/42` | 200 OK: `int: 42` |
| `GET /c/int/4.5` | 404 Not Found |
| `GET /c/range/7` | 200 OK: `range: 7` |
| `GET /c/range/11` | 404 Not Found |
| `GET /c/alpha/Ana` | 200 OK: `alpha: Ana` |
| `GET /c/alpha/Ana3` | 404 Not Found |

Here are the real results, in pairs: one address that matches, and one that doesn’t. For `int`, 42 is OK, but 4.5 gives 404. It’s a number, but not a whole number. For `range`, 7 is OK, but 11 gives 404: it’s outside one to ten. For `alpha`, Ana is OK, because capital letters are fine, but Ana3 gives 404, because of the digit.

| Request | Answer |
| --- | --- |
| `GET /c/code/TEA` | 200 OK: `code: TEA` |
| `GET /c/code/TEAS` | 404 Not Found |

For the code, TEA is OK: it has three characters. TEAS gives 404: it has four.

### Dates, optional values, defaults and catch-all

| Request | Answer |
| --- | --- |
| `GET /c/date/2026-11-07` | 200 OK: `date: Saturday 7 November 2026` |
| `GET /c/date/someday` | 404 Not Found |
| `GET /c/optional` | 200 OK: `optional: (none)` |
| `GET /c/optional/hi` | 200 OK: `optional: hi` |
| `GET /c/default` | 200 OK: `default: hello` |
| `GET /c/default/bye` | 200 OK: `default: bye` |

Date, `2026-11-07`: OK, and the action received a real date: Saturday 7 November 2026. The word “someday” gives 404. `optional`, with nothing after it, is OK, and the word is `null`, so the action wrote “none”. `optional/hi`: the word is “hi”. `default`, with nothing after it: the word is “hello”, the default. `default/bye`: the word is “bye”.

| Request | Answer |
| --- | --- |
| `GET /c/docs/guide/routing/intro` | 200 OK: `docs: guide/routing/intro` |

And `docs/guide/routing/intro`. The catch-all received `guide/routing/intro`: everything after docs, in one value. Catch-alls are useful for things like documentation pages, or file paths.

### Which route wins?

{{code 18/RoutingLab/Controllers/ItemsController.cs 1-14}}

Here’s a question routing has to answer often. The items controller has two actions. Line 9: `items/{name}`, which could match any word. Line 12: `items/special`, a fixed word. The address `/items/special` matches both. Which wins?

### A fixed word beats a parameter

| Request | Answer |
| --- | --- |
| `GET /items/special` | 200 OK: `the special offer` |
| `GET /items/tea` | 200 OK: `item: tea` |

`/items/special`: the special offer. The fixed word won, and there was no error about two matches. `/items/tea` shows the item called tea, from the parameter. Routing ranks routes by how specific they are: fixed words beat parameters, and parameters with constraints beat parameters without. That’s why TaskFlow’s `/tasks/new` and `/tasks/{id}` can live side by side. Only when two routes are equally specific, like two actions with the same address, does routing give up with an error.

### How routing chooses, in order

1. Find the candidates whose pattern fits the path’s shape.
2. Remove the candidates whose constraints reject a value.
3. Remove the candidates for other methods (GET, POST and so on).
4. Prefer the most specific: fixed words first, then constrained values.
5. One left: run it. None: 404. A tie: AmbiguousMatchException.

Let’s put together what we’ve seen into the steps routing follows for every request. You saw these steps in the debug log too. One: find the candidates, the routes whose patterns fit the shape of the path. Two: remove the candidates whose constraints reject a value, like abc for an `int`. Three: remove the candidates for other methods, like a POST-only action when the request is a GET. Four: among those left, prefer the most specific: fixed words beat parameters, and constrained parameters beat unconstrained ones. Five: if exactly one is left, run it.

If none, 404. And if two are equally good, the `AmbiguousMatchException`. Keep these five steps in mind, and routing will rarely surprise you.

### Constraints are for matching, not for validation

| Good use | Poor use |
| --- | --- |
| `{id:int:min(1)}` | `{title:maxlength(80)}` |
| “abc” or “0” can never be a task, so don’t even try to match | a title that is too long deserves a helpful message, not a 404 |

One important piece of advice, which also appears in Microsoft’s documentation. Constraints decide whether a route matches. When they fail, the visitor gets 404 not found, with no explanation. That’s perfect for values that can never be right, like a task id of abc, or zero. No such task can exist, so not found is the honest answer. But it’s the wrong tool for checking things a visitor typed, like the length of a title.

If someone types a title that’s too long, they deserve a clear message saying so, and a chance to fix it, not a page that says not found. That’s validation, and it’s the subject of Chapter 19.

{{ask ch18-match}}

### The constraints TaskFlow will use, and why

| Pattern | Rejects | Why |
| --- | --- | --- |
| `tasks/{id:int:min(1)}` | abc, 4.5, 0, -3 | no task can have such an id |
| `tasks/{id:int:min(1)}/done` | the same | the same rule, for the POST |
| `status/{code:int}` | anything but a whole number | status codes are numbers |
| `Tasks/Details/{id:int}` | non-numbers | only real old addresses get a 301 |

Here are the constraints TaskFlow will use by the end of the chapter, and the reason for each one. Notice that every one of them rejects values that could never be valid, rather than values a visitor typed by mistake. The task id must be a whole number, at least one, for the details page, and for marking a task done. The friendly error page takes a status code, which is always a number. And the old address for a task’s details only redirects when the id is a number, because only those addresses ever existed.

A rule of thumb: add a constraint whenever a value has an obvious type. It costs nothing, and protects your actions from nonsense.

{{sim routes}}

## Attribute routes {: data-t="1550" }

### Writing attribute routes

| Attribute | Where | Means |
| --- | --- | --- |
| `[Route("tasks")]` | class | every address here starts with `/tasks` |
| `[HttpGet("")]` | action | `GET /tasks` itself |
| `[HttpGet("{id:int:min(1)}")]` | action | `GET /tasks/3` |
| `[HttpGet("new")]`, `[HttpPost("new")]` | action | GET and POST `/tasks/new` |
| `[HttpPost("{id:int:min(1)}/done")]` | action | `POST /tasks/3/done` |
| `[Route("[controller]")]` | class | a token: the controller’s name, “Tasks” |

Now, attribute routes. You write them in square brackets, on the controller class, and on each action. On the class, `[Route("tasks")]` sets the start of every address in this controller. On each action, `[HttpGet]` or `[HttpPost]` does two jobs at once: it says which method the action answers, and it adds the rest of the address. An empty string means the address is just `/tasks`. Curly brackets work exactly as in conventional routes, with constraints: `/tasks/3`.

A literal word, like `new`, is just part of the address. The GET and the POST can share it, because their methods differ. And parameters can sit in the middle of an address: `/tasks/3/done`. Finally, a token: `[controller]`, inside the quotes. It’s replaced by the controller’s name. Some teams like this, because renaming the class renames the addresses. TaskFlow writes tasks explicitly instead, because I want the addresses to stay the same, even if the code changes.

### A mistake on purpose: two actions, one address

{{picture 18-032-0 | Screenshot: the developer exception page. “AmbiguousMatchException: The request matched multiple endpoints. Matches: LabController.First, LabController.Second”.}}

With attribute routes, you choose every address yourself, so it’s possible to give two actions the same one. RoutingLab’s Lab controller does that on purpose: two actions, First and Second, both with `[HttpGet("same")]`. Here’s what really happened when I opened `/lab/same`. `AmbiguousMatchException`: the request matched multiple endpoints. And it names them: `LabController.Second`, and `LabController.First`. Routing found two equally good matches, and refused to guess. Notice that this error only appears when someone requests that address.

The app built and started without any complaint. So whenever you add or change routes, request every address at least once. In this chapter’s case study, you’ll write a small program that does exactly that, automatically.

## TaskFlow’s new addresses {: data-t="1697" }

### TasksController: attribute routes

{{code 18/TaskFlow/Controllers/TasksController.cs 6-21}}

Now let’s give TaskFlow its new addresses. Here’s the top of the tasks controller. Line 7: `[Route("tasks")]`, on the class. In small letters, which is the usual style for addresses on the web. Line 20: `[HttpGet("")]`, with an empty string, on Index. So Index answers GET `/tasks`. Its parameters have changed too, for filtering and sorting, which you’ll see later in the chapter. The comments above it list the addresses it answers. Keep comments like these up to date: they’re the quickest way for a reader to see the addresses.

### TasksController: the other actions

{{code 18/TaskFlow/Controllers/TasksController.cs 47-62}}

And the other actions. Their code is unchanged from Chapter 17. Only the attributes are new. Line 48: Details, at `{id:int:min(1)}`. So `/tasks/1` matches, but `/tasks/0`, and `/tasks/abc`, don’t. The extra part, `Name = "TaskDetails"`, gives this route a name. You’ll use that name for a redirect soon.

{{code 18/TaskFlow/Controllers/TasksController.cs 75-90}}

Lines 60 and 67: the two Create actions, GET and POST, both at `/tasks/new`. Why “new”, instead of “create”? It’s just a choice, and a common one: `/tasks/new` reads naturally as the new task page.

### The new addresses, tested

| Request | Answer |
| --- | --- |
| `/tasks` | 200 OK |
| `/Tasks` | 200 OK |
| `/tasks/1` | 200 OK |
| `/tasks/0` | 404 Not Found |
| `/tasks/abc` | 404 Not Found |
| `/tasks/new` | 200 OK |

And line 82: Done, a POST to `/tasks/{id}/done`. Each attribute route is in one place, right next to the code that answers it.

Here are the real status codes. `/tasks`: 200. And `/tasks` with a capital T: also 200. Attribute routes ignore capital letters too. `/tasks/1`: 200, the details page. `/tasks/0`, and `/tasks/abc`: 404. The constraints stopped them, so the Details action never ran. That’s the improvement over Chapter 17, where abc reached the action as zero. `/tasks/new`: 200, the form.

```text
$ curl -i …/Tasks/Index
404 Not Found
```

And `/Tasks/Index`: 404. In Chapter 17, this address worked, through the default conventional route. But Index now has an attribute route, and remember the rule: an action with an attribute route can only be reached through its attribute route. The default route no longer leads there. That rule will matter again in the case study.

### The right address, the wrong method

```text
$ curl -i http://localhost:5135/tasks/1/done
HTTP/1.1 404 Not Found
Content-Type: text/html; charset=utf-8   (the friendly page)
```

One more test. The Done action only accepts POST. What happens with a GET to `/tasks/1/done`, as if someone typed it in the address bar? In Chapter 16, a minimal API in the same situation answered 405, method not allowed. I expected the same here. But the real answer was 404 not found, with TaskFlow’s friendly page. So don’t rely on a 405 to tell you that you used the wrong method. When an address you know exists says not found, check whether the action accepts GET or POST.

### The views didn’t change at all

| In the view (unchanged) | Chapter 17’s HTML | Chapter 18’s HTML |
| --- | --- | --- |
| `<a asp-action="Details" asp-route-id="@task.Id">` | `/Tasks/Details/2` | `/tasks/2` |
| `<a asp-action="Create">` | `/Tasks/Create` | `/tasks/new` |
| `<form asp-action="Create" method="post">` | `/Tasks/Create` | `/tasks/new` |
| `<form asp-action="Done" asp-route-id="@task.Id">` | `/Tasks/Done/1` | `/tasks/1/done` |
| `RedirectToAction(nameof(Index))` | `/Tasks` | `/tasks` |

Now for the best part. I didn’t change a single line in TaskFlow’s views. Yet every link, and every form, now uses the new addresses. Here’s what Chromium really found, compared with Chapter 17. The task title link: `/tasks/2`, instead of `/Tasks/Details/2`. The add a task link, and the form’s action: `/tasks/new`. The Done button’s form: `/tasks/1/done`. And after adding a task, `RedirectToAction` took the browser to `/tasks`. Tag helpers and `RedirectToAction` don’t contain addresses. They contain the names of controllers and actions, and ask the routing system to write the address.

When the routes changed, the addresses changed with them. This is the reverse direction of routing that I mentioned earlier: generating addresses, as well as matching them. It’s why, in Chapter 17, I asked you to use tag helpers rather than typing addresses.

### A task’s page, at its new address

{{picture 18-041-0 | Screenshot: the details page of Call supplier, after a click in the list. Priority: High. Due: Sunday 8 November 2026. Status: To do.}}

And here’s the result in the browser. I clicked “Call supplier” in the list, and the address bar shows `/tasks/2`. The page is exactly the same as before: the same view, the same model, the same layout. Only the address changed. That’s a good sign of a well-organised app: you could redesign every address without touching a single view. Routing is a separate concern from what the pages show.

## Guided exercise 1 {: data-t="2038" }

### Guided exercise 1: TaskFlow’s new addresses

> **Give TasksController attribute routes, and test every address.**
>
> `[Route("tasks")]`, `[HttpGet("")]`, `[HttpGet("{id:int:min(1)}")]`, `[HttpGet("new")]`, `[HttpPost("new")]` and `[HttpPost("{id:int:min(1)}/done")]`.

Guided exercise one. Open your TaskFlow project from Chapter 17, and give the `TasksController` attribute routes, exactly as you’ve just seen. Don’t touch the views. Then run it, and test: `/tasks`, `/tasks/1`, `/tasks/0`, `/tasks/abc`, `/tasks/new`, and a POST, by adding a task and clicking Done. Open the page source, and check that the links use the new addresses. If you can, also add the `/debug/routes` endpoint to `Program.cs`, inside the `IsDevelopment` check, and compare its list with mine.

And try one experiment: give two actions the same attribute route, request that address, and read the `AmbiguousMatchException`. Then put it back.

[Write it here and check it](practice.md#new-addresses){ .btn }
