---
chapter: 19
---

# Practice for chapter 19

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

These are web apps, and a web page can’t run a real server. So each box has one more file: a tiny copy of ASP.NET Core. Your code is the same as in a real project. `Server.Get(…)` sends a request to your app, like curl does. Pictures, `.cshtml` views and real addresses still need your own computer.

## Before you start
- Start from your Chapter 18 TaskFlow (or copy `chapters/ch18/code/TaskFlow`).
- Chrome: Network tab (see what a form sends, under Payload), and Ctrl+Shift+P → "Disable JavaScript".
- After every change: Ctrl+C, `dotnet run`, and **view the page source** of the form.
- Projects in this chapter's `code` folder: `FormsLab` (playground and practice A), `TaskFlow` (finished), `CaseOverpost`, `CaseHalfFixed` (case study), `Solutions/TaskFlowPractice` (practice B).

## Guided exercise 1 — FormsLab's order form
1. `dotnet new mvc -n FormsLab`; add `Models/Order.cs` with `[Required]`, `[StringLength]`, `[EmailAddress]`, `[AllowedValues]`, `[Range]` and `[Display]`.
2. `OrderController`: `GET /order` returns `View(new Order())`; `POST /order` takes `Order order`, returns `View(order)` when `!ModelState.IsValid`, else TempData + redirect to `/order/thanks`.
3. The view with `asp-for`, `asp-validation-for`, a summary, and `@section Scripts { <partial name="_ValidationScriptsPartial" /> }`.
4. Checks:

| Test | Expected (real result) |
|---|---|
| Empty form, JavaScript on | messages instantly; **no POST** in the Network tab |
| Empty form, JavaScript off | one POST; the same messages |
| Name "Ben", Quantity 0, JavaScript off | "You can order between 1 and 10."; "Ben" still in the box |
| A valid order | `/order/thanks`: "We received your order: 2 × large tea (oat milk, cinnamon), to take away, for Ana." |
| View source | `data-val-*` attributes; `<input name="Takeaway" type="hidden" value="false">` at the end |

5. Add `BindController` (`POST /bind`) and send the curl tests: a good order, `Quantity=abc&Drink=beer&Email=nope`, and an empty body. Compare with the lesson.

{{exercise order-rules}}

## Guided exercise 2 — TaskFlow's add-task form
1. `Models/TaskInput.cs` (Title 3–80, Priority High/Medium/Low, `DateOnly? Due` **with `[DataType(DataType.Date)]`**, Notes ≤ 500). Add `string? Notes` to `TaskItem`.
2. `TaskRepository.Add(TaskInput input)`.
3. `Create()` returns `View(new TaskInput())`; `Create(TaskInput input)` adds `ModelState.AddModelError(nameof(input.Due), "A new task can't be due in the past.")` for past dates, then `if (!ModelState.IsValid) return View(input);`.
4. Rewrite `Views/Tasks/Create.cshtml` with `asp-for`, a summary (`All`), and the scripts section. Add the three CSS rules (`.field-validation-error`, `.input-validation-error`, `.validation-summary-valid`).
5. Checks: empty title; "ab"; a past date (values refilled); two spaces with JavaScript off; the Due input's HTML before and after `[DataType]`.

{{exercise add-task-form}}

## Guided exercise 3 — editing tasks
1. `TaskRepository.Update(int id, TaskInput input)`: copy the four fields, return false if not found.
2. `GET /tasks/{id:int:min(1)}/edit` → `View(TaskInput.From(task))`; `POST` with **`[FromRoute] int id`** and `TaskInput input`.
3. `Views/Tasks/Edit.cshtml`; show `TempData["Message"]`, Notes and an Edit button on the details page.
4. Checks: edit every field; empty title (JS on and off); `/tasks/99/edit` → 404; **attack**: in the console, add hidden inputs `Done=true` and `Id=2` to the edit form of task 1 and save → only task 1 changes.

{{exercise safe-edit}}

## Independent practice A — Sunny Café's contact form (solution: FormsLab `/contact`)
Name (required), Email (required, email), Topic (required, from a list), Message (10–1000 characters), and a "You may reply to me by email" checkbox that must be ticked. Test with JavaScript on **and** off.

## Independent practice B — no shouting (solution: `Solutions/TaskFlowPractice`)
Write `NoShoutingAttribute : ValidationAttribute` that refuses a value with letters but no small letters. Put `[NoShouting]` on `TaskInput.Title`. "CALL SUPPLIER NOW" → refused; "Call supplier about the NEW cups" → accepted.

{{exercise no-shouting}}

## Stretch goals (not built or tested for this chapter)
- A "characters left" counter for Notes.
- Refuse due dates more than a year away.
- Several contact topics with checkboxes bound to `List<string>`.
- A client-side adapter for `[NoShouting]`.

