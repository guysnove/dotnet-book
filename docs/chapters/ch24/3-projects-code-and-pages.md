---
chapter: 24
lesson: 3
---

# Projects: code and pages

## Projects: the code {: data-t="1985" }

### Now the pages: projects, from the repository up

> **Model → repository → controller → views**
>
> The same layers as TaskFlow’s tasks. Each layer only talks to the one below it.

The database is ready. Now the project pages, built in the same layers as the task pages, from the bottom up. First the model classes. Then a repository, which is the only code that talks to EF Core about projects. Then a controller, which uses the repository and never the context directly. Then the views, which only display what the controller gives them. Each layer only talks to the one below it, which is what made it possible to swap the in-memory storage for a database in the last chapter without touching the controller.

### Models/ProjectInput.cs: what the forms send

{{code 24/TaskFlow/Models/ProjectInput.cs 3-18}}

Now the project pages. First, as with tasks in Chapter 19, a separate class for what the forms send: `ProjectInput`. Only the fields a visitor may type: `Name` and `Description`. No `Id`: the id always comes from the address, never from the form. The name is required, between two and 60 characters, with friendly messages. The description is optional, up to 300. Notice that there’s no rule here about unique names. A validation attribute only sees the value typed in. Whether another project already uses that name is a question only the database can answer.

{{code 24/TaskFlow/Models/ProjectInput.cs 18-32}}

At the bottom, a small record, `ProjectSummary`: one row of the projects list, with the number of tasks, and how many are still open. The database will calculate these numbers, as you’ll see.

### Services/IProjectRepository.cs

{{code 24/TaskFlow/Services/IProjectRepository.cs 8-23}}

The repository interface, following the same pattern as `ITaskRepository`. `GetSummariesAsync`, for the list. `GetChoicesAsync`, for the drop-down in the task form. `FindAsync`, and `FindWithTasksAsync`, for the details page. `NameTakenAsync`: is a name already used, optionally ignoring one project, the one being edited. `AddAsync` returns `null` when the name is taken. `UpdateAsync` returns a `SaveResult`. And `DeleteAsync` returns a `DeleteResult`: `Deleted`, `NotFound`, or `HasTasks`. Returning a small `enum` like this, instead of throwing exceptions, lets the controller decide clearly what to show for each case. `SaveResult` lives next to the task repository, because tasks use it too, as you’ll see in the case study.

### EfProjectRepository: the list, in one query

{{code 24/TaskFlow/Services/EfProjectRepository.cs 18-27}}

The implementation. `GetSummariesAsync` uses a projection, a `Select`, as in the last chapter’s case study. For each project: its id, name, description, the count of its tasks, and the count of tasks that aren’t done. No `Include`, and no loop: the database counts.

### Counting tasks: in the database, or in C#?

| Projection (TaskFlow) | Load everything |
| --- | --- |
| `Select(p => new ProjectSummary(…, p.Tasks.Count()))` | `Include(p => p.Tasks)`, then `.Count` in the view |
| one query | one query, but every task row comes back |
| only numbers come back | fine for a handful of tasks |
| same cost with 10 or 10,000 tasks | grows with the data |

The last chapter’s rule: `Include` for objects you’ll show, `Select` for values you’ll show.

Why a projection for the list, and `Include` for the details page? Let’s compare. The projection asks the database for just the numbers. One query, and only a few small values come back, whatever the number of tasks. `Include` would load every task of every project, just to count them. Also one query, but the amount of data grows with the number of tasks. The list shows numbers, so it uses `Select`. The details page shows each task, so it uses `Include`. The same rule as the last chapter’s case study.

### The SQL: two counting subqueries

```text
# GetSummariesAsync
SQL> SELECT "p"."Id", "p"."Name", "p"."Description", (
         SELECT COUNT(*)
         FROM "Tasks" AS "t"
         WHERE "p"."Id" = "t"."ProjectId"), (
         SELECT COUNT(*)
         FROM "Tasks" AS "t0"
         WHERE "p"."Id" = "t0"."ProjectId" AND NOT ("t0"."Done"))
     FROM "Projects" AS "p"
     ORDER BY "p"."Name"
```

