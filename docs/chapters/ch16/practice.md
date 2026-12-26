---
chapter: 16
---

# Practice for chapter 16

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

These are web apps, and a web page can’t run a real server. So each box has one more file: a tiny copy of ASP.NET Core. Your code is the same as in a real project. `Server.Get(…)` sends a request to your app, like curl does. Pictures, `.cshtml` views and real addresses still need your own computer.

## Before you start
- Check your tools: run `dotnet --version`. It should start with 10.
- Every project gets its own port. Always read the `Now listening on:` line after `dotnet run`.
- After you change the code, stop the app with Ctrl+C and run it again.
- To see status codes and headers, use `curl -i <address>`. For `POST`, add `-X POST`, a `-H "Content-Type: …"` header and `--data '…'`.

## Guided exercise 1 — Sunny Café's menu API (solution: `CafeApi`)
1. Run `dotnet new web -n CafeApi`, then `cd CafeApi`.
2. At the bottom of Program.cs, add `record MenuItem(int Id, string Name, decimal Price, bool Vegetarian);`. Add a `List<MenuItem>` with four items.
3. Add these endpoints one at a time, and test each one before writing the next:
   - `GET /menu`
   - `GET /menu/{id:int}`, with `Results.NotFound()` and `Results.Ok(item)`
   - `GET /menu/vegetarian`
   - `GET /menu/under/{price:decimal}`
   - `GET /hello/{name}`
   - `GET /search?q=…`, with `Results.BadRequest` when `q` is missing
   - `GET /page`, which returns HTML with `Results.Content(…, "text/html")`
4. Follow the test plan:

