---
chapter: 20
---

# Practice for chapter 20

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

These are web apps, and a web page can’t run a real server. So each box has one more file: a tiny copy of ASP.NET Core. Your code is the same as in a real project. `Server.Get(…)` sends a request to your app, like curl does. Pictures, `.cshtml` views and real addresses still need your own computer.

## Before you start
- Start from your Chapter 19 TaskFlow (or copy `chapters/ch19/code/TaskFlow`). The finished version is `chapters/ch20/code/TaskFlow`.
- Projects in this chapter's `code` folder: `TaskFlow` (finished), `UiLab` (playground, port 5293), `CasePartial` and `CaseNoImport` (broken on purpose), `Solutions/TaskFlowPractice` (independent practice).
- After every change: Ctrl+C, `dotnet run`, and **open every page that uses the piece you changed**. View mistakes only appear when a page is requested.

## Guided exercise 1 — one set of form fields
1. Save the current HTML of the add form: `curl -s http://localhost:<port>/tasks/new > before.html`.
2. Create `Views/Tasks/_TaskFields.cshtml` with `@model TaskInput` and a Razor comment explaining its use.
3. Cut the four field blocks (Title, Priority, Due, Notes) from `Create.cshtml` and paste them, unchanged, into the partial.
4. In `Create.cshtml` **and** `Edit.cshtml`, put `<partial name="_TaskFields" model="Model" />` where the fields were. Keep the form tag, the buttons and `@section Scripts` in the pages.
5. Save the HTML again (`after.html`) and compare (VS Code: right-click → *Select for Compare*, then *Compare with Selected*).

| Check | Expected (real result in the lessons) |
|---|---|
| Compare before/after, ignoring indentation | only the menu and footer differ (the form is identical) |
| Title "ab", JavaScript off | message in the summary and under the field, red border |
| Edit a task | all four fields pre-filled; saving works |

## Guided exercise 2 — a badge, a label and a widget
1. `Views/Shared/_StatusBadge.cshtml` (`@model TaskItem`): grey **Done**, red **Overdue**, or nothing. Use it in the list (`model="task"`) and on the details page (`model="Model"`, plus the words "To do" when the badge is empty).
2. `TagHelpers/PriorityTagHelper.cs`: `<priority value="High" />` → `<span class="priority priority-high">High</span>`.
3. Add `@addTagHelper *, TaskFlow` to `Views/_ViewImports.cshtml`, and the `.priority` CSS rules to `site.css`.
4. `ViewComponents/OverdueSummaryViewComponent.cs` (asks for `TaskRepository`), its view `Views/Shared/Components/OverdueSummary/Default.cshtml` (`@model int`), and `<vc:overdue-summary></vc:overdue-summary>` in `_Layout.cshtml`.

| Check | Expected |
|---|---|
| `/tasks` | coloured priority labels; "Overdue" badge on Write report; menu: "1 overdue task" |
| Click Done on Write report | menu: "No overdue tasks" on every page, including About |
| Remove the `@addTagHelper *, TaskFlow` line | no error; labels and menu link disappear; page source shows `<priority value="High" />` untouched. **Put it back.** |

{{exercise priority-tag}}

## Guided exercise 3 — two tag helpers in UiLab
1. `ExternalLinkTagHelper` with `[HtmlTargetElement("a", Attributes = "external")]`: remove `external`, set `target="_blank"` and `rel="noopener noreferrer"`, append `<span class="visually-hidden"> (opens in a new tab)</span>` with `PostContent` (space **inside** the span).
2. `CardTagHelper` with `ProcessAsync` and `GetChildContentAsync()`; encode the title with `WebUtility.HtmlEncode`.
3. Check in the developer tools (Elements tab): the link has `target` and `rel`, no `external` attribute; the hidden text is inside the link.
4. Try `<card title="<b>bold</b>">`: with `HtmlEncode` you see the characters as text. Remove `HtmlEncode` once to see the difference, then **put it back**.

