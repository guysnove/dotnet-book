---
chapter: 16
lesson: 7
---

# Case study: TaskFlow’s first server

### TaskFlow: Program.cs

{{code 16/TaskFlow/Program.cs 5-30}}

Now a case study: TaskFlow’s very first server. In Chapter 15, the tasks lived in the browser’s local storage, so they existed only in one browser. Here, they move to the server. Lines 5 to 11: the starting tasks, as a list of records, defined on line 32. Due is a `DateOnly`, nullable, because a task may have no due date.

{{code 16/TaskFlow/Program.cs 7-22}}

Lines 13 and 14 serve the task list page from wwwroot: the HTML and CSS from Chapter 15. Line 16: GET `/api/tasks` returns the whole list as JSON.

{{code 16/TaskFlow/Program.cs 18-33}}

And lines 18 to 28: POST `/api/tasks`. The parameter input is a `NewTask` record. Because it’s a complex type, ASP.NET Core reads it from the request body, as JSON. Check the title on the server, because, as Chapter 12 taught, the server must never trust the browser. Then make a new id, add the task, and return 201, created, with the new task, and its address. This simple version is for one person at a time. If two people add a task at the same moment, both could get the same id, or the list could be damaged. [Chapter 17](../ch17/5-building-taskflow.md) solves that with a lock.

### The API, tested with curl

{{picture 16-090-0 | The API, tested with curl. Real output - .NET SDK 10.0.114 - answered by TaskFlow; $ curl -i -X POST ../api/tasks -H "Content-Type: application/json" \; --data '{"title":"Order new cups","priority":"Low", HTTP/1.1 201 Created; Content-Type: application/json; charset=utf-8; Date: (the date and time); Server: Kestrel; Location: /api/tasks/5; Transfer-Encoding: chunked; {"id":5,"title":"Order new cups","priority": "Low", "due":"2026-11-20" ,"done": false} … The picture shows more.}}

First, I tested the API on its own, with curl. A POST, with a content type header saying the body is JSON, and the body: a new task. The real answer: 201 created. A location header with the new task’s address, `/api/tasks/5`. That address doesn’t work yet: this first server can only list all tasks. Try it, and you get 404. And the task itself, with id five, and done false. And a task whose title is only spaces: 400 `BadRequest`, a task needs a title. The server’s own check worked, even though no browser was involved. Testing an API directly like this, before writing any page, is a good habit.

### QUICK CHECK

{{picture 16-091-0 | Question: Why does the server check the title, when the page's form already has required? A) It doesn't need to. B) Anyone can send any request, without the page (like curl did). C) Because JavaScript can't check text. D) Only to make the code longer.}}

A quick check. Why does the server check the title, when the page’s form already has required?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 16-091-1 | Question: Why does the server check the title, when the page's form already has required? A) it doesn't need to. B) Anyone can send any request, without the page (like curl did). C) Because JavaScript can't check text. D) Only to make the code longer. Note: Browser checks are a convenience; the server is the only place you control.}}

B. Anyone can send any request, without using your page at all, exactly as curl just did. The server is the only place you control.

{{code 16/TaskFlow/wwwroot/tasks.js 2-16}}

The page’s script is now much simpler than Chapter 15’s, because the server keeps the data. Load tasks fetches `/api/tasks`, and returns the JSON. Render builds the list, with `textContent`, as always.

{{code 16/TaskFlow/wwwroot/tasks.js 18-33}}

And the submit listener sends the new task with fetch and POST, like SendOrder in the last chapter, then loads and renders the list again. An empty due date is sent as null.

</details>

### TaskFlow, with its data on the server

