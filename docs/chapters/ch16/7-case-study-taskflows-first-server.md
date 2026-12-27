---
chapter: 16
lesson: 7
---

# Case study: TaskFlow’s first server

### TaskFlow: Program.cs

{{code 16/TaskFlow/Program.cs 5-30}}

Now a case study: TaskFlow’s very first server. In Chapter 15, the tasks lived in the browser’s local storage, so they existed only in one browser. Here, they move to the server. Lines 5 to 11: the starting tasks, as a list of records, defined on line 32. `Due` is a nullable `DateOnly`, because a task may have no due date.

{{code 16/TaskFlow/Program.cs 7-22}}

Lines 13 and 14 serve the task list page from wwwroot: the HTML and CSS from Chapter 15. Line 16: GET `/api/tasks` returns the whole list as JSON.

{{code 16/TaskFlow/Program.cs 18-33}}

And lines 18 to 28: POST `/api/tasks`. The parameter `input` is a `NewTask` record. Because it’s a complex type, ASP.NET Core reads it from the request body, as JSON. Check the title on the server, because, as Chapter 12 taught, the server must never trust the browser. Then make a new id, add the task, and return 201, created, with the new task, and its address. This simple version is for one person at a time. If two people add a task at the same moment, both could get the same id, or the list could be damaged. [Chapter 17](../ch17/5-building-taskflow.md) solves that with a lock.

### The API, tested with curl

```text
$ curl -i -X POST …/api/tasks -H "Content-Type: application/json" \
    --data '{"title":"Order new cups","priority":"Low","due":"2026-11-20"}'
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Date: (the date and time)
Server: Kestrel
Location: /api/tasks/5
Transfer-Encoding: chunked

{"id":5,"title":"Order new cups","priority":"Low","due":"2026-11-20","done":false}
$ curl -i -X POST …/api/tasks -H "Content-Type: application/json" --data '{"title":"   ","priority":"Low"}'
HTTP/1.1 400 Bad Request
…
"A task needs a title."
```

First, I tested the API on its own, with curl. A POST, with a content type header saying the body is JSON, and the body: a new task. The real answer: 201 created. A location header with the new task’s address, `/api/tasks/5`. That address doesn’t work yet: this first server can only list all tasks. Try it, and you get 404. And the task itself, with id five, and done false. And a task whose title is only spaces: 400 bad request, with the message that a task needs a title. The server’s own check worked, even though no browser was involved. Testing an API directly like this, before writing any page, is a good habit.

