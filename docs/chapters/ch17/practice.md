---
chapter: 17
---

# Practice for chapter 17

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

These are web apps, and a web page can’t run a real server. So each box has one more file: a tiny copy of ASP.NET Core. Your code is the same as in a real project. `Server.Get(…)` sends a request to your app, like curl does. Pictures, `.cshtml` views and real addresses still need your own computer.

## Before you start
- Check your tools: `dotnet --version` should start with 10.
- Each project has its own port. After `dotnet run`, read the `Now listening on:` line and use that address.
- After changing **any** `.cs` or `.cshtml` file: stop the app with Ctrl+C, then `dotnet run` again. (This was tested: a running app did not pick up a changed view.)
- Build often: `dotnet build` after every small step, so a mistake is always in the last few lines you wrote.
- The finished projects are in this chapter's `code` folder: `TaskFlow` (guided exercises), `MvcBasics` (the playground), and `Solutions/CafeMvc` and `Solutions/TaskFlowHigh` (independent practice).

## Warm-up — the playground (`MvcBasics`)
1. `dotnet new mvc -n MvcBasics`, then add `Controllers/HelloController.cs` with `Index` (returns `Content`), `Greet(string? name, int? id)` (returns a view with a `Greeting` model), `Menu` (returns `Json`), `Item(int id)` (returns `NotFound()` for a bad id) and `Old` (returns `RedirectToAction("Index")`).
2. Test with curl and fill in the table. The real results from the lesson are in brackets.

| Request | Your status | Real result |
|---|---|---|
| GET /Hello | | (200, text/plain) |
| GET /hello/index | | (200, the same text) |
| GET /Hello/Menu | | (200, application/json, `[{"name":"Coffee",...}]`) |
| GET /Hello/Item/9 | | (404, empty body) |
| GET /Hello/Item/abc | | (404 — from *your* check: `abc` became 0) |
| GET /Hello/Old | | (302, `Location: /Hello`) |
| GET /Hello/Missing | | (500: "The view 'Missing' was not found") |
| GET /Goodbye | | (404) |

