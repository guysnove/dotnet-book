---
chapter: 27
---

# Practice for chapter 27

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

A web page can’t run a real server. So two of the boxes have a tiny copy of ASP.NET Core. `Server.Headers(…)` shows the headers of an answer, like `curl -D -`. HTTPS, user secrets and the attacks on a real browser still need your own computer.

All results quoted here were produced by the code in `code/27/` on Sunday 08 November 2026 with .NET SDK 10.0.114.
Only run these attacks against your own apps on your own computer.

## Guided exercise 1 — read your own headers
1. Run TaskFlow; `curl -s -D - -o /dev/null localhost:5135/` → Content-Security-Policy, X-Content-Type-Options, Referrer-Policy, Permissions-Policy.
2. Browser: F12 → Network → reload → first request → Response Headers: the same four.
3. Open `/account/register`, F12 → Console: "Applying inline style violates … 'style-src 'self''" (from the validation summary's `<li style="display:none">`).
4. Try `Content-Security-Policy-Report-Only` as the header name in `SecurityHeadersMiddleware`; look at the console again (the lessons don’t show the result, so discover it), then change it back.

{{exercise safe-headers}}

## Guided exercise 2 — injection, by hand (SecurityLab)
1. `dotnet run -- search` → 1 row, 2 rows, then 4 rows (Ben's too).
2. `dotnet run -- params` → 1 row, then 0 rows.
3. Write your own term in `Search()`, e.g. `' OR Owner = 'ben' --`; predict the SQL first.
4. Fix `Search()` with a parameter, like `SearchSafely()`.

{{exercise safe-query}}

## Guided exercise 3 — the case study yourself
1. `cd code/27/CaseStoredXss`; start with `Security__Headers=false dotnet run` (PowerShell: `$env:Security__Headers="false"; dotnet run`).
2. Register Ana first (admin), then Ben in a private window with this name (60 characters):
```
<img src=x onerror="document.body.innerHTML='Ben was here'">
```
3. As Ana, open `/admin/users` → "Ben was here".
4. Restart without the variable; open the page again with F12 → Console: page intact, "Executing inline event handler violates … The action has been blocked."

{{exercise safe-comment}}

## Independent exercise A — a friendly 429 page
When the rate limiter refuses a page request, show "Too many attempts" and what to do, instead of "Something went wrong".

## Independent exercise B — Retry-After
Add a `Retry-After` header (seconds) to every 429. Hint: `options.OnRejected`, `context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan …)`.

Solutions: `code/27/Solutions/TaskFlowPractice`, and the answers at the end of this page.

{{exercise slow-down}}

## Bonus — review an app of your own (with permission)
- Search for `FromSqlRaw`, `ExecuteSqlRaw`, `"SELECT" +`.
- Search views and .js files for `Html.Raw` and `innerHTML`.
- `curl -D -` a few pages for headers.
- Search settings files for `Password=`, `ApiKey`.
- Send 10 quick wrong sign-ins with curl: is there a limit?

## Answers

All outputs are real, captured from `code/27/Solutions/TaskFlowPractice` (port 5491).

<details class="answer" markdown="1"><summary>A. Views/Home/Status.cshtml</summary>

```cshtml
@{
    int code = (int)ViewData["Code"]!;
    ViewData["Title"] = code switch { 404 => "Page not found", 429 => "Too many attempts", _ => "Something went wrong" };
}

@if (code == 429)
{
    @* Independent exercise A (Chapter 27): a clear message when the rate limiter says no. *@
    <h1>Too many attempts</h1>
    <p>You've tried this too often in a short time. Please wait a minute, then try again.</p>
}
else if (code == 404)
{
    <h1>Page not found</h1>
    <p>Sorry, there's nothing at this address. It may have moved, or there may be a typo.</p>
}
else
{
    <h1>Something went wrong</h1>
    <p>The server answered with status code @code.</p>
}

<p>
    <a asp-controller="Tasks" asp-action="Index">Go to my tasks</a> or
    <a asp-controller="Home" asp-action="Index">the home page</a>.
</p>

```
In the browser, signing in while limited shows:
```
Too many attempts

You've tried this too often in a short time. Please wait a minute, then try again.

Go to my tasks or the home page.
```

</details>

<details class="answer" markdown="1"><summary>B. Program.cs — OnRejected</summary>

```csharp
    // Independent exercise B (Chapter 27): tell the client how long to wait, in seconds.
    options.OnRejected = (context, cancellationToken) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        }
        return ValueTask.CompletedTask;
    };
```
Tested: five sign-in POSTs after Ana registered → 400 400 400 400 429; then:
```
HTTP/1.1 429 Too Many Requests
Content-Type: text/html; charset=utf-8
Retry-After: 60
```

API: first 429 on request 20, `Retry-After: 10`.
Note: in this test both values equalled the full window length (60 s, 10 s), not the time remaining.

</details>

<details class="answer" markdown="1"><summary>Reference outputs from the chapter</summary>

#### SecurityLab
`dotnet run -- search`
```
SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%report%'
     1 row(s)
     ana: Write report

SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' OR '1'='1%'
     2 row(s)
     ana: Write report
     ana: Call supplier

SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' OR 1=1 --%'
     4 row(s)
     ana: Write report
     ana: Call supplier
     ben: Salary review: Carl
     ben: Fix bike
```
`dotnet run -- drop`
```
SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%x'; DROP TABLE Tasks; --%'
     0 row(s)

Tasks table still there? False
```
`dotnet run -- params`
```
SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' || $term || '%'      $term = report
     1 row(s)
     ana: Write report

SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' || $term || '%'      $term = ' OR 1=1 --
     0 row(s)
```
`dotnet run -- ef-raw`
```
SELECT * FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' OR 1=1 --%'

     4 row(s)
     ana: Write report
     ana: Call supplier
     ben: Salary review: Carl
     ben: Fix bike
```
`dotnet run -- ef-sql`
```
.param set p0 ''' OR 1=1 --'

SELECT * FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' || @p0 || '%'

     0 row(s)
```
`dotnet run -- encode`
```
Raw:     <img src=x onerror="alert('hi')">
Encoded: &lt;img src=x onerror=&quot;alert(&#x27;hi&#x27;)&quot;&gt;
```

#### TaskFlow rate limits
- six sign-in POSTs (after two registrations): 400 400 400 429 429 429
- 25 API GETs: [200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 429, 429, 429, 429, 429, 429, 429]; after 10.5 s: 200

#### HSTS (Production, no launch profile)
```
HTTP/2 200 
content-type: text/html; charset=utf-8
server: Kestrel
strict-transport-security: max-age=2592000
content-security-policy: default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'
x-content-type-options: nosniff
referrer-policy: strict-origin-when-cross-origin
permissions-policy: camera=(), microphone=(), geolocation=()
```

#### Case study database
```
+----+--------------------------------------------------------------+-----------------+
| Id |                         DisplayName                          |      Email      |
+----+--------------------------------------------------------------+-----------------+
| 1  | Ana                                                          | ana@example.com |
| 2  | <img src=x onerror="document.body.innerHTML='Ben was here'"> | ben@example.com |
+----+--------------------------------------------------------------+-----------------+
```

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/27).