## Guided exercise 4 — TaskFlow on a phone
1. Add `data-label="Task"`, `"Priority"`, `"Due"` to the first three cells of each row, and the class `task-table` to the table.
2. Add the `@media (max-width: 575.98px)` block to `site.css` (header visually hidden, rows as bordered blocks, cells as flex rows, `content: attr(data-label)`).
3. Chrome or Edge: F12 → device toolbar (Ctrl+Shift+M) → width 390.

| Check | Expected |
|---|---|
| 390 px wide | one card per task, labels in bold, Done button underneath |
| Menu button | the overdue link is inside the folded menu |
| Sideways scrolling | none (the lesson measured a content width of 390 at 390) |
| Wide window | the normal table returns |

{{exercise phone-table}}

## Independent practice A — a count per priority
A view component `TaskCountViewComponent` with `Invoke(string priority)` that shows the number of **unfinished** tasks with that priority, e.g. "2 High". Place it three times above the list: `<vc:task-count priority="High"></vc:task-count>` and so on.

{{exercise task-count}}

## Independent practice B — `<due-date>`
A tag helper `DueDateTagHelper` with a `DateOnly? Value` property. Output: a `<time datetime="yyyy-MM-dd">` element whose text is "today", "tomorrow" or a short date ("Thu 12 Nov"); when there is no date, a `<span>` containing "—". Use it in the Due column of the list.

{{exercise due-date-tag}}

## Challenge (no solution provided)
Give the `_Badge` partial in UiLab a small model class (`BadgeModel` with `Text` and `Colour`) instead of view-data, and only accept the colours `secondary`, `success` and `danger` (anything else → `secondary`).

## Answers

All code below is copied from the projects in this chapter's `code` folder, which were built and run (.NET SDK 10.0.114).

<details class="answer" markdown="1"><summary>Guided exercise 1</summary>

`TaskFlow/Views/Tasks/_TaskFields.cshtml`

```cshtml
@model TaskInput
@* The fields shared by the add and edit forms. Used with: <partial name="_TaskFields" model="Model" /> *@

<div class="mb-3">
    <label asp-for="Title" class="form-label"></label>
    <input asp-for="Title" class="form-control">
    <span asp-validation-for="Title" class="text-danger"></span>
</div>
<div class="mb-3">
    <label asp-for="Priority" class="form-label"></label>
    <select asp-for="Priority" class="form-select">
        <option>High</option>
        <option>Medium</option>
        <option>Low</option>
    </select>
    <span asp-validation-for="Priority" class="text-danger"></span>
</div>
<div class="mb-3">
    <label asp-for="Due" class="form-label"></label>
    <input asp-for="Due" class="form-control">
    <span asp-validation-for="Due" class="text-danger"></span>
</div>
<div class="mb-3">
    <label asp-for="Notes" class="form-label"></label>
    <textarea asp-for="Notes" class="form-control" rows="3"></textarea>
    <span asp-validation-for="Notes" class="text-danger"></span>
</div>
```

`TaskFlow/Views/Tasks/Create.cshtml`

```cshtml
@model TaskInput
@{
    ViewData["Title"] = "Add a task";
}

<h1>Add a task</h1>

<div asp-validation-summary="All" class="alert alert-danger validation-summary"></div>

<form asp-action="Create" method="post" class="task-form" novalidate>
    <partial name="_TaskFields" model="Model" />
    <button type="submit" class="btn btn-primary">Add task</button>
    <a asp-action="Index" class="btn btn-link">Cancel</a>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

`TaskFlow/Views/Tasks/Edit.cshtml`

```cshtml
@model TaskInput
@{
    int id = (int)ViewData["Id"]!;
    ViewData["Title"] = "Edit task";
}

<h1>Edit task</h1>

<div asp-validation-summary="All" class="alert alert-danger validation-summary"></div>

<form asp-action="Edit" asp-route-id="@id" method="post" class="task-form" novalidate>
    <partial name="_TaskFields" model="Model" />
    <button type="submit" class="btn btn-primary">Save</button>
    <a asp-route="TaskDetails" asp-route-id="@id" class="btn btn-link">Cancel</a>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 2</summary>

