---
chapter: 16
lesson: 6
---

# Guided exercises

## Guided exercise 1 {: data-t="3773" }

### Guided exercise 1: Sunny Café’s menu API

> **Build CafeApi yourself, and test every endpoint.**
>
> `dotnet new web`, a record, a list, and the MapGet endpoints. Test with curl and the browser: 200, 404 and 400.

Time for the guided exercises. The finished projects are in this chapter’s code folder. Exercise one: build CafeApi yourself, from an empty project, without copying. Run `dotnet new web -n CafeApi`. Add the menu item record at the bottom of `Program.cs`, and the list. Then add the endpoints one at a time, running the app and testing each one before writing the next: `/menu`, `/menu/{id}`, `/hello/{name}`, and `/search`. For each, try a normal request, and one that should fail.

The real results you saw earlier are your answers. Two tips. After changing the code, stop the app with Control and C, and run it again: a running app doesn’t notice your changes. `dotnet watch` can restart automatically, but on the computer I used for this book it didn’t detect the file changes, so I can’t show you that. And if `dotnet run` says the address is already in use, an earlier copy is still running in another terminal. Stop that one first.

[Write it here and check it](practice.md#cafe-menu-api){ .btn }

### A test plan for CafeApi

| Request | Expected status | Why |
| --- | --- | --- |
| `GET /menu` | 200, JSON | the whole list |
| `GET /menu/2` | 200, JSON | item 2 exists |
| `GET /menu/9` | 404 | no item 9 (our NotFound) |
| `GET /menu/abc` | 404 | the `:int` constraint doesn’t match |
| `GET /search?q=TEA` | 200, one item | the search ignores case |
| `GET /search` | 400 | q is missing |
| `POST /menu` | 405 | only GET is mapped |

Here’s a test plan for exercise one. Writing down what you expect, before you test, is what professional testers do. Then any surprise is obvious. The two normal cases: the whole menu, and item two, both 200, with JSON. The two different 404s: no item nine, which comes from our code, and abc, which never reaches our code. The search, in capitals, and the search with no word: 400. And a POST to `/menu`: 405, because only GET is mapped. Use curl with `-i`, so you can see each status code.

{{ask ch16-status}}

## Guided exercise 2 {: data-t="3896" }

### Guided exercise 2: Sunny Café, served by ASP.NET Core

> **Serve the whole website from wwwroot, and answer two questions from it.**
>
> `UseDefaultFiles` and `UseStaticFiles`, `GET /api/open-now` for the contact page, and `POST /echo` for the order form.

Exercise two: move Sunny Café’s website into an ASP.NET Core app. Create an empty project called SunnyCafeSite. Make a folder called wwwroot, and copy every file of your Sunny Café site into it, keeping the folders, css, images, and js. Then add three things to `Program.cs`.

### SunnyCafeSite: Program.cs

{{code 16/SunnyCafeSite/Program.cs 5-20}}

Here’s the solution’s `Program.cs`. Lines 5 and 6. `UseDefaultFiles` means: when a request is for a folder, like `/`, look for `index.html`. `UseStaticFiles` then sends it. The order matters: default files must come first, because it only changes the path; static files does the sending. Lines 10 to 20: GET `/api/open-now`. The parameter `at` is a nullable date and time, read from the query string. If it’s missing, use the current time.

Then return an anonymous object, with `new` and curly braces, which becomes JSON: open, a message, and the moment that was checked. The optional `at` parameter makes the endpoint easy to test, for any day and time.

{{code 16/SunnyCafeSite/Program.cs 15-30}}

And lines 23 to 28: POST `/echo`, for the café’s forms, which have posted to `/echo` since Chapter 12. `ReadFormAsync` reads every field, and the endpoint sends them back as text. It’s a stand-in: Chapter 19 handles forms properly, with model binding and validation.

### SunnyCafeSite: the opening hours, in C#

{{code 16/SunnyCafeSite/Program.cs 32-44}}

The opening hours are a static class at the end of the file. It’s the same logic as the JavaScript practice exercise in Chapter 15, now in C#, using a switch expression. `TimeOfDay` gives the time as a `TimeSpan`. Then switch on the day of the week: Sunday is closed, Saturday is nine to five, and the `_` means any other day: eight to six. From the opening time, up to but not including the closing time.

[Write it here and check it](practice.md#open-now-api){ .btn }

### Testing /api/open-now

```text
$ curl "…/api/open-now?at=2026-11-05T09:30"
{"open":true,"message":"We're open now. Come in!","checkedAt":"Thursday 09:30"}
$ curl "…/api/open-now?at=2026-11-07T17:30"
{"open":false,"message":"We're closed right now.","checkedAt":"Saturday 17:30"}
$ curl "…/api/open-now?at=2026-11-08T12:00"
{"open":false,"message":"We're closed right now.","checkedAt":"Sunday 12:00"}
$ curl -i "…/api/open-now?at=tomorrow"
HTTP/1.1 400 Bad Request
Microsoft.AspNetCore.Http.BadHttpRequestException: Failed to bind parameter "Nullable<DateTime> at" from "tomorrow".
```

Real tests. Thursday at 9:30: open, with the message that the café is open now. The date is written year, month, day, then T, then the time: the standard format, which ASP.NET Core understands. Saturday at 5:30: closed. Sunday at noon: closed. And a value that isn’t a date, tomorrow: 400 bad request. Our code never ran: ASP.NET Core couldn’t turn tomorrow into a `DateTime`, and said so: failed to bind parameter. Binding means turning parts of a request into C# values. It’s the subject of Chapter 19.

### contact page: open-now.js

{{code 16/SunnyCafeSite/wwwroot/js/open-now.js 3-18}}

And the browser’s side. The contact page now has an empty paragraph with the id `open-now`, and `role="status"`, and this small script, with fetch, async, and await, from the last chapter. Line 5: fetch `/api/open-now`, with no `at`, so the server uses the current time. Notice the address starts with a slash, and no server name: it goes to the same server that sent the page. Then show the message, and add a class, `open` or `closed`. If anything fails, show nothing, rather than a wrong answer.

### The contact page, asking its own server

{{picture 16-084-0 | Screenshot: the contact page, with the address and the opening hours. Under the heading “Opening hours” it says in bold: “We’re closed right now.” That line came from the server.}}

The real page, served by the C# app. Under opening hours: We’re closed right now. That’s right: I took this screenshot on a Saturday, at 05:39, when the café was closed. I also tested the order form through the server. The live total from Chapter 15 still worked: Total: €3.60. And pressing place order posted the form to `/echo`, which answered with every field: `Drink=tea`, `Size=small`, `Quantity=2`, and so on. HTML, CSS, and JavaScript from the browser chapters, and C# on the server, all working together.

## Guided exercise 3 {: data-t="4184" }

### Guided exercise 3: settings and environments

> **Make the café’s name a setting, and see both environments.**
>
> Add a Cafe section to `appsettings.json`, read it with `app.Configuration`, override it with an environment variable, and trigger an error in each environment.

Exercise three, using the Settings and Errors projects as your guide. Add a Cafe section to `appsettings.json`, with a name, an opening time, and a number of tables. Read them in `Program.cs`, and show them from an endpoint. Then override the name with an environment variable, two underscores between Cafe and Name. Finally, add the divide endpoint, and request it with zero, once in Development, and once in Production, using `--no-launch-profile`. Compare what you see with the real results earlier in this chapter.

### The results to compare with

```text
$ dotnet run  →  /
Sunny Café opens at 08:00 and has 12 tables.
$ Cafe__Name="Rainy Café"  →  /
Rainy Café opens at 08:00 and has 12 tables.
$ --no-launch-profile, ASPNETCORE_ENVIRONMENT=Production  →  /environment
Environment: Production
$ Development  →  /divide/10/0
HTTP/1.1 500 Internal Server Error   (developer exception page)
$ Production  →  /divide/10/0
HTTP/1.1 500 Internal Server Error   (empty body)
```

Here are the real results, in one place, to compare with yours. The name and opening time from the file. The name replaced by the environment variable. Production, once the launch profile is switched off. And the divide by zero: 500 in both environments, but with the full developer page in Development, and an empty body in Production. If your results match, you understand settings and environments well enough for everything that follows.