## Answers

All projects are in this chapter's `code` folder; results quoted are from real runs.

<details class="answer" markdown="1"><summary>Guided exercise 1 — FormsLab</summary>

`Models/Order.cs`:
```csharp
using System.ComponentModel.DataAnnotations;

namespace FormsLab.Models;

// Sunny Café's order form, as a model with validation rules.
public class Order : IValidatableObject
{
    [Required(ErrorMessage = "Please tell us your name.")]
    [StringLength(40, ErrorMessage = "Names can be at most 40 characters.")]
    [Display(Name = "Your name")]
    public string? Name { get; set; }

    [EmailAddress(ErrorMessage = "That doesn't look like an email address.")]
    [Display(Name = "Email (optional)")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Please choose a drink.")]
    [AllowedValues("coffee", "tea", "chocolate", ErrorMessage = "Please choose a drink from the list.")]
    public string? Drink { get; set; }

    [Required(ErrorMessage = "Please choose a size.")]
    public string? Size { get; set; }

    [Range(1, 10, ErrorMessage = "You can order between 1 and 10.")]
    public int Quantity { get; set; } = 1;

    // Several checkboxes with the same name arrive as a list.
    public List<string> Extras { get; set; } = new();

    [Display(Name = "Take away")]
    public bool Takeaway { get; set; }

    [Display(Name = "Notes for the barista")]
    [StringLength(200, ErrorMessage = "Notes can be at most 200 characters.")]
    public string? Notes { get; set; }

    // A rule that involves two fields at once: checked after the attributes pass.
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Drink == "chocolate" && Extras.Contains("extra shot"))
        {
            yield return new ValidationResult("Hot chocolate doesn't come with an extra shot.",
                                              [nameof(Extras)]);
        }
    }
}
```
`Controllers/OrderController.cs`:
```csharp
using Microsoft.AspNetCore.Mvc;
using FormsLab.Models;

namespace FormsLab.Controllers;

[Route("order")]
public class OrderController : Controller
{
    // GET /order  the empty form
    [HttpGet("")]
    public IActionResult Create()
    {
        return View(new Order());
    }

    // POST /order  model binding fills one Order from the form's fields
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Order order)
    {
        if (!ModelState.IsValid)
        {
            return View(order);   // show the form again, with the values and the messages
        }
        string extras = order.Extras.Count == 0 ? "no extras" : string.Join(", ", order.Extras);
        TempData["Summary"] = $"{order.Quantity} × {order.Size} {order.Drink} ({extras}), " +
                              $"{(order.Takeaway ? "to take away" : "to drink here")}, for {order.Name}.";
        return RedirectToAction(nameof(Thanks));
    }

    // GET /order/thanks
    [HttpGet("thanks")]
    public IActionResult Thanks()
    {
        return View();
    }
}
```
`Views/Order/Create.cshtml`:
```cshtml
@model Order
@{
    ViewData["Title"] = "Order";
    string[] drinks = ["coffee", "tea", "chocolate"];
    string[] sizes = ["small", "medium", "large"];
    string[] extras = ["oat milk", "extra shot", "cinnamon"];
}

<h1>Order a drink</h1>

<div asp-validation-summary="ModelOnly" class="text-danger"></div>

<form asp-action="Create" method="post" class="order-form">
    <div class="mb-3">
        <label asp-for="Name" class="form-label"></label>
        <input asp-for="Name" class="form-control">
        <span asp-validation-for="Name" class="text-danger"></span>
    </div>
    <div class="mb-3">
        <label asp-for="Email" class="form-label"></label>
        <input asp-for="Email" class="form-control">
        <span asp-validation-for="Email" class="text-danger"></span>
    </div>
    <div class="mb-3">
        <label asp-for="Drink" class="form-label"></label>
        <select asp-for="Drink" asp-items="@(new SelectList(drinks))" class="form-select">
            <option value="">Choose…</option>
        </select>
        <span asp-validation-for="Drink" class="text-danger"></span>
    </div>
    <fieldset class="mb-3">
        <legend class="form-label fs-6">Size</legend>
        @foreach (var size in sizes)
        {
            <div class="form-check form-check-inline">
                <input type="radio" asp-for="Size" value="@size" id="size-@size" class="form-check-input">
                <label for="size-@size" class="form-check-label">@size</label>
            </div>
        }
        <span asp-validation-for="Size" class="text-danger d-block"></span>
    </fieldset>
    <div class="mb-3">
        <label asp-for="Quantity" class="form-label"></label>
        <input asp-for="Quantity" class="form-control" style="max-width: 8rem">
        <span asp-validation-for="Quantity" class="text-danger"></span>
    </div>
    <fieldset class="mb-3">
        <legend class="form-label fs-6">Extras</legend>
        @foreach (var extra in extras)
        {
            <div class="form-check form-check-inline">
                <input type="checkbox" name="Extras" value="@extra" id="extra-@extra.Replace(' ', '-')"
                       class="form-check-input" checked="@Model.Extras.Contains(extra)">
                <label for="extra-@extra.Replace(' ', '-')" class="form-check-label">@extra</label>
            </div>
        }
    </fieldset>
    <div class="mb-3 form-check">
        <input asp-for="Takeaway" class="form-check-input">
        <label asp-for="Takeaway" class="form-check-label"></label>
    </div>
    <div class="mb-3">
        <label asp-for="Notes" class="form-label"></label>
        <textarea asp-for="Notes" class="form-control" rows="2"></textarea>
        <span asp-validation-for="Notes" class="text-danger"></span>
    </div>
    <button type="submit" class="btn btn-primary">Place order</button>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```