{{picture 16-094-0 | TaskFlow, with its data on the server. Screenshot. localhost:5298/ Chromium served by TaskFlow; TaskFlow My tasks Projects Sign out My tasks New task Priority {Medium Due mm/dd/yyyy; 6 open tasks; Write report (High), due 2026-11-02; Call supplier (High), due 2026-11-05 Renew licence (Medium), due 2026-11-03 Plan team lunch (Low); Order new cups (Low), due 2026-11-20; Book the plumber (High); TaskFlow served by ASP.NET Core, Chapter 16}}

The real page, after the browser added book the plumber. There are 6 tasks: the four starting tasks, order new cups, which curl had added, and the new one. The page and curl both talked to the same server, so they see the same data. After a reload, the list still had 6 tasks, because they’re on the server now, not in one browser. Any browser, on any device, that opens this address sees the same list.

But this case study also shows the limits, honestly. The tasks are kept in a list in the server’s memory, so when the app stops, everything added is lost. There’s no checking off, no editing, no users, and anyone can add tasks. Fixing each of those is the rest of this course: MVC pages next chapter, forms and validation, a real database in Chapters 22 to 24, and logins in Chapter 25.

### Stop the server, and the new tasks are gone

{{picture 16-095-0 | Stop the server, and the new tasks are gone. Real output .NET SDK 10.0.114 - answered by TaskFlow, run twice; $ # first run: add a task, then count; HTTP/1.1 201 Created; tasks; $ # Ctrl+C, dotnet run again, then count; 4 tasks}}

To prove that limit, rather than just claim it, I tested it. First run: add a task called remember me: 201 created. The list now has five tasks. Then I stopped the app with Control and C, started it again, and asked for the list: four tasks. Remember me is gone, because the list lived only in the app’s memory, and the memory was cleared when the app stopped. A database keeps data on disk, and survives restarts. That’s why Chapters 22 to 24 exist.

## Independent practice {: data-t="4565" }

### Independent practice (in your practice materials)

{{picture 16-096-0 | Independent practice (in your practice materials). A — Greetings and prices cake API; GET (with a default), and GET /api/cakes returns an array; GET GET /cents/{euros:decimal}, which refuses /api/cakes/{index:int} returns one cake, or negative prices. 404 with a helpful message.}}

And two independent exercises. Solutions are in the PracticeApi project. Practice A: a greeting endpoint, that reads a name from the query string, and says hello, stranger, if there isn’t one. And a price converter, from euros to cents, with a decimal route constraint, that refuses negative prices with a 400. Practice B: a tiny cake API. One endpoint returns all the cakes as JSON. Another returns one cake by its position, or a 404 with a helpful message if the position doesn’t exist.

### Hints, if you get stuck

{{picture 16-097-0 | Hints, if you get stuck. a parameter like string? name is read from A: optional query values and is null when it's missing {euros:decimal} only matches numbers; A: a decimal route Results.BadRequest for negatives return the array itself; ASP.NET Core writes the; B: JSON arrays become JSON; B: Results.NotFound("message") can carry a message too}}

A few hints. Try without them first. For practice A, a nullable string parameter, like `string?` name, is read from the query string, and is null when it’s missing. Use `string.IsNullOrWhiteSpace` to check it. A route with `euros:decimal` only matches numbers. Inside, return `Results.BadRequest` for a negative price. For practice B, return the array itself, and ASP.NET Core writes the JSON. And `Results.NotFound` can carry a message, to tell the caller what went wrong. Remember that positions in an array start at zero.

### The solutions, tested

{{picture 16-098-0 | The solutions, tested. Real output .NET SDK 10.0.114 - answered by PracticeApi; $ GET /greet?name=Ana; HTTP/1.1 200 OK Ana! $ GET /greet; HTTP/1.1 200 OK Hello, stranger! $ GET /cents/2.5; HTTP/1.1 200; $ GET /cents/-1; HTTP/1.1 400 Bad Request "A price can't be negative."; $ GET /cents/abc; HTTP/1.1 404 Not Found}}

Here are the solutions’ real answers. Greet with name Ana: hello Ana. Without a name: hello, stranger. Cents of 2.5: 200 with euros 2.5, and cents 250. Minus one: 400 a price can’t be negative. And abc: 404 because the decimal constraint didn’t match, so no endpoint was found.

{{picture 16-099-0 | The solutions, tested. Real output .NET SDK 10.0.114 - answered by PracticeApi; $ GET /api/cakes; HTTP/1.1 200 OK ["Sponge","Lemon cake"]; $ GET /api/cakes/1; HTTP/1.1 200 OK "Lemon tart"; $ GET /api/cakes/7; HTTP/1.1 404 Not Found "There are only 3 cakes (0 to 2)."}}

And the cakes: all three, cake number one, which is lemon tart, because positions start at zero, and cake number seven: 404 there are only three cakes, zero to two.

## Common mistakes {: data-t="4706" }

### Common mistakes, and how to spot them

{{picture 16-100-0 | Common mistakes, and how to spot them. Mistake; Changing code while the app runs Running two copies; Using the wrong port; A file outside wwwroot; UseDefaultFiles missing, or after UseStaticFiles; Expecting an env var to change the environment; Running a real site in Development; What happens; nothing changes in the browser address already in use; the browser can't connect; 404 for your CSS or image; gives 404 instead of index.html launchSettings.json wins; error details shown to everyone; Fix … The picture shows more.}}

Here are the common mistakes for this chapter. Changing the code while the app is running, and wondering why nothing changes. Stop it with Control and C, and run it again. Running two copies at once: the second says the address is already in use. Using the wrong port: always read the now listening on line, because every project has its own port. Putting public files outside wwwroot, and getting 404 for your stylesheet. Forgetting use default files, or putting it after use static files: /then gives 404 instead of `index.html`.

The pipeline runs in exactly the order of your code. Expecting an environment variable to change the environment, while `launchSettings.json` quietly sets Development. And running a real site in Development, which shows your error details to the world.

### When a page won’t load: a checklist

{{picture 16-101-0 | When a page won’t load: a checklist. look for "Now listening on" in the terminal, with no error; Is the app running? Right address? same scheme, host and port as "Now listening on"; curl -i, or the Network panel: 404, 405, 400 and 500 each point; What different; Read the console fail: and warn: lines explain 500s and binding problems; Restarted? Ctrl+C and dotnet run after every code change}}

And when a page won’t load, work through this checklist, in order. Is the app running? Look for now listening on, with no error after it. Is the address exactly right: the same scheme, host, and port? What’s the status code? 404 means no matching endpoint or file. 405, the wrong method. 400 a value that couldn’t be read. 500 an exception in your code. Read the console: fail and warn lines explain most problems. And did you restart after changing the code? This one catches everybody.