`TaskFlow/Views/Shared/_StatusBadge.cshtml`

```cshtml
@model TaskItem
@* A small badge for a task's status. Shows nothing for a task that is simply "to do". *@
@{
    var today = DateOnly.FromDateTime(DateTime.Today);
}
@if (Model.Done)
{
    <span class="badge text-bg-secondary">Done</span>
}
else if (Model.IsOverdue(today))
{
    <span class="badge text-bg-danger">Overdue</span>
}
```

`TaskFlow/TagHelpers/PriorityTagHelper.cs`

```csharp
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TaskFlow.TagHelpers;

// <priority value="High" />  becomes  <span class="priority priority-high">High</span>
public class PriorityTagHelper : TagHelper
{
    public string? Value { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        string text = Value ?? "Medium";
        output.TagName = "span";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", $"priority priority-{text.ToLowerInvariant()}");
        output.Content.SetContent(text);
    }
}
```

`TaskFlow/Views/_ViewImports.cshtml`

```cshtml
@using TaskFlow
@using TaskFlow.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, TaskFlow
```

`TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.ViewComponents;

// A small piece of every page, with its own logic: how many tasks are overdue?
public class OverdueSummaryViewComponent : ViewComponent
{
    private readonly TaskRepository _repository;

    public OverdueSummaryViewComponent(TaskRepository repository)
    {
        _repository = repository;
    }

    public IViewComponentResult Invoke()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        int overdue = _repository.GetAll().Count(t => t.IsOverdue(today));
        return View(overdue);   // Views/Shared/Components/OverdueSummary/Default.cshtml
    }
}
```

`TaskFlow/Views/Shared/Components/OverdueSummary/Default.cshtml`

```cshtml
@model int
@if (Model == 0)
{
    <span class="navbar-text small text-success">No overdue tasks</span>
}
else
{
    <a class="navbar-text small text-danger fw-semibold" asp-controller="Tasks" asp-action="Index"
       asp-route-show="open" asp-route-sort="due">@Model overdue @(Model == 1 ? "task" : "tasks")</a>
}
```

In `_Layout.cshtml`, after the menu's `</ul>`: `<vc:overdue-summary></vc:overdue-summary>`

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3 (UiLab)</summary>

`UiLab/TagHelpers/ExternalLinkTagHelper.cs`

```csharp
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace UiLab.TagHelpers;

// Changes an existing element: any <a external> opens in a new tab, safely.
[HtmlTargetElement("a", Attributes = "external")]
public class ExternalLinkTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("external");
        output.Attributes.SetAttribute("target", "_blank");
        output.Attributes.SetAttribute("rel", "noopener noreferrer");
        output.PostContent.AppendHtml("<span class=\"visually-hidden\"> (opens in a new tab)</span>");
    }
}
```

`UiLab/TagHelpers/CardTagHelper.cs`

```csharp
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace UiLab.TagHelpers;

// Wraps whatever is inside it: <card title="…">any HTML</card>
public class CardTagHelper : TagHelper
{
    public string Title { get; set; } = "";

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var inner = await output.GetChildContentAsync();   // the HTML between <card> and </card>
        output.TagName = "section";
        output.Attributes.SetAttribute("class", "card mb-3");
        output.Content.SetHtmlContent(
            $"<div class=\"card-body\"><h2 class=\"card-title h5\">{System.Net.WebUtility.HtmlEncode(Title)}</h2>{inner.GetContent()}</div>");
    }
}
```

`UiLab/Views/Lab/Helpers.cshtml`

```cshtml
@{ ViewData["Title"] = "Tag helpers"; }
<h1>Tag helpers that change or wrap HTML</h1>
<card title="Opening hours">
    <p>Monday to Saturday, 8:00 to 17:00.</p>
    <p>Find us on the <a href="https://www.openstreetmap.org" external>map</a>.</p>
</card>
```

Real HTML produced (read in Chromium):