The curl tests (`POST /bind`):
```
What the form sent:
  Name = [Ana]
  Drink = [tea]
  Size = [large]
  Quantity = [2]
  Extras = [oat milk, cinnamon]
  Takeaway = [true, false]
What model binding made of it:
  Name=Ana, Drink=tea, Size=large, Quantity=2, Extras=[oat milk, cinnamon], Takeaway=True
ModelState.IsValid: True

What the form sent:
  Quantity = [abc]
  Drink = [beer]
  Email = [nope]
What model binding made of it:
  Name=null, Drink=beer, Size=null, Quantity=1, Extras=[], Takeaway=False
ModelState.IsValid: False
  Name: Please tell us your name.
  Size: Please choose a size.
  Drink: Please choose a drink from the list.
  Email: That doesn't look like an email address.
  Quantity: The value 'abc' is not valid for Quantity.
```

</details>

<details class="answer" markdown="1"><summary>Guided exercises 2 and 3 — TaskFlow</summary>

`Models/TaskInput.cs`:
```csharp
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models;

// What the add and edit forms send. Only the fields a visitor may change:
// no Id, no Done. (Why that matters: this chapter's case study.)
public class TaskInput
{
    [Required(ErrorMessage = "Please give the task a title.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "A title needs 3 to 80 characters.")]
    public string? Title { get; set; }

    [Required]
    [AllowedValues("High", "Medium", "Low", ErrorMessage = "Please choose High, Medium or Low.")]
    public string Priority { get; set; } = "Medium";

    [Display(Name = "Due date (optional)")]
    [DataType(DataType.Date)]            // makes asp-for write <input type="date">
    public DateOnly? Due { get; set; }

    [Display(Name = "Notes (optional)")]
    [StringLength(500, ErrorMessage = "Notes can be at most 500 characters.")]
    public string? Notes { get; set; }

    // Builds a form model from an existing task, for the edit page.
    public static TaskInput From(TaskItem task) => new()
    {
        Title = task.Title,
        Priority = task.Priority,
        Due = task.Due,
        Notes = task.Notes,
    };
}
```
`Controllers/TasksController.cs`:
```csharp
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Models;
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
        return View(new TaskInput());
    }

    // POST /tasks/new  model binding fills a TaskInput from the form
    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TaskInput input)
    {
        // A rule for new tasks only: no due dates in the past.
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (input.Due is not null && input.Due < today)
        {
            ModelState.AddModelError(nameof(input.Due), "A new task can't be due in the past.");
        }

        if (!ModelState.IsValid)
        {
            return View(input);   // the same form, with the values and the messages
        }
        var task = _repository.Add(input);
        TempData["Message"] = $"Added \"{task.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    // GET /tasks/3/edit
    [HttpGet("{id:int:min(1)}/edit")]
    public IActionResult Edit(int id)
    {
        var task = _repository.Find(id);
        if (task is null)
        {
            return NotFound();
        }
        ViewData["Id"] = id;
        return View(TaskInput.From(task));
    }

    // POST /tasks/3/edit  [FromRoute]: the id comes from the address, never from the form
    [HttpPost("{id:int:min(1)}/edit")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, TaskInput input)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Id"] = id;
            return View(input);
        }
        if (!_repository.Update(id, input))
        {
            return NotFound();
        }
        TempData["Message"] = $"Saved \"{input.Title!.Trim()}\".";
        return RedirectToRoute("TaskDetails", new { id });
    }

    // POST /tasks/3/done  marks a task as done
    [HttpPost("{id:int:min(1)}/done")]
    [ValidateAntiForgeryToken]
    public IActionResult Done([FromRoute] int id)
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
`Services/TaskRepository.cs` (Add and Update):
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

    public TaskItem Add(TaskInput input)
    {
        lock (_lock)
        {
            int id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
            var task = new TaskItem
            {
                Id = id,
                Title = input.Title!.Trim(),
                Priority = input.Priority,
                Due = input.Due,
                Notes = input.Notes,
            };
            _tasks.Add(task);
            return task;
        }
    }

    // Copies the editable fields onto an existing task. Returns false if there is no such task.
    public bool Update(int id, TaskInput input)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
            {
                return false;
            }
            task.Title = input.Title!.Trim();
            task.Priority = input.Priority;
            task.Due = input.Due;
            task.Notes = input.Notes;
            return true;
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
`Views/Tasks/Create.cshtml` (Edit.cshtml is the same form, posting to `asp-action="Edit" asp-route-id="@id"`):
```cshtml
@model TaskInput
@{
    ViewData["Title"] = "Add a task";
}