And the SQL it became. It selects the project’s columns, then two subqueries: `SELECT COUNT(*) FROM Tasks`, where the task’s `ProjectId` is this project’s `Id`. And the same again, but only for tasks that aren’t done. One query, however many projects there are. Exactly the shape you’d write by hand after Chapter 22.

### EfProjectRepository: the unique name rule

{{code 24/TaskFlow/Services/EfProjectRepository.cs 48-63}}

The unique name rule, in two layers. `NameTakenAsync`: trim the name, then `AnyAsync`, where the name is the same, and the id isn’t the one being edited. Because the column is `NOCASE`, this comparison ignores capitals too, inside the database. `AddAsync`: first, the friendly check. If the name is taken, return `null`. That handles nearly every case, with a clear message for the visitor.

{{code 24/TaskFlow/Services/EfProjectRepository.cs 57-72}}

But between that check and the insert, a few milliseconds pass. If two people add the same name at the same moment, both checks could say that it’s free. The unique index is the real guarantee: the second `INSERT` fails, with a `DbUpdateException`. The `catch`, with a `when` filter, catches only that kind of failure, a unique violation, and returns `null` as well. Any other database error still goes up, to be seen and fixed.

[Write it here and check it](practice.md#project-names){ .btn }

### Recognising a unique violation

{{code 24/TaskFlow/Services/EfProjectRepository.cs 115-118}}

And `IsUniqueViolation`, at the bottom. EF Core wraps SQLite’s error inside the `DbUpdateException`, as its inner exception. This checks that it’s a `SqliteException`, with error code 19, for a failed constraint, which you’ve seen many times, and that the message mentions `UNIQUE`. Then it’s a duplicate name, not some other problem.

### EfProjectRepository: deleting only empty projects

{{code 24/TaskFlow/Services/EfProjectRepository.cs 98-113}}

`DeleteAsync`. Find the project. If it doesn’t exist: `NotFound`. If any task still belongs to it: `HasTasks`, and nothing is deleted. Otherwise, remove it, and save. The database would refuse anyway, because of `Restrict`, but checking first gives a clear answer instead of an exception.

### ProjectsController: Create

{{code 24/TaskFlow/Controllers/ProjectsController.cs 39-54}}

The controller. Its route is `/projects`, and each action is labelled with the CRUD letter it belongs to. Create: the GET shows an empty form. The POST checks validation first, as always.

{{code 24/TaskFlow/Controllers/ProjectsController.cs 49-64}}

Then `AddAsync`. If it returns `null`, the name is taken: `ModelState.AddModelError`, on the `Name` field, with a message, and show the form again. That’s how a rule that needs data joins the ordinary validation messages, exactly as you did for past due dates in Chapter 19. Otherwise, log it, set a message in `TempData`, and redirect to the new project’s page. Post, redirect, get, as always: refreshing the page afterwards can’t add the project twice.

### ProjectsController: Index and Details

{{code 24/TaskFlow/Controllers/ProjectsController.cs 21-36}}

The two read actions, for completeness. Index: get the summaries, show them. One line. Details, at the project’s id, with a route name, `ProjectDetails`, so other code can link to it, or redirect to it, by name. `FindWithTasksAsync`, 404 if missing, otherwise the view. The id’s route constraint, `int:min(1)`, from Chapter 18, means `/projects/abc` never even reaches this code.

### ProjectsController: Edit

{{code 24/TaskFlow/Controllers/ProjectsController.cs 66-81}}

Edit follows the same pattern as Create. The GET finds the project, and fills a `ProjectInput` from it, with `ProjectInput.From`.

{{code 24/TaskFlow/Controllers/ProjectsController.cs 82-99}}

The POST: `[FromRoute]`, so the id comes only from the address. Validate. Then `UpdateAsync`, which returns one of three results. `NotFound`: 404. `NameTaken`: the same message as Create, on the name field. `Saved`: a message, and back to the project’s page. Inside `UpdateAsync`, `NameTakenAsync` is called with the id of the project being edited, so that it’s ignored. Otherwise, saving a project without changing its name would find itself, and complain that its own name is taken. A classic beginner’s bug in unique checks.

### The projects section: pages, actions, views

| Page | Action(s) | View |
| --- | --- | --- |
| List | Index | Projects/Index.cshtml |
| Details | Details | Projects/Details.cshtml |
| Create | Create (GET), Create (POST) | Create + _ProjectFields |
| Edit | Edit (GET), Edit (POST) | Edit + _ProjectFields |
| Delete | Delete (GET), DeleteConfirmed (POST) | Projects/Delete.cshtml |

Here’s the whole projects section as a map: five pages, eight actions, and the views. When you build your next CRUD section, you can start from this table, and fill it in. The list and the details: one action each, one view each. Create and edit: a GET and a POST each, sharing the fields partial, so the two forms can never drift apart. And delete: a GET, and a POST with a different name, sharing one confirmation view.

### Quick check

{{ask ch24-except}}

### Program.cs: one more registration

{{code 24/TaskFlow/Program.cs 17-19}}

The controller asks for an `IProjectRepository`, so `Program.cs` registers it, next to the task repository: `AddScoped<IProjectRepository, EfProjectRepository>()`. Scoped, because it uses the scoped context, by the lifetime rule from Chapter 21. Forget this line, and the first request to `/projects` fails with “unable to resolve service”.

## Projects: the pages {: data-t="2606" }

### The projects list, before

{{picture 24-074-0 | Screenshot of /projects: one project, Office move, with 0 tasks and 0 still to do, and the button “Add a project”.}}

Let’s see it running. The new Projects link in the menu. The list shows “Office move”, the project left in the database by our migration story, with zero tasks. Then I added one through the form.

### _Layout.cshtml: a link to Projects

{{code 24/TaskFlow/Views/Shared/_Layout.cshtml 24-35}}

And one small change to the layout: a Projects link in the menu, built with the anchor tag helper, with `asp-controller="Projects"` and `asp-action="Index"`. Because it’s in the layout, every page gets it. The footer now says Chapter 24.

### Add a project

{{picture 24-076-0 | Screenshot of /projects/new: the form “Add a project”, with the fields Name and Description (optional), and the buttons “Add project” and “Cancel”.}}

The add form: a name, and an optional description, from the shared partial, as with the task form in Chapter 20.

### Created: redirected to its page

{{picture 24-077-0 | Screenshot after adding a project: the page “Quarterly report”, with the green message “Added the project "Quarterly report".”, its description, and the buttons Edit and Delete.}}

This one is “Quarterly report”, with its description. After the POST, the browser was redirected to the new project’s page, at `/projects/2`, with a green message. Zero of zero tasks, and a button to add a task to this project.

### Where each rule lives

| Rule | Checked by | Why there |
| --- | --- | --- |
| Name is required, 2–60 characters | `[Required]`, `[StringLength]` on ProjectInput | only needs the value typed |
| No other project has this name | NameTakenAsync, in the repository | needs the database |
| …even if two save at once | the unique index (NOCASE) | only the database sees both |
| A task’s project must exist | CheckProjectExistsAsync + the foreign key | needs the database |
| No delete while it has tasks | DeleteAsync + `OnDelete(Restrict)` | needs the database |

TaskFlow now has rules in three places. Here’s where each one lives, and why. Rules about a single value, like required, or a length, are attributes on the input class. They need nothing but the value, and they work in the browser too. Rules that need data, like a name nobody else uses, are checked in code that asks the database, before saving, so the visitor gets a friendly message. And the database itself is the final guarantee, for the moments when two requests overlap: the unique index.

The same two layers for a task’s project: a friendly check, and the foreign key behind it. And for deleting projects: a friendly check, and `Restrict` behind it. Friendly first, guaranteed underneath. That pattern is worth remembering.

### Quick check

{{ask ch24-refresh}}

### The same name, in other capitals

{{picture 24-080-1 | Screenshot of “Add a project” with the name office MOVE. The message “There is already a project called "office MOVE". Please choose another name.” is in the summary and below the field.}}

Then I tried to add “office MOVE”, with mixed capitals. Refused, with a clear message, next to the field and in the summary, saying that there’s already a project with that name. The form keeps what was typed.

### The check, in SQL

```text
# NameTakenAsync, while adding
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Projects" AS "p"
         WHERE "p"."Name" = @trimmed)
     parameters: @trimmed='?' (Size = 16)
```

The check in the console is a `SELECT EXISTS`, with `SELECT 1 FROM Projects WHERE Name = @trimmed` inside it. A parameter, as always. And notice: the condition about the id isn’t there at all. While adding, the id to ignore is `null`, and EF Core noticed that the condition would always be true, so it left it out. Because `Name` is `NOCASE`, this `=` ignores capitals, so “office MOVE” matched “Office move”.

### Views/Projects/Index.cshtml

{{code 24/TaskFlow/Views/Projects/Index.cshtml 1-17}}

The list’s view. Its model is a list of `ProjectSummary`. The message from `TempData`, the add button, and a friendly sentence when there are no projects yet.

{{code 24/TaskFlow/Views/Projects/Index.cshtml 26-41}}

Then a table: a link to each project, its description in small grey text when there is one, the number of tasks, and the number still to do. The numbers come straight from the summary, already counted by the database. The view does no counting of its own.

## Tasks get a project {: data-t="2856" }

### The task form: a drop-down of projects

{{code 24/TaskFlow/Views/Tasks/_TaskFields.cshtml 1-16}}

Now tasks need a way to choose their project. In the shared task fields, at the top, a variable: the list of projects, as a `SelectList`, which the controller puts in `ViewData`.

{{code 24/TaskFlow/Views/Tasks/_TaskFields.cshtml 21-36}}

And a select, for `ProjectId`, with `asp-items` set to that list. The select tag helper writes one option per project: the value is the id, the text is the name. Plus one option we wrote ourselves, for no project, with an empty value, which model binding turns into `null`.

### TasksController: the choices, and a rule that needs data

{{code 24/TaskFlow/Controllers/TasksController.cs 206-220}}

In the tasks controller, two small helpers. `LoadProjectChoicesAsync`: get the projects, and wrap them in a `SelectList`, saying which property is the value, and which is the text. Every action that shows the form calls it, including after a failed post, or the drop-down would be empty. And `CheckProjectExistsAsync`: if a project id was sent, it must exist. A form can be changed: anyone can send any number. If there’s no such project, a model error on `ProjectId`. Without this check, the foreign key would still refuse the `INSERT`, but with a crash, instead of a message.

### EfTaskRepository: Include the project

{{code 24/TaskFlow/Services/EfTaskRepository.cs 19-34}}

For the list to show each task’s project name, the task repository’s queries changed by one line each: `.Include(t => t.Project)`. In `GetAllAsync`, and in `FindAsync`. Without it, the `Project` property would simply be `null`, like the order’s empty lines in the last chapter’s lab, and the list would show no project names at all.

### Editing a task: choosing its project

{{picture 24-088-0 | Screenshot of /tasks/2/edit: the form now has the drop-down “Project (optional)”, set to “(no project)”.}}

Here’s the edit form for “Call supplier”, with the new Project field, showing no project. Through this form, I put “Call supplier” and “Renew licence” into “Office move”, and “Write report” into “Quarterly report”.

### A project id that isn’t in the list

{{picture 24-089-0 | Screenshot after a changed form sent ProjectId = 999: “Please choose a project from the list.” is in the red box and below the drop-down.}}

Then I changed the form in the browser, adding an option with the value 999, and submitted it, as a mischievous visitor could. The server refused it, and asked for a project from the list. The task wasn’t added. Never trust that a value came from your own drop-down.

### Create, with the project rule

{{code 24/TaskFlow/Controllers/TasksController.cs 92-107}}

Here’s how the task’s Create action uses the two helpers. After the due date rule from Chapter 19, one line: `await CheckProjectExistsAsync(…)`. And if anything is invalid, before showing the form again, `LoadProjectChoicesAsync`. Forgetting that is a classic mistake: the form comes back, and the drop-down quietly offers no projects at all.

### Quick check

{{ask ch24-choices}}

### The task list, with projects

{{picture 24-092-0 | Screenshot of My tasks with the new column Project. Call supplier and Renew licence belong to Office move, Write report belongs to Quarterly report, and two tasks have no project.}}

The task list now has a Project column. Each project name is a link that filters the list to that project’s tasks, with `project=` and its id in the address.

### Filtering the list by project

{{code 24/TaskFlow/Controllers/TasksController.cs 30-39}}

The filter behind those project links. Index gets a new parameter, `int? project`, from the query string. If it’s there, keep only the tasks whose project id matches. Model binding does the work: no project in the address means `null`, which means all tasks. This filters in C#, after loading the list, like the show and sort options from Chapter 18. For TaskFlow’s size, that’s fine. A bigger app would pass the filter to the repository, so the `WHERE` happens in the database, as you learned in the last chapter.

### Views/Tasks/Index.cshtml: the Project column

{{code 24/TaskFlow/Views/Tasks/Index.cshtml 58-63}}

The list view’s new column. If the task has a project, a link: back to the same Index action, with `asp-route-project` set to the task’s project id. The anchor tag helper writes `/tasks?project=1`. Clicking a project name filters the list. And the `data-label` attribute keeps the small-screen layout from Chapter 20 working.

### One query, with a LEFT JOIN: no N+1

```text
# GetAllAsync, with Include(t => t.Project)
SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority",
  "t"."ProjectId", "t"."Title", "t"."Version", "p"."Id", "p"."Description", "p"."Name"
     FROM "Tasks" AS "t"
     LEFT JOIN "Projects" AS "p" ON "t"."ProjectId" = "p"."Id"
     ORDER BY "t"."Done", "t"."Due" IS NULL, "t"."Due"
```

In the last chapter, I warned about the temptation to load each task’s project inside a loop. `GetAllAsync` uses `Include`, for the project, instead. The SQL: one `SELECT`, from `Tasks`, with a `LEFT JOIN` to `Projects`, on the project id. A left join, so tasks without a project are kept. One query for the whole list, with each task’s project name.

### Quick check

{{ask ch24-include}}

## Projects: the pages {: data-t="3239" }

### The list, with counts

{{picture 24-097-0 | Screenshot of /projects with counts: Office move has 2 tasks, 2 still to do. Quarterly report has 1 task, 0 still to do.}}

Back to projects. “Office move” has two tasks, two still to do. “Quarterly report” has one task, done, so zero still to do. Counted by the subqueries you saw.

### What the database holds after these steps

```text
$ sqlite3 taskflow.db "SELECT Id, Name FROM Projects" "SELECT Id, Title, ProjectId, Version FROM Tasks"
+----+------------------+
| Id |       Name       |
+----+------------------+
| 1  | Office move      |
| 2  | Quarterly report |
+----+------------------+
+----+-----------------+-----------+---------+
| Id |      Title      | ProjectId | Version |
+----+-----------------+-----------+---------+
| 1  | Write report    | 2         | 1       |
| 2  | Call supplier   | 1         | 1       |
| 3  | Renew licence   | 1         | 1       |
| 4  | Plan team lunch |           | 0       |
| 6  | Pack boxes      | 1         | 0       |
+----+-----------------+-----------+---------+
```

Let’s look underneath the pages, with sqlite3, after the whole first run, including the deletes you’ll see in a moment. Two projects: “Office move”, with id 1, and “Quarterly report”, with id 2. And the tasks, with their `ProjectId`: the foreign key, holding a project’s id, or nothing. “Write report” points to 2. “Call supplier”, “Renew licence”, and “Pack boxes” point to 1. “Plan team lunch” has no project. And the `Version` column: 1 for the three tasks I edited, zero for the others. Every save through the edit form moved the version on. Remember that for the case study.

### Views/Projects/Details.cshtml

{{code 24/TaskFlow/Views/Projects/Details.cshtml 1-16}}

The details view. Its model is a `Project`, loaded with `FindWithTasksAsync`, which uses `Include`, so the project’s tasks are already there. At the top, it counts the open tasks, from the list in memory: no extra query.

{{code 24/TaskFlow/Views/Projects/Details.cshtml 27-42}}

A button to add a task to this project: a link to the tasks controller’s create action, with `asp-route-project`, so the address becomes `/tasks/new?project=`, followed by the id. Then the list of tasks, each linking to its own page.

### The task’s details: a link to its project

{{code 24/TaskFlow/Views/Tasks/Details.cshtml 31-41}}

And at the bottom: edit, delete, and back to all projects. Delete is a link to the confirmation page, not a button that deletes. More on that soon.

{{code 24/TaskFlow/Views/Tasks/Details.cshtml 31-41}}

The link works the other way too. A task’s details page shows its project, as a link to the project’s page, using the route name, `ProjectDetails`. When the task has no project, a dash. The project is there because `FindAsync` in the task repository now uses `Include`, so the task arrives with its project already loaded.

### A project’s page

{{picture 24-103-0 | Screenshot of /projects/1: Office move, 2 of 2 tasks still to do, with Call supplier (High) and Renew licence (Medium), and the button “Add a task to this project”.}}

The page of “Office move”: two of two tasks still to do, “Call supplier” and “Renew licence”, with their priorities. Then I clicked “Add a task to this project”.

### Add a task, with the project already chosen

{{picture 24-104-0 | Screenshot of /tasks/new?project=1: “Add a task” with the title Pack boxes. The drop-down Project already shows Office move.}}

The address is `/tasks/new?project=1`. The Create action received `project` as a parameter, and put it into the new `TaskInput`, so the drop-down already shows “Office move”. A small kindness that saves the visitor a step. I typed “Pack boxes”, and added it.

### Guided exercise 3: the projects section

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Add ProjectInput, IProjectRepository, EfProjectRepository; register it (AddScoped) | `dotnet build`: succeeded |
| 2 | Add ProjectsController (Index, Details, Create) | /projects shows your projects |
| 3 | Add the views: Index, Details, Create, _ProjectFields | a project created → its page, with a message |
| 4 | Try the same name in other capitals | “There is already a project called …” |
| 5 | Add the Project drop-down to _TaskFields, and LoadProjectChoicesAsync | tasks can be put into projects |
| 6 | Watch the console for /tasks and /projects | one query each: LEFT JOIN / two COUNT subqueries |

Guided exercise three: build the projects section in your TaskFlow. It’s the biggest exercise in the chapter, so take your time, and compare with the chapter’s code when you’re stuck. The model, the repository interface and class, and the registration in `Program.cs`. Build. The controller, starting with the read actions and create. The views. Copy the task views’ structure: it’s the same pattern. Test the unique rule with different capitals. Add the project drop-down to the task form.

Remember to load the choices in every action that shows the form. And read the console: each page should send one query for its list, not one per row.

### The projects section: what to remember

- An input class for forms; the id from the address.
- A projection for lists, Include for details.
- Rules that need data become ModelState errors.
- The database guarantees: unique index, foreign key.
- Reload the drop-down whenever the form is shown.

Let’s collect what you’ve learned while building the projects section. A separate input class lists what a form may send, and the id always comes from the address. Lists of numbers use a projection; pages that show related objects use `Include`. Rules that need the database become model errors, next to the ordinary validation messages. And the database guarantees them underneath, with the unique index and the foreign key. Whenever a form with a drop-down is shown again, its choices must be loaded again.

### The project and its tasks: one query

```text
# FindWithTasksAsync: Include, with OrderBy inside
SQL> SELECT "p0"."Id", "p0"."Description", "p0"."Name", "t"."Id", "t"."CreatedOn",
  "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."ProjectId", "t"."Title",
  "t"."Version"
     FROM (
         SELECT "p"."Id", "p"."Description", "p"."Name"
         FROM "Projects" AS "p"
         WHERE "p"."Id" = @id
         LIMIT 1
     ) AS "p0"
     LEFT JOIN "Tasks" AS "t" ON "p0"."Id" = "t"."ProjectId"
     ORDER BY "p0"."Id", "t"."Done", "t"."Title"
     parameters: @id='?' (DbType = Int32)
```

And the details page’s query. `Include` can sort the related rows: `p.Tasks.OrderBy(…)`, by `Done`, and then by title. The SQL: a subquery for the project, limited to one, then a `LEFT JOIN` to its tasks, ordered so EF Core can group them back under the project. One round trip.