```html
<section class="card mb-3"><div class="card-body"><h2 class="card-title h5">Opening hours</h2>
    <p>Monday to Saturday, 8:00 to 17:00.</p>
    <p>Find us on the <a href="https://www.openstreetmap.org" target="_blank" rel="noopener noreferrer">map<span class="visually-hidden"> (opens in a new tab)</span></a>.</p>
</div></section>
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 4</summary>

The list view's rows (excerpt):

```cshtml
    <table class="table align-middle task-table">
        <thead>
            <tr><th>Task</th><th>Priority</th><th>Due</th><th><span class="visually-hidden">Actions</span></th></tr>
        </thead>
        <tbody>
            @foreach (var task in Model)
            {
                <tr class="@(task.Done ? "task-done" : "")">
                    <td data-label="Task"><a asp-action="Details" asp-route-id="@task.Id">@task.Title</a></td>
                    <td data-label="Priority"><priority value="@task.Priority" /></td>
                    <td data-label="Due">
                        @(task.Due?.ToString("ddd d MMM") ?? "—")
                        <partial name="_StatusBadge" model="task" />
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
```

`site.css` (the phone part):

```css
/* Chapter 20: on small screens, each task becomes a card instead of a table row */
@media (max-width: 575.98px) {
  .task-table thead {
    position: absolute; width: 1px; height: 1px; overflow: hidden; clip: rect(0 0 0 0);
  }
  .task-table tr {
    display: block;
    border: 1px solid #dee2e6;
    border-radius: 0.5rem;
    margin-bottom: 0.75rem;
    padding: 0.5rem 0.75rem;
  }
  .task-table td {
    display: flex;
    gap: 0.5rem;
    border: none;
    padding: 0.2rem 0;
  }
  .task-table td[data-label]::before {
    content: attr(data-label);
    min-width: 5.5rem;
    font-weight: 600;
    color: #495057;
  }
}
```

</details>

<details class="answer" markdown="1"><summary>Independent practice A</summary>

`Solutions/TaskFlowPractice/ViewComponents/TaskCountViewComponent.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.ViewComponents;

// Practice A: <vc:task-count priority="High"></vc:task-count>  shows "2 High".
public class TaskCountViewComponent : ViewComponent
{
    private readonly TaskRepository _repository;

    public TaskCountViewComponent(TaskRepository repository)
    {
        _repository = repository;
    }

    public IViewComponentResult Invoke(string priority)
    {
        int count = _repository.GetAll().Count(t => !t.Done && t.Priority == priority);
        return Content($"{count} {priority}");
    }
}
```

</details>

<details class="answer" markdown="1"><summary>Independent practice B</summary>

`Solutions/TaskFlowPractice/TagHelpers/DueDateTagHelper.cs`

```csharp
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TaskFlow.TagHelpers;

// Practice B: <due-date value="@task.Due" />  writes "Thu 5 Nov", "today", "tomorrow" or "—".
public class DueDateTagHelper : TagHelper
{
    public DateOnly? Value { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "time";
        output.TagMode = TagMode.StartTagAndEndTag;
        if (Value is not DateOnly due)
        {
            output.TagName = "span";
            output.Content.SetContent("—");
            return;
        }
        var today = DateOnly.FromDateTime(DateTime.Today);
        string text = due == today ? "today"
                    : due == today.AddDays(1) ? "tomorrow"
                    : due.ToString("ddd d MMM");
        output.Attributes.SetAttribute("datetime", due.ToString("yyyy-MM-dd"));
        output.Content.SetContent(text);
    }
}
```

Real result: the list showed "Still to do by priority: 2 High · 1 Medium · 1 Low", and the task due tomorrow showed `<time datetime="2026-11-08">tomorrow</time>` (run on 7 November 2026).

</details>

<details class="answer" markdown="1"><summary>Case study — the badge that broke the list</summary>

The broken line in `CasePartial/Views/Tasks/Index.cshtml` was `<partial name="_StatusBadge" />`. Fix: `<partial name="_StatusBadge" model="task" />`.

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/20).
