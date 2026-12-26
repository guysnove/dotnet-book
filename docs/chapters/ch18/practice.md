---
chapter: 18
---

# Practice for chapter 18

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

These are web apps, and a web page can’t run a real server. So each box has one more file: a tiny copy of ASP.NET Core. Your code is the same as in a real project. `Server.Get(…)` sends a request to your app, like curl does. Pictures, `.cshtml` views and real addresses still need your own computer.

## Before you start
- Start from your Chapter 17 TaskFlow (or copy `chapters/ch17/code/TaskFlow`).
- Use two terminals: one for `dotnet run`, one for `curl -i` and the crawler.
- After every change: Ctrl+C, then `dotnet run` again.
- Projects in this chapter's `code` folder: `TaskFlow` (finished), `RoutingLab` (playground), `LinkCrawler`, `CaseLinks` (case study), `OrderBug` (middleware-order experiment), `Solutions/TaskFlowPractice`.

## Warm-up — RoutingLab
Run RoutingLab and predict each result **before** you send it. Then check with curl.

| Request | Your prediction | Real result |
|---|---|---|
| GET /blog/2026/11/opening-day | | 200 OK |
| GET /blog/2026/13/opening-day | | 404 Not Found |
| GET /c/int/4.5 | | 404 Not Found |
| GET /c/alpha/Ana3 | | 404 Not Found |
| GET /c/code/TEAS | | 404 Not Found |
| GET /c/default | | 200 OK — body `default: hello` |
| GET /c/docs/guide/routing/intro | | 200 OK — body `docs: guide/routing/intro` |
| GET /items/special | | 200 OK — the fixed word wins |
| GET /lab/same | | 500 Internal Server Error — AmbiguousMatchException |

{{ask ch18-lab}}

## Guided exercise 1 — TaskFlow's new addresses
1. Add `[Route("tasks")]` to `TasksController`.
2. Add `[HttpGet("")]` to Index, `[HttpGet("{id:int:min(1)}", Name = "TaskDetails")]` to Details, `[HttpGet("new")]` / `[HttpPost("new")]` to the two Create actions, `[HttpPost("{id:int:min(1)}/done")]` to Done.
3. Don't change any view. Run, view the page source, and check the links.
4. Optional: add `/debug/routes` inside `if (app.Environment.IsDevelopment())`.

| Request | Expected |
|---|---|
| GET /tasks and /Tasks | 200 OK |
| GET /tasks/1 | 200 OK |
| GET /tasks/0, /tasks/abc | 404 Not Found |
| GET /tasks/new | 200 OK |
| GET /Tasks/Index | 404 Not Found (attribute routes replace the conventional route) |

{{exercise new-addresses}}

## Guided exercise 2 — filters, logging and a friendly 404
1. `Index(string? show, string? sort)`: `show == "open"` keeps unfinished tasks; `sort` is `priority`, `title`, or anything else (due date). Put the active choices in `ViewData["Show"]` and `ViewData["Sort"]`.
2. In the view, a `<nav aria-label="Filter and sort">` with five tag-helper links using `asp-route-show` and `asp-route-sort`, and `aria-current="@(… ? "true" : null)"`.
3. In Program.cs, the logging middleware (`app.Use(async (context, next) => …)` with a `Stopwatch`).
4. `app.UseStatusCodePagesWithReExecute("/status/{0}");`, a `[Route("status/{code:int}")]` action in HomeController, and `Views/Home/Status.cshtml`.

| Test | Expected |
|---|---|
| Click "still to do", then "priority" | address `/tasks?show=open&sort=priority` |
| Open that address in a new tab | the same view |
| GET /tasks/99, /tasks/abc, /nothing/here | 404, with the friendly "Page not found" page |
| Console | one line per request, e.g. `GET /tasks -> 200 in … ms` |

{{exercise filter-sort}}

## Guided exercise 3 — old addresses and the crawler
1. Add `OldLinksController` with `[HttpGet("Tasks/Details/{id:int}")]` → `RedirectToRoutePermanent("TaskDetails", new { id })` and `[HttpGet("Tasks/Create")]` → `RedirectToActionPermanent("Create", "Tasks")`.
2. `curl -i` both: expect `301 Moved Permanently (Location: /tasks/1)` and `301 Moved Permanently (Location: /tasks/new)`.
3. `dotnet new console -n LinkCrawler`, type in the program, then `dotnet run -- http://localhost:<your port>/`. Fix every broken link with a tag helper until it reports `0 broken`.

## Independent practice A — tasks by priority (solution: `Solutions/TaskFlowPractice`)
`GET /tasks/priority/{level}` where level must be high, medium or low (a `regex(...)` constraint). Show only those tasks with the Index view and a heading such as "2 high priority tasks". Anything else → 404.

{{exercise priority-page}}

## Independent practice B — search (same solution project)
`GET /tasks/search?q=…` lists tasks whose title contains `q` (ignoring case). Empty or missing `q` → redirect to `/tasks`. Add a small `method="get"` search form to the list.

{{exercise search-page}}