## Guided exercise 1 — TaskFlow's menu and About page
1. `dotnet new mvc -n TaskFlow`, `cd TaskFlow`, `dotnet run`. Open the address, look at Home and Privacy, and try a phone-sized window (the menu folds away).
2. In `HomeController`, add `public IActionResult About() { return View(); }`.
3. Create `Views/Home/About.cshtml`: set `ViewData["Title"] = "About";`, add an `<h1>` and a paragraph.
4. In `Views/Shared/_Layout.cshtml`, make the menu: **Home** (`asp-controller="Home" asp-action="Index"`), **My tasks** (`asp-controller="Tasks" asp-action="Index"`), **About** (`asp-controller="Home" asp-action="About"`).
5. Change `Views/Home/Index.cshtml` to a TaskFlow welcome, with a "See my tasks" link.
6. Check: the tab says `About - TaskFlow`; view the page source and find `href="/Home/About"`. ("My tasks" gives 404 until exercise 2 — tag helpers don't check that a controller exists.)

## Guided exercise 2 — the list and details pages
1. `Models/TaskItem.cs`: `Id`, `Title`, `Priority`, `Due` (`DateOnly?`), `Done`, and `IsOverdue(DateOnly today)`.
2. `Services/TaskRepository.cs`: a private `List<TaskItem>`, four sample tasks (due dates relative to today), `GetAll()`, `Find(id)`, `Add(...)`, `MarkDone(id)`.
3. `Program.cs`: `using TaskFlow.Services;` and `builder.Services.AddSingleton<TaskRepository>();`
4. `Controllers/TasksController.cs`: the constructor receives the repository; `Index()` returns `View(_repository.GetAll())`; `Details(int id)` returns `NotFound()` or `View(task)`.
5. `Views/Tasks/Index.cshtml` (`@model List<TaskItem>`) and `Views/Tasks/Details.cshtml` (`@model TaskItem`).
6. Test plan:

| Test | Expected |
|---|---|
| /Tasks | 4 of 4 tasks still to do; "Write report" has an Overdue badge |
| Click a title | /Tasks/Details/1, with priority, due date and status |
| /Tasks/Details/4 | "No due date", "To do" |
| /Tasks/Details/99 | blank page; `curl -i` shows 404 |
| Remove the AddSingleton line, run, open /Tasks | "Unable to resolve service for type ...TaskRepository" (put it back!) |

{{exercise overdue-item}}

{{exercise task-store}}

## Guided exercise 3 — adding tasks, and marking them done
1. Add `[HttpGet] Create()` and `[HttpPost] [ValidateAntiForgeryToken] Create(string? title, string priority, DateOnly? due)`. Blank title → `ViewData["Error"]` and `return View();`. Otherwise add, set `TempData["Message"]`, `return RedirectToAction(nameof(Index));`.
2. `Views/Tasks/Create.cshtml`: `<form asp-action="Create" method="post">` with fields named exactly `title`, `priority`, `due`.
3. Add `[HttpPost] [ValidateAntiForgeryToken] Done(int id)` and a small `<form asp-action="Done" asp-route-id="@task.Id" method="post">` with a Done button in each unfinished row.
4. Show `TempData["Message"]` in a green alert at the top of the list.
5. Test plan:

| Test | Expected |
|---|---|
| Add with a title of spaces | the form again, with "Please give the task a title." |
| Add "Order new cups", Low | back on /Tasks, green "Added ..." message, 5 of 5 |
| Press refresh | still 5 tasks; the message has gone |
| Click Done on "Write report" | 4 of 5; it moves to the bottom, crossed out, no badge |
| Type /Tasks/Done/1 in the address bar | 404 (Done only accepts POST) |
| `curl -i -X POST .../Tasks/Create --data "title=Sneaky&priority=High"` | 400 (no anti-forgery token) |
| Phone-sized window | menu folds away; the form fields are full width |

{{exercise tasks-controller}}

## Independent practice A — Sunny Café's menu in MVC (solution: `Solutions/CafeMvc`)
Create `CafeMvc` with `dotnet new mvc`. Add a `MenuItem` model (Id, Name, Size, Price, Vegetarian), a `MenuController` with `Index` and `Details(int id)`, the two views, and a **Menu** link in the layout. Prices show with two decimals (`ToString("0.00")`). `Details` returns 404 for an unknown id.

## Independent practice B — high-priority tasks (solution: `Solutions/TaskFlowHigh`)
Add `GET /Tasks/High` to TaskFlow. It shows only tasks with priority "High", **reusing the Index view** (`return View("Index", tasks);`). The heading and the tab title should say "High-priority tasks". Add links to switch between all tasks and high-priority only.

{{exercise high-tasks-page}}

## Stretch goals (no solution provided — these were not built or tested for this chapter)
- Show the number of overdue tasks next to "still to do".
- Add a `Delete` action (POST only) with a button on the details page.
- Give the Done action a success message too, using `TempData`.

## Answers

All solutions are complete projects in this chapter's `code` folder. Each one was built and run with .NET SDK 10.0.114; the results quoted below are from those runs (on Saturday 07 November 2026).

<details class="answer" markdown="1"><summary>Guided exercise 1 — menu and About page (project: TaskFlow)</summary>

`Controllers/HomeController.cs` (new action):
```csharp
    // GET /Home/About
    public IActionResult About()
    {
        return View();
    }
```
`Views/Home/About.cshtml`:
```cshtml
@{
    ViewData["Title"] = "About";
}

<h1>About TaskFlow</h1>
<p>TaskFlow is the project we build together in this course.</p>
<p>So far it is an ASP.NET Core MVC application that lists, shows and adds tasks.
   The tasks live in the server's memory, so they disappear when the app stops.</p>
```
The menu in `Views/Shared/_Layout.cshtml`:
```cshtml
                    <ul class="navbar-nav flex-grow-1">
                        <li class="nav-item">
                            <a class="nav-link text-dark"
                               asp-controller="Home" asp-action="Index">Home</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link text-dark"
                               asp-controller="Tasks" asp-action="Index">My tasks</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link text-dark"
                               asp-controller="Home" asp-action="About">About</a>
                        </li>
                    </ul>
```
Result: the About page's tab title was `About - TaskFlow`; the menu's links became `href="/"`, `href="/Tasks"` and `href="/Home/About"`.

</details>

<details class="answer" markdown="1"><summary>Guided exercise 2 — list and details</summary>

`Models/TaskItem.cs`:
```csharp
namespace TaskFlow.Models;

// One task in TaskFlow.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "Medium";   // "High", "Medium" or "Low"
    public DateOnly? Due { get; set; }                  // null means "no due date"
    public bool Done { get; set; }

    // Overdue means: not done yet, and the due date is before today.
    public bool IsOverdue(DateOnly today)
    {
        return !Done && Due is not null && Due < today;
    }
}
```
`Services/TaskRepository.cs`:
```csharp
using TaskFlow.Models;

namespace TaskFlow.Services;

// Keeps TaskFlow's tasks in the server's memory.
// (They are lost when the app stops. A real database arrives in Chapter 23.)
public class TaskRepository
{
    private readonly List<TaskItem> _tasks = new();
    private readonly Lock _lock = new();   // many requests can arrive at once: they take turns

    public TaskRepository()
    {
        // Sample tasks, with due dates relative to today, so the demo always looks the same.
        var today = DateOnly.FromDateTime(DateTime.Today);
        _tasks.Add(new() { Id = 1, Title = "Write report", Priority = "High", Due = today.AddDays(-2) });
        _tasks.Add(new() { Id = 2, Title = "Call supplier", Priority = "High", Due = today.AddDays(1) });
        _tasks.Add(new() { Id = 3, Title = "Renew licence", Priority = "Medium", Due = today.AddDays(5) });
        _tasks.Add(new() { Id = 4, Title = "Plan team lunch", Priority = "Low" });
    }

    // All tasks: unfinished first, then by due date (no date last).
    public List<TaskItem> GetAll()
    {
        lock (_lock)
        {
            return _tasks.OrderBy(t => t.Done)
                         .ThenBy(t => t.Due ?? DateOnly.MaxValue)
                         .ToList();
        }
    }

    // One task, or null if there is no task with that id.
    public TaskItem? Find(int id)
    {
        lock (_lock)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public TaskItem Add(string title, string priority, DateOnly? due)
    {
        lock (_lock)
        {
            int id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
            var task = new TaskItem { Id = id, Title = title, Priority = priority, Due = due };
            _tasks.Add(task);
            return task;
        }
    }

    // Returns false if there is no task with that id.
    public bool MarkDone(int id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
            {
                return false;
            }
            task.Done = true;
            return true;
        }
    }
}
```
`Program.cs` (the lines added to the template):
```csharp
using TaskFlow.Services;
// One TaskRepository for the whole app, shared by every request.
builder.Services.AddSingleton<TaskRepository>();
```
`Controllers/TasksController.cs` (complete, including exercise 3):
```csharp
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.Controllers;

public class TasksController : Controller
{
    private readonly TaskRepository _repository;

    // ASP.NET Core passes in the TaskRepository registered in Program.cs.
    public TasksController(TaskRepository repository)
    {
        _repository = repository;
    }

    // GET /Tasks
    public IActionResult Index()
    {
        var tasks = _repository.GetAll();
        return View(tasks);
    }

    // GET /Tasks/Details/2
    public IActionResult Details(int id)
    {
        var task = _repository.Find(id);
        if (task is null)
        {
            return NotFound();
        }
        return View(task);
    }

    // GET /Tasks/Create  shows the empty form
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST /Tasks/Create  receives the form
    [HttpPost]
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

    // POST /Tasks/Done/2  marks a task as done
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Done(int id)
    {
        if (!_repository.MarkDone(id))
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }
}
```
`Views/Tasks/Index.cshtml`:
```cshtml
@model List<TaskItem>
@{
    ViewData["Title"] = "My tasks";
    var today = DateOnly.FromDateTime(DateTime.Today);
    int left = Model.Count(t => !t.Done);
}

<h1>My tasks</h1>

@if (TempData["Message"] is string message)
{
    <div class="alert alert-success" role="status">@message</div>
}

<p>
    @left of @Model.Count tasks still to do.
    <a asp-action="Create" class="btn btn-primary btn-sm ms-2">Add a task</a>
</p>

@if (Model.Count == 0)
{
    <p>No tasks yet. Add your first one!</p>
}
else
{
    <table class="table align-middle">
        <thead>
            <tr><th>Task</th><th>Priority</th><th>Due</th><th><span class="visually-hidden">Actions</span></th></tr>
        </thead>
        <tbody>
            @foreach (var task in Model)
            {
                <tr class="@(task.Done ? "task-done" : "")">
                    <td><a asp-action="Details" asp-route-id="@task.Id">@task.Title</a></td>
                    <td>@task.Priority</td>
                    <td>
                        @(task.Due?.ToString("ddd d MMM") ?? "—")
                        @if (task.IsOverdue(today))
                        {
                            <span class="badge text-bg-danger">Overdue</span>
                        }
                    </td>
                    <td>
                        @if (!task.Done)
                        {
                            <form asp-action="Done" asp-route-id="@task.Id" method="post">
                                <button type="submit" class="btn btn-outline-success btn-sm">Done</button>
                            </form>
                        }
                    </td>
                </tr>
            }
        </tbody>
    </table>
}
```
`Views/Tasks/Details.cshtml`:
```cshtml
@model TaskItem
@{
    ViewData["Title"] = Model.Title;
    var today = DateOnly.FromDateTime(DateTime.Today);
}

<h1>@Model.Title</h1>

<dl class="row">
    <dt class="col-sm-2">Priority</dt>
    <dd class="col-sm-10">@Model.Priority</dd>

    <dt class="col-sm-2">Due</dt>
    <dd class="col-sm-10">@(Model.Due?.ToString("dddd d MMMM yyyy") ?? "No due date")</dd>

    <dt class="col-sm-2">Status</dt>
    <dd class="col-sm-10">
        @if (Model.Done)
        {
            <span>Done</span>
        }
        else if (Model.IsOverdue(today))
        {
            <span class="badge text-bg-danger">Overdue</span>
        }
        else
        {
            <span>To do</span>
        }
    </dd>
</dl>

<a asp-action="Index">Back to my tasks</a>
```
Results: `/Tasks` showed "4 of 4 tasks still to do."; `/Tasks/Details/1` showed due "Thursday 5 November 2026" and an Overdue badge; `/Tasks/Details/4` showed "No due date" and "To do"; `/Tasks/Details/99` returned `404` with an empty body.

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3 — adding and marking done</summary>

`Views/Tasks/Create.cshtml`:
```cshtml
@{
    ViewData["Title"] = "Add a task";
}

<h1>Add a task</h1>

@if (ViewData["Error"] is string error)
{
    <div class="alert alert-danger" role="alert">@error</div>
}

<form asp-action="Create" method="post" class="task-form">
    <div class="mb-3">
        <label for="title" class="form-label">Title</label>
        <input type="text" id="title" name="title" class="form-control" maxlength="80">
    </div>
    <div class="mb-3">
        <label for="priority" class="form-label">Priority</label>
        <select id="priority" name="priority" class="form-select">
            <option>High</option>
            <option selected>Medium</option>
            <option>Low</option>
        </select>
    </div>
    <div class="mb-3">
        <label for="due" class="form-label">Due date (optional)</label>
        <input type="date" id="due" name="due" class="form-control">
    </div>
    <button type="submit" class="btn btn-primary">Add task</button>
    <a asp-action="Index" class="btn btn-link">Cancel</a>
</form>
```
Results:

- A title of three spaces: the form came back with "Please give the task a title."
- "Order new cups": `POST /Tasks/Create` → `302`, then `GET /Tasks` → `200`; the list said "5 of 5 tasks still to do." with the green message. After refresh: "5 of 5 tasks still to do.", and the message had gone.
- Done on "Write report": `POST /Tasks/Done/1` → `302`, then "4 of 5 tasks still to do.".
- `GET /Tasks/Done/1` → `404`. A POST to `/Tasks/Create` without the token → `400`.

</details>

<details class="answer" markdown="1"><summary>Independent practice A — Solutions/CafeMvc</summary>

`Models/MenuItem.cs`:
```csharp
namespace CafeMvc.Models;

public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Size { get; set; } = "";
    public decimal Price { get; set; }
    public bool Vegetarian { get; set; }
}
```
`Controllers/MenuController.cs`:
```csharp
using Microsoft.AspNetCore.Mvc;
using CafeMvc.Models;

namespace CafeMvc.Controllers;

public class MenuController : Controller
{
    // The same items as Sunny Café's menu page. (Static: one list for the whole app.)
    private static readonly List<MenuItem> Items =
    [
        new() { Id = 1, Name = "Coffee", Size = "250 ml", Price = 2.20m, Vegetarian = true },
        new() { Id = 2, Name = "Tea", Size = "300 ml", Price = 1.80m, Vegetarian = true },
        new() { Id = 3, Name = "Cake", Size = "one slice", Price = 3.75m, Vegetarian = true },
        new() { Id = 4, Name = "Ham sandwich", Size = "one round", Price = 4.50m, Vegetarian = false },
    ];

    // GET /Menu
    public IActionResult Index()
    {
        return View(Items);
    }

    // GET /Menu/Details/3
    public IActionResult Details(int id)
    {
        var item = Items.FirstOrDefault(i => i.Id == id);
        if (item is null)
        {
            return NotFound();
        }
        return View(item);
    }
}
```
`Views/Menu/Index.cshtml`:
```cshtml
@model List<MenuItem>
@{
    ViewData["Title"] = "Menu";
}

<h1>Menu</h1>
<table class="table">
    <thead><tr><th>Item</th><th>Size</th><th>Price</th></tr></thead>
    <tbody>
        @foreach (var item in Model)
        {
            <tr>
                <td>
                    <a asp-action="Details" asp-route-id="@item.Id">@item.Name</a>
                    @if (item.Vegetarian)
                    {
                        <span title="vegetarian">(V)</span>
                    }
                </td>
                <td>@item.Size</td>
                <td>€@item.Price.ToString("0.00")</td>
            </tr>
        }
    </tbody>
</table>
<p>(V) means vegetarian.</p>
```
`Views/Menu/Details.cshtml`:
```cshtml
@model MenuItem
@{
    ViewData["Title"] = Model.Name;
}

<h1>@Model.Name</h1>
<p>@Model.Size, €@Model.Price.ToString("0.00")</p>
<p>@(Model.Vegetarian ? "Vegetarian." : "Not vegetarian.")</p>
<a asp-action="Index">Back to the menu</a>
```
Results: `/Menu/Details/3` showed "one slice, €3.75"; `/Menu/Details/9` returned `404`.

</details>

<details class="answer" markdown="1"><summary>Independent practice B — Solutions/TaskFlowHigh</summary>

The new action in `TasksController`:
```csharp
    // GET /Tasks/High  only the high-priority tasks, shown with the same Index view
    public IActionResult High()
    {
        var tasks = _repository.GetAll()
                               .Where(t => t.Priority == "High")
                               .ToList();
        ViewData["Heading"] = "High-priority tasks";
        return View("Index", tasks);
    }
```
The start of `Views/Tasks/Index.cshtml`, changed to use the heading:
```cshtml
@model List<TaskItem>
@{
    string heading = ViewData["Heading"] as string ?? "My tasks";
    ViewData["Title"] = heading;
    var today = DateOnly.FromDateTime(DateTime.Today);
    int left = Model.Count(t => !t.Done);
}

<h1>@heading</h1>
<p><a asp-action="Index">All tasks</a> · <a asp-action="High">High priority only</a></p>

@if (TempData["Message"] is string message)
```
Result: `/Tasks/High` showed "High-priority tasks" and "2 of 2 tasks still to do.", with only "Write report" and "Call supplier"; the tab title was `High-priority tasks - TaskFlow`.

</details>

<details class="answer" markdown="1"><summary>Case study — the vanishing task (CaseScoped and CaseFixed)</summary>

The only difference is one line in `Program.cs`:
```csharp
builder.Services.AddScoped<TaskRepository>();     // CaseScoped: the bug
builder.Services.AddSingleton<TaskRepository>();  // CaseFixed: the fix
```
With `AddScoped`, the log showed 7 repositories for one short test, and the list stayed at "4 of 4 tasks still to do." after adding. With `AddSingleton`, the log showed 1 repository, and the list went to "5 of 5 tasks still to do.".

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/17).