| Request | Expected |
|---|---|
| GET /menu | 200, JSON array |
| GET /menu/2 | 200, the tea |
| GET /menu/9 | 404 (your NotFound) |
| GET /menu/abc | 404 (the constraint doesn't match) |
| GET /search?q=TEA | 200, one item |
| GET /search | 400 |
| POST /menu | 405 |

{{exercise cafe-menu-api}}

## Guided exercise 2 — Sunny Café, served by ASP.NET Core (solution: `SunnyCafeSite`)
1. Run `dotnet new web -n SunnyCafeSite`. Copy your whole Sunny Café site into a new `wwwroot` folder.
2. Add `app.UseDefaultFiles();` and then `app.UseStaticFiles();`, in that order.
3. Add `GET /api/open-now`. It takes an optional `DateTime? at` from the query string and returns `{ open, message, checkedAt }`. Use an `OpeningHours.IsOpen` method: Mon–Fri 8–18, Sat 9–17, Sun closed.
4. Add `POST /echo`. It uses `await request.ReadFormAsync()` and returns the fields as text.
5. Add `js/open-now.js` to the contact page, with an empty `<p id="open-now" role="status">`.
6. Test with `?at=2026-11-05T09:30` (open), `?at=2026-11-07T17:30` (closed), `?at=2026-11-08T12:00` (closed) and `?at=tomorrow` (400).

{{exercise open-now-api}}

## Guided exercise 3 — settings and environments (solutions: `Settings`, `Errors`)
1. Add a `"Cafe"` section to appsettings.json, with Name, OpensAt and Tables. Read it with `app.Configuration["Cafe:Name"]` and `GetValue<int>("Cafe:Tables")`.
2. Override the name with an environment variable:
   - PowerShell: `$env:Cafe__Name="Rainy Café"; dotnet run`
   - macOS/Linux: `Cafe__Name="Rainy Café" dotnet run`
3. Add `GET /environment`. Set `ASPNETCORE_ENVIRONMENT=Production` and run `dotnet run`, then run it again with `--no-launch-profile --urls http://localhost:<port>`. Explain the difference.
4. Add `GET /divide/{a:int}/{b:int}`. Request it with 0, in Development and in Production. Compare the browser page, the curl output and the console.

## Case study — TaskFlow's first server (solution: `TaskFlow`)
Serve Chapter 15's task page from `wwwroot`. Add:

- `GET /api/tasks`
- `POST /api/tasks`, which reads a `NewTask` record from JSON, returns 400 for a blank title, and returns `Results.Created` otherwise.

Change `tasks.js` to load from the API and add tasks with `fetch` and POST. Then stop and restart the app, and explain what happens to new tasks.

{{exercise first-server}}

## Independent practice A — greetings and prices (solution: `PracticeApi`)
- `GET /greet?name=…` says "Hello, stranger!" when there is no name.
- `GET /cents/{euros:decimal}` returns `{ euros, cents }`, or 400 for a negative price.

{{exercise greet-cents}}

## Independent practice B — a tiny cake API (solution: `PracticeApi`)
- `GET /api/cakes` returns a string array.
- `GET /api/cakes/{index:int}` returns one cake, or a 404 with a helpful message.

{{exercise cake-api}}

## Explore — follow the Location header
1. Add a task with curl, using `-i` to see the headers. The answer is 201, with an address such as `/api/tasks/5`.
2. Ask for that address: `curl -i http://localhost:<port>/api/tasks/5`. The answer is 404. Why?
3. Repair it: add `app.MapGet("/api/tasks/{id}", (int id) => ...)`. Return the task, or `Results.NotFound()` when there is none.

## Explore (no solution needed)
- Run `dotnet new mvc -n MvcPeek` and `dotnet new webapp -n RazorPeek`. Run both, and find which file makes each part of the home page.
- Run `dotnet add package Humanizer.Core` in a new project, and use `.Humanize()` (see `PackageDemo`).
- Open the Network panel in your browser's developer tools and reload your Sunny Café site. Count the requests.

## Answers

Every project is in `code/` and targets .NET 10. Every result below is real. `../capture.py` started each app with `dotnet run` (SDK 10.0.114), sent real requests with curl and headless Chromium, and saved the console output and responses to `../shots/runs.json`. The ports come from each project's launchSettings.json, which the template generated at random, so yours will differ.

<details class="answer" markdown="1"><summary>Guided exercise 1 — CafeApi</summary>

| Request | Status | Body (start) |
|---|---|---|
| GET / | 200 OK | `Welcome to Sunny Café!` |
| GET /menu | 200 OK | `[{"id":1,"name":"Coffee","price":2.20,"vegetarian":true},{"id":2,"name":"Tea","price":1.80` |
| GET /menu/2 | 200 OK | `{"id":2,"name":"Tea","price":1.80,"vegetarian":true}` |
| GET /menu/9 | 404 Not Found | (empty) |
| GET /menu/abc | 404 Not Found | (empty) |
| GET /hello/Ana | 200 OK | `Hello, Ana! Your table is ready.` |
| GET /search?q=TEA | 200 OK | `[{"id":2,"name":"Tea","price":1.80,"vegetarian":true}]` |
| GET /search | 400 Bad Request | `"Please give a search word, like /search?q=tea"` |
| GET /page | 200 OK | a whole HTML page, with the title “Sunny Café” |
| GET /menu/vegetarian | 200 OK | `[{"id":1,"name":"Coffee","price":2.20,"vegetarian":true},{"id":2,"name":"Tea","price":1.80` |
| GET /menu/under/3 | 200 OK | `["Coffee","Tea"]` |

</details>

<details class="answer" markdown="1"><summary>Guided exercise 2 — SunnyCafeSite</summary>

- `?at=2026-11-05T09:30` → `{"open":true,"message":"We're open now. Come in!","checkedAt":"Thursday 09:30"}`
- `?at=2026-11-07T17:30` → `{"open":false,"message":"We're closed right now.","checkedAt":"Saturday 17:30"}`
- `?at=2026-11-08T12:00` → `{"open":false,"message":"We're closed right now.","checkedAt":"Sunday 12:00"}`
- `?at=tomorrow` → `HTTP/1.1 400 Bad Request` (failed to bind parameter)
- `POST /echo` (form) → `Received: · drink = tea · size = small · quantity = 2 · name = Ben`
- In Chromium, the contact page said "We're closed right now." (screenshot taken Saturday 05:39). The order total still worked: "Total: €3.60".
- Requests made when loading `/`: GET / 200, GET /css/style.css 200, GET /images/coffee.png 200

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3 — Settings and Errors</summary>

- `/` → "Sunny Café opens at 08:00 and has 12 tables."; with `Cafe__Name="Rainy Café"` → "Rainy Café opens at 08:00 and has 12 tables."
- `ASPNETCORE_ENVIRONMENT=Production dotnet run` → "Environment: Development" (the launch profile overrides it). With `--no-launch-profile --urls …` → "Environment: Production"
- `/divide/10/2` → "10 / 2 = 5". `/divide/10/0` gives 500 in both environments: Development shows the developer exception page (Program.cs, line 7); Production returns `Content-Length: 0`.

</details>

<details class="answer" markdown="1"><summary>Pipeline, services and logging</summary>

- Pipeline console for `/`, `/hello.txt` and `/missing`: the static file never reached the endpoint, and every response (including the 404) had `X-Cafe: Sunny`.
- Services: `/count` always reports "This request's counter: 2" (scoped). The singleton's request count went 0 → 2 after two `/menu` calls.
- RequestInfo: curl sent 3 headers, Chromium 13. `/order/50` logged `warn: Program[0] Unusually large order: 50 items`.

</details>

<details class="answer" markdown="1"><summary>Case study — TaskFlow</summary>

- `POST /api/tasks` (valid) → `HTTP/1.1 201 Created`, with `Location: /api/tasks/5`. A blank title → `HTTP/1.1 400 Bad Request` "A task needs a title."
- In the browser, adding "Book the plumber" gave 6 tasks; after a reload there were still 6.
- Restart test: after adding a task there were 5; after Ctrl+C and `dotnet run` there were 4.

</details>

<details class="answer" markdown="1"><summary>Independent practice — PracticeApi</summary>

- `GET /greet?name=Ana` → 200 OK `Hello, Ana!`
- `GET /greet` → 200 OK `Hello, stranger!`
- `GET /cents/2.5` → 200 OK `{"euros":2.5,"cents":250}`
- `GET /cents/-1` → 400 Bad Request `"A price can't be negative."`
- `GET /cents/abc` → 404 Not Found, with an empty body
- `GET /api/cakes` → 200 OK `["Sponge","Lemon tart","Carrot cake"]`
- `GET /api/cakes/1` → 200 OK `"Lemon tart"`
- `GET /api/cakes/7` → 404 Not Found `"There are only 3 cakes (0 to 2)."`

</details>

<details class="answer" markdown="1"><summary>PackageDemo (Humanizer.Core 3.0.10)</summary>

- `GET /wait/90` → Your table will be ready in 1 hour, 30 minutes.
- `GET /wait/5` → Your table will be ready in 5 minutes.
- `GET /items/1` → You ordered 1 item.
- `GET /items/3` → You ordered 3 items.

</details>

<details class="answer" markdown="1"><summary>Publishing HelloWeb</summary>

`dotnet publish -c Release` produced 9 files, 105 KB: HelloWeb, HelloWeb.deps.json, HelloWeb.dll, HelloWeb.pdb, HelloWeb.runtimeconfig.json, HelloWeb.staticwebassets.endpoints.json, appsettings.Development.json, appsettings.json, web.config.

</details>

<details class="answer" markdown="1"><summary>Not demonstrated</summary>

`dotnet watch`: on the computer used for this book, it started the app, but it didn't detect file changes within 40 seconds (even with the polling file watcher). So the lesson describes it and doesn't show it. Visual Studio, VS Code's debugger, and trusting the HTTPS certificate (`dotnet dev-certs https --trust`) are described, not shown.

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/16).