## Stretch goals (not built or tested for this chapter)
- Make the "all" link include `show=all` too (or remove `show=all` everywhere), so each view has one address.
- Make the crawler print how long each page took.
- Add `Tasks/Index` to OldLinksController.

## Answers

Complete projects are in this chapter's `code` folder; every result below comes from running them.

<details class="answer" markdown="1"><summary>Guided exercises 1–3 (project: TaskFlow)</summary>

`Controllers/TasksController.cs`:
```csharp
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.Controllers;

// Attribute routing: every address of this controller starts with /tasks.
[Route("tasks")]
public class TasksController : Controller
{
    private readonly TaskRepository _repository;

    public TasksController(TaskRepository repository)
    {
        _repository = repository;
    }

    // GET /tasks            all tasks
    // GET /tasks?show=open  only unfinished tasks
    // GET /tasks?sort=priority
    [HttpGet("")]
    public IActionResult Index(string? show, string? sort)
    {
        var tasks = _repository.GetAll();

        if (show == "open")
        {
            tasks = tasks.Where(t => !t.Done).ToList();
        }

        if (sort == "priority")
        {
            tasks = tasks.OrderBy(t => t.Done)
                         .ThenBy(t => PriorityRank(t.Priority))
                         .ToList();
        }
        else if (sort == "title")
        {
            tasks = tasks.OrderBy(t => t.Done).ThenBy(t => t.Title).ToList();
        }
        // anything else: the repository's order (by due date)

        ViewData["Show"] = show == "open" ? "open" : "all";
        ViewData["Sort"] = sort is "priority" or "title" ? sort : "due";
        return View(tasks);
    }

    // GET /tasks/3
    [HttpGet("{id:int:min(1)}", Name = "TaskDetails")]
    public IActionResult Details(int id)
    {
        var task = _repository.Find(id);
        if (task is null)
        {
            return NotFound();
        }
        return View(task);
    }

    // GET /tasks/new  shows the empty form
    [HttpGet("new")]
    public IActionResult Create()
    {
        return View();
    }

    // POST /tasks/new  receives the form
    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(string? title, string priority, DateOnly? due)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            ViewData["Error"] = "Please give the task a title.";
            return View();
        }
        var task = _repository.Add(title.Trim(), priority, due);
        TempData["Message"] = $"Added \"{task.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    // POST /tasks/3/done  marks a task as done
    [HttpPost("{id:int:min(1)}/done")]
    [ValidateAntiForgeryToken]
    public IActionResult Done(int id)
    {
        if (!_repository.MarkDone(id))
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }

    // High first, then Medium, then Low.
    private static int PriorityRank(string priority) => priority switch
    {
        "High" => 0,
        "Medium" => 1,
        _ => 2,
    };
}
```
`Controllers/OldLinksController.cs`:
```csharp
using Microsoft.AspNetCore.Mvc;

namespace TaskFlow.Controllers;

// Chapter 17's addresses, kept working for old bookmarks and links.
// Each one sends a permanent redirect (301) to the new address.
public class OldLinksController : Controller
{
    [HttpGet("Tasks/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        return RedirectToRoutePermanent("TaskDetails", new { id });
    }

    [HttpGet("Tasks/Create")]
    public IActionResult Create()
    {
        return RedirectToActionPermanent("Create", "Tasks");
    }
}
```
`Program.cs`:
```csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Controllers;
using TaskFlow.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// One TaskRepository for the whole app, shared by every request.
builder.Services.AddSingleton<TaskRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Log every request: method, path, status code and the time it took.
app.Use(async (context, next) =>
{
    var timer = Stopwatch.StartNew();
    await next(context);
    app.Logger.LogInformation("{Method} {Path}{Query} -> {Status} in {Ms} ms",
        context.Request.Method, context.Request.Path, context.Request.QueryString,
        context.Response.StatusCode, timer.ElapsedMilliseconds);
});

// Error status codes without a body (like NotFound()) get a friendly page.
app.UseStatusCodePagesWithReExecute("/status/{0}");

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Development only: list the routes of every controller action.
if (app.Environment.IsDevelopment())
{
    app.MapGet("/debug/routes", (EndpointDataSource source) =>
        string.Join("\n", source.Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null)
            .Select(e => e.RoutePattern.RawText)
            .Distinct()
            .Order()));
}

app.Run();
```
The Status action (in `HomeController`):
```csharp
    [Route("status/{code:int}")]
    public IActionResult Status(int code)
    {
        ViewData["Code"] = code;
        return View();
    }
```
`Views/Home/Status.cshtml`:
```cshtml
@{
    int code = (int)ViewData["Code"]!;
    ViewData["Title"] = code == 404 ? "Page not found" : "Something went wrong";
}

@if (code == 404)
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
The filter links in `Views/Tasks/Index.cshtml`:
```cshtml
<nav aria-label="Filter and sort" class="small mb-2">
    Show:
    <a asp-action="Index" asp-route-sort="@sort"
       aria-current="@(show == "all" ? "true" : null)">all</a> ·
    <a asp-action="Index" asp-route-show="open" asp-route-sort="@sort"
       aria-current="@(show == "open" ? "true" : null)">still to do</a>
    <span class="mx-2">|</span>
    Sort by:
    <a asp-action="Index" asp-route-show="@show" asp-route-sort="due"
       aria-current="@(sort == "due" ? "true" : null)">due date</a> ·
    <a asp-action="Index" asp-route-show="@show" asp-route-sort="priority"
       aria-current="@(sort == "priority" ? "true" : null)">priority</a> ·
    <a asp-action="Index" asp-route-show="@show" asp-route-sort="title"
       aria-current="@(sort == "title" ? "true" : null)">title</a>