[Write it here and check it](practice.md#first-server){ .btn }

### Quick check

{{ask ch16-title}}

### The page’s script: tasks.js

{{code 16/TaskFlow/wwwroot/tasks.js 2-16}}

The page’s script is now much simpler than Chapter 15’s, because the server keeps the data. `loadTasks` fetches `/api/tasks`, and returns the JSON. `render` builds the list, with `textContent`, as always.

{{code 16/TaskFlow/wwwroot/tasks.js 18-33}}

And the submit listener sends the new task with fetch and POST, like SendOrder in the last chapter, then loads and renders the list again. An empty due date is sent as `null`.


### TaskFlow, with its data on the server

{{picture 16-094-0 | Screenshot: TaskFlow at localhost:5298. A form to add a task, and six open tasks. The last two, “Order new cups” and “Book the plumber”, were added through the server.}}

The real page, after the browser added “Book the plumber”. There are 6 tasks: the four starting tasks, “Order new cups”, which curl had added, and the new one. The page and curl both talked to the same server, so they see the same data. After a reload, the list still had 6 tasks, because they’re on the server now, not in one browser. Any browser, on any device, that opens this address sees the same list.

But this case study also shows the limits, honestly. The tasks are kept in a list in the server’s memory, so when the app stops, everything added is lost. There’s no checking off, no editing, no users, and anyone can add tasks. Fixing each of those is the rest of this book: MVC pages next chapter, forms and validation, a real database in Chapters 22 to 24, and logins in Chapter 25.

### Stop the server, and the new tasks are gone

```text
# first run: add a task, then count
HTTP/1.1 201 Created
5 tasks
# Ctrl+C, dotnet run again, then count
4 tasks
```

To prove that limit, rather than just claim it, I tested it. First run: add a task called “Remember me”: 201 created. The list now has five tasks. Then I stopped the app with Control and C, started it again, and asked for the list: four tasks. “Remember me” is gone, because the list lived only in the app’s memory, and the memory was cleared when the app stopped. A database keeps data on disk, and survives restarts. That’s why Chapters 22 to 24 exist.

## Independent practice {: data-t="4565" }

### Independent practice (on the [practice page](practice.md))

- **A, greetings and prices:** `GET /greet?name=…` (with a default), and `GET /cents/{euros:decimal}`, which refuses negative prices.
- **B, a tiny cake API:** `GET /api/cakes` returns an array. `GET /api/cakes/{index:int}` returns one cake, or 404 with a helpful message.

Now two independent exercises. Solutions are in the PracticeApi project. Practice A: a greeting endpoint, that reads a name from the query string, and says hello, stranger, if there isn’t one. And a price converter, from euros to cents, with a decimal route constraint, that refuses negative prices with a 400. Practice B: a tiny cake API. One endpoint returns all the cakes as JSON. Another returns one cake by its position, or a 404 with a helpful message if the position doesn’t exist.

[Write greetings and prices here](practice.md#greet-cents){ .btn } [Write the cake API here](practice.md#cake-api){ .btn }

### Hints, if you get stuck

- **A, optional query values:** a parameter like `string? name` is read from `?name=…`, and is null when it’s missing.
- **A, a decimal route:** `{euros:decimal}` only matches numbers. Use `Results.BadRequest` for negatives.
- **B, arrays become JSON:** return the array itself. ASP.NET Core writes the JSON.
- **B, helpful 404s:** `Results.NotFound("message")` can carry a message too.

A few hints. Try without them first. For practice A, a nullable string parameter, like `string? name`, is read from the query string, and is `null` when it’s missing. Use `string.IsNullOrWhiteSpace` to check it. A route with `{euros:decimal}` only matches numbers. Inside, return `Results.BadRequest` for a negative price. For practice B, return the array itself, and ASP.NET Core writes the JSON. And `Results.NotFound` can carry a message, to tell the caller what went wrong. Remember that positions in an array start at zero.

### The solutions, tested

| Request | Status | Body |
| --- | --- | --- |
| `GET /greet?name=Ana` | 200 OK | `Hello, Ana!` |
| `GET /greet` | 200 OK | `Hello, stranger!` |
| `GET /cents/2.5` | 200 OK | `{"euros":2.5,"cents":250}` |
| `GET /cents/-1` | 400 Bad Request | `"A price can't be negative."` |
| `GET /cents/abc` | 404 Not Found | (nothing) |

Here are the solutions’ real answers. Greet with the name Ana says hello to Ana. Without a name, it says hello, stranger. The price 2.5 gives 200, with 2.5 euros and 250 cents. Minus one gives 400: a price can’t be negative. And abc gives 404, because the decimal constraint didn’t match, so no endpoint was found.

| Request | Status | Body |
| --- | --- | --- |
| `GET /api/cakes` | 200 OK | `["Sponge","Lemon tart","Carrot cake"]` |
| `GET /api/cakes/1` | 200 OK | `"Lemon tart"` |
| `GET /api/cakes/7` | 404 Not Found | `"There are only 3 cakes (0 to 2)."` |

And the cakes: all three, cake number one, which is lemon tart, because positions start at zero, and cake number seven, which gives 404, with a message that there are only three cakes, zero to two.

## Common mistakes {: data-t="4706" }

### Common mistakes, and how to spot them

| Mistake | What happens | Fix |
| --- | --- | --- |
| Changing code while the app runs | nothing changes in the browser | Ctrl+C, then `dotnet run` again |
| Running two copies | “address already in use” | stop the other terminal’s app |
| Using the wrong port | the browser can’t connect | read “Now listening on” |
| A file outside wwwroot | 404 for your CSS or image | put public files in wwwroot |
| `UseDefaultFiles` missing, or after `UseStaticFiles` | `/` gives 404 instead of index.html | `UseDefaultFiles` first; the order matters |
| Expecting an environment variable to change the environment | `launchSettings.json` wins | `--no-launch-profile`, or edit it |
| Running a real site in Development | error details are shown to everyone | Production on real servers |

Here are the common mistakes for this chapter. Changing the code while the app is running, and wondering why nothing changes. Stop it with Control and C, and run it again. Running two copies at once: the second says the address is already in use. Using the wrong port: always read the “Now listening on” line, because every project has its own port. Putting public files outside wwwroot, and getting 404 for your stylesheet. Forgetting `UseDefaultFiles`, or putting it after `UseStaticFiles`: the address `/` then gives 404 instead of `index.html`.

The pipeline runs in exactly the order of your code. Expecting an environment variable to change the environment, while `launchSettings.json` quietly sets Development. And running a real site in Development, which shows your error details to the world.

### When a page won’t load: a checklist

1. **Is the app running?** Look for “Now listening on” in the terminal, with no error after it.
2. **Is the address right?** Use the same scheme, host and port as “Now listening on”.
3. **What is the status?** Use `curl -i` or the Network panel. 404, 405, 400 and 500 each point somewhere different.
4. **Read the console.** Lines with `fail:` and `warn:` explain 500s and binding problems.
5. **Did you restart?** Ctrl+C and `dotnet run` after every code change.

And when a page won’t load, work through this checklist, in order. Is the app running? Look for “Now listening on”, with no error after it. Is the address exactly right: the same scheme, host, and port? What’s the status code? 404 means no matching endpoint or file. 405, the wrong method. 400, a value that couldn’t be read. 500, an exception in your code. Read the console: `fail` and `warn` lines explain most problems. And did you restart after changing the code? This one catches everybody.