<h1>Add a task</h1>

<div asp-validation-summary="All" class="alert alert-danger validation-summary"></div>

<form asp-action="Create" method="post" class="task-form" novalidate>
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
    <button type="submit" class="btn btn-primary">Add task</button>
    <a asp-action="Index" class="btn btn-link">Cancel</a>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```
CSS added to `wwwroot/css/site.css`:
```css
/* TaskFlow, Chapter 19: validation messages and fields */
.field-validation-error {
  display: block;
  margin-top: 0.25rem;
}

.input-validation-error {
  border-color: #b02a37;
}

/* The summary is only shown when it has messages in it. */
.validation-summary-valid {
  display: none;
}
```
Results: the attack on the finished TaskFlow ended on `/tasks/1`; task 2 stayed "Call supplier". Against CaseHalfFixed (no `[FromRoute]`) it ended on `/tasks/2` and changed task 2.

</details>

<details class="answer" markdown="1"><summary>Independent practice A — FormsLab /contact</summary>

`Models/ContactMessage.cs`:
```csharp
using System.ComponentModel.DataAnnotations;

namespace FormsLab.Models;

// Independent practice A: Sunny Café's contact form.
public class ContactMessage
{
    [Required(ErrorMessage = "Please tell us your name.")]
    [StringLength(40)]
    public string? Name { get; set; }

    [Required(ErrorMessage = "We need an email address to reply to.")]
    [EmailAddress(ErrorMessage = "That doesn't look like an email address.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Please choose a topic.")]
    [AllowedValues("bookings", "allergies", "other", ErrorMessage = "Please choose a topic from the list.")]
    public string? Topic { get; set; }

    [Required(ErrorMessage = "Please write a message.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Messages need 10 to 1000 characters.")]
    public string? Message { get; set; }

    // Must be ticked. Checked in the controller: a [Range] rule on a bool
    // blocked the form in the browser even when it was ticked (tested).
    [Display(Name = "You may reply to me by email")]
    public bool Consent { get; set; }
}
```
`Controllers/ContactController.cs`:
```csharp
using Microsoft.AspNetCore.Mvc;
using FormsLab.Models;

namespace FormsLab.Controllers;

[Route("contact")]
public class ContactController : Controller
{
    [HttpGet("")]
    public IActionResult Create() => View(new ContactMessage());

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    // Careful: don't call this parameter "message". The form has a field called Message,
    // and model binding would then treat that field as the whole object. (Tested: every field came back empty.)
    public IActionResult Create(ContactMessage contact)
    {
        if (!contact.Consent)
        {
            ModelState.AddModelError(nameof(contact.Consent), "Please agree, so that we can reply.");
        }
        if (!ModelState.IsValid)
        {
            return View(contact);
        }
        TempData["Sent"] = $"Thanks, {contact.Name}. We'll reply to {contact.Email}.";
        return RedirectToAction(nameof(Sent));
    }

    [HttpGet("sent")]
    public IActionResult Sent() => View();
}
```
Results: without the tick → "Please agree, so that we can reply."; with it → `/contact/sent`: "Thanks, Ana. We'll reply to ana@example.com."

</details>

<details class="answer" markdown="1"><summary>Independent practice B — Solutions/TaskFlowPractice</summary>

```csharp
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models;

// Independent practice B: a custom validation attribute.
// Refuses text with no small letters at all, like "CALL SUPPLIER NOW".
public class NoShoutingAttribute : ValidationAttribute
{
    public NoShoutingAttribute()
        : base("Please don't write the whole {0} in capital letters.") { }

    public override bool IsValid(object? value)
    {
        if (value is not string text || string.IsNullOrWhiteSpace(text))
        {
            return true;   // empty is [Required]'s job, not ours
        }
        bool hasLetters = text.Any(char.IsLetter);
        bool hasSmallLetters = text.Any(char.IsLower);
        return !hasLetters || hasSmallLetters;
    }
}
```
`[NoShouting]` was added to `TaskInput.Title`. Result: "CALL SUPPLIER NOW" → "Please don't write the whole Title in capital letters."; "Call supplier about the NEW cups" → added (`/tasks`).

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/19).