</nav>
```
`LinkCrawler/Program.cs`:
```csharp
// LinkCrawler: starts at one page, follows every link to another page on the same site,
// and reports the status code of each one. Usage:  dotnet run -- http://localhost:5135/
using System.Text.RegularExpressions;

if (args.Length != 1)
{
    Console.WriteLine("Usage: dotnet run -- <start address>");
    return 1;
}

var start = new Uri(args[0]);
// Don't follow redirects automatically: we want to see them.
using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });

var queue = new Queue<string>();
var foundOn = new Dictionary<string, string>();   // address -> the page that linked to it
queue.Enqueue(start.PathAndQuery);
foundOn[start.PathAndQuery] = "(start)";
int problems = 0;

while (queue.Count > 0)
{
    string path = queue.Dequeue();
    var response = await http.GetAsync(new Uri(start, path));
    int status = (int)response.StatusCode;

    string note = status >= 400 ? $"   <- broken, linked from {foundOn[path]}" : "";
    if (status is >= 300 and < 400)
    {
        note = $"   -> redirects to {response.Headers.Location}";
    }
    Console.WriteLine($"{status}  {path}{note}");

    if (status >= 400) { problems++; continue; }

    var next = new List<string>();
    if (status is >= 300 and < 400 && response.Headers.Location is not null)
    {
        next.Add(response.Headers.Location.ToString());
    }
    else if (response.Content.Headers.ContentType?.MediaType == "text/html")
    {
        string html = await response.Content.ReadAsStringAsync();
        foreach (Match m in Regex.Matches(html, "<a [^>]*href=\"([^\"]+)\""))
        {
            next.Add(System.Net.WebUtility.HtmlDecode(m.Groups[1].Value));
        }
    }

    foreach (string link in next)
    {
        // Only addresses on this site, like "/tasks/3". Skip "#", "mailto:" and other sites.
        if (!link.StartsWith('/') || link.StartsWith("//")) continue;
        if (foundOn.ContainsKey(link)) continue;
        foundOn[link] = path;
        queue.Enqueue(link);
    }
}

Console.WriteLine($"\nChecked {foundOn.Count} addresses, {problems} broken.");
return problems == 0 ? 0 : 2;
```
Results: `/tasks/0` and `/tasks/abc` → 404 with the friendly page; `/Tasks/Details/1` → 301 Moved Permanently (Location: /tasks/1); the crawler on the finished TaskFlow: "Checked 19 addresses, 0 broken." (exit code 0); on CaseLinks: "Checked 19 addresses, 1 broken.".

</details>

<details class="answer" markdown="1"><summary>Independent practice A and B (Solutions/TaskFlowPractice)</summary>

```csharp
    // Practice A. GET /tasks/priority/high  (also medium or low; anything else: 404)
    [HttpGet("priority/{level:regex(^(high|medium|low)$)}")]
    public IActionResult ByPriority(string level)
    {
        var tasks = _repository.GetAll()
                               .Where(t => t.Priority.Equals(level, StringComparison.OrdinalIgnoreCase))
                               .ToList();
        ViewData["Show"] = "all";
        ViewData["Sort"] = "due";
        ViewData["Heading"] = $"{tasks.Count} {level} priority tasks";
        return View("Index", tasks);
    }

    // Practice B. GET /tasks/search?q=report
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return RedirectToAction(nameof(Index));
        }
        var tasks = _repository.GetAll()
                               .Where(t => t.Title.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase))
                               .ToList();
        ViewData["Show"] = "all";
        ViewData["Sort"] = "due";
        ViewData["Heading"] = $"Tasks containing \"{q.Trim()}\"";
        return View("Index", tasks);
    }
```
The search form added to `Views/Tasks/Index.cshtml`:
```cshtml
<form method="get" asp-action="Search" class="mb-2" role="search">
    <label for="q" class="form-label small">Search titles</label>
    <input id="q" name="q" class="form-control form-control-sm d-inline-block w-auto">
    <button type="submit" class="btn btn-outline-secondary btn-sm">Search</button>
</form>
```
Results: /tasks/priority/high 200 OK, /tasks/priority/HIGH 200 OK, /tasks/priority/urgent 404 Not Found, /tasks/search?q=report 200 OK ("Tasks containing "report""), /tasks/search?q= 302 Found (Location: /tasks).

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/18).
