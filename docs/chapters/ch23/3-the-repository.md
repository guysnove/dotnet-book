---
chapter: 23
lesson: 3
---

# The repository

### The repository becomes asynchronous

> **`Task<List<TaskItem>> GetAllAsync();`**
>
> A database answers over time. While a request waits, the server can work on other requests.

Now the repository. First, a change to the interface, which Chapter 20 promised. Every method becomes asynchronous: `GetAllAsync` returns a `Task<List<TaskItem>>`, instead of the list itself. Why? A database is outside your program: on disk, or across a network. Asking it something takes time, during which your code just waits. With async and await, which you met in JavaScript in Chapter 15, the thread handling the request can be released while it waits, and serve other visitors. On a busy site with a database server, that can make a big difference. TaskFlow’s own database, SQLite, is an exception, as you’ll see in a moment.

### Waiting, two ways

| Synchronous: the thread waits, doing nothing | Asynchronous: the thread is released while waiting |
| --- | --- |
| Request 1 asks the database | Request 1 asks the database, then awaits |
| …its thread is blocked while waiting | …its thread goes to serve request 2 |
| Request 2 needs another thread | The answer arrives: request 1 continues |
| Many waiting requests = many threads | Few threads serve many requests |

`await` doesn’t make one request faster. It lets the server handle more at once.

Let’s make the idea behind async more concrete, because it’s easy to misunderstand. Synchronous, on the left. A request asks the database something. Its thread, the worker running its code, simply waits, blocked, until the answer comes back. Meanwhile, another request arrives, and needs a different thread. With many requests all waiting for the database, the server needs many threads, and threads are expensive. Asynchronous, on the right. A request asks the database, and awaits. While it waits, its thread is given back, and serves another request.

When the answer arrives, the first request continues, perhaps on a different thread. Fewer threads serve many more requests. An important point: await doesn’t make a single request faster. The database takes the same time to answer. It lets the server handle more requests at once. That’s why web apps usually await their database calls.

!!! note "SQLite is an exception"
    The methods of TaskFlow’s repository return a `Task`, so the same pattern works with different databases. But TaskFlow uses SQLite, and SQLite can’t work this way. Its .NET package, `Microsoft.Data.Sqlite`, runs even the methods that end in Async synchronously: [the thread is not released](https://learn.microsoft.com/dotnet/standard/data/sqlite/async). SQLite reads a file on the same computer, so the wait is usually very short.

    So the name of a method doesn’t tell you whether a thread was released. Only the database package decides that. With SQL Server or PostgreSQL, the same code can release the thread while it waits.

### The rules of async, in practice

| Rule | Example |
| --- | --- |
| A method that awaits is marked async | `public async Task<IActionResult> Details(int id)` |
| It returns Task, or `Task<T>` | `Task<List<TaskItem>> GetAllAsync()` |
| Await every …Async call | `var task = await _tasks.FindAsync(id);` |
| Async all the way up | repository → controller → ASP.NET Core |
| Don’t use `.Result` or `.Wait()` | blocks the thread, and can freeze the app |
| Names end in Async | SaveChangesAsync, ToListAsync, FindAsync |

Here are the rules of async, as you’ll use them every day. A method that uses `await` is marked `async`. It returns a `Task`, or a `Task<T>` with a value inside: the promise of a result, which the caller awaits. Like a JavaScript promise, from Chapter 15. Await every call to a method ending in `Async`. If you forget, you get a task instead of the result, and usually a compiler warning, or error, telling you so. Async all the way up.

When the repository becomes async, the controller’s actions that call it become async too. ASP.NET Core is at the top, and it knows how to await your actions. Never use `.Result`, or `.Wait()`, to get the answer without awaiting. They block the thread, which undoes the whole benefit, and in some apps they can freeze everything. And the convention: methods you should await have names ending in `Async`. That’s why the repository’s methods were renamed.

{{ask ch23-async}}

### Services/ITaskRepository.cs, asynchronous

{{code 23/TaskFlow/Services/ITaskRepository.cs 1-15}}

Here’s the interface now. The same five operations, each returning a `Task`, and each named with `Async` at the end, which is the .NET convention for methods you should await. `FindAsync` returns a `Task<TaskItem?>`: `null` when there’s no such task, as before. The in-memory repository still exists, updated to match: it wraps each answer in `Task.FromResult`, an already-finished task, because a list in memory answers instantly. It’s no longer used by the app, but Chapter 28’s tests will be glad of it.

### The in-memory repository, updated to match

{{code 23/TaskFlow/Services/InMemoryTaskRepository.cs 25-39}}

Here’s what that looks like in the in-memory repository. `GetAllAsync`, line 25, returns a `Task` with a list, as the interface demands. But there’s nothing to wait for: the list is in memory. So line 29 wraps the answer in `Task.FromResult`: a task that’s already finished, holding the result. Notice these methods aren’t marked `async`, and contain no `await`. They don’t need to: `async` is only required in a method that uses `await`. Returning a finished task is the simplest way to satisfy an asynchronous interface with code that answers instantly.

### Services/EfTaskRepository.cs

{{code 23/TaskFlow/Services/EfTaskRepository.cs 3-17}}

And the new class, `EfTaskRepository`. Line 8: it implements `ITaskRepository`. Line 13: its constructor asks for the context, and the `TimeProvider`.

{{code 23/TaskFlow/Services/EfTaskRepository.cs 19-33}}

`GetAllAsync`, lines 20 to 28. This is LINQ, as in Chapter 9: the tasks, ordered by `Done`, then by whether `Due` is null, then by `Due`. The same order as the last chapter’s SQL. Line 23, `AsNoTracking`, tells EF Core these objects are only for reading, which saves work. And `ToListAsync` runs the query. `FindAsync`, line 32: `FirstOrDefaultAsync`, where the id matches, or `null`.

{{code 23/TaskFlow/Services/EfTaskRepository.cs 35-48}}

`AddAsync`, lines 35 to 48: create a `TaskItem` from the input, with `CreatedOn` from the clock, add it to the `Tasks` set, and line 46, `await` the call to `SaveChangesAsync`. That’s when the `INSERT` is sent. The database chooses the id, and EF Core puts it into `task.Id` for us.

{{code 23/TaskFlow/Services/EfTaskRepository.cs 50-71}}

`UpdateAsync`, lines 50 to 63: find the task, this time tracked, change its properties, and save. EF Core notices which properties changed, and updates only those. `MarkDoneAsync`, lines 65 to 71: `ExecuteUpdateAsync`, which sends a single `UPDATE` statement, without loading the task first, and returns the number of rows changed. One, or zero if there’s no such task.

### Each repository method, and the SQL it sends

| Method | EF Core code | SQL |
| --- | --- | --- |
| GetAllAsync | `AsNoTracking().OrderBy…ToListAsync()` | `SELECT … ORDER BY Done, Due IS NULL, Due` |
| FindAsync(id) | `FirstOrDefaultAsync(t => t.Id == id)` | `SELECT … WHERE Id = @id LIMIT 1` |
| AddAsync | `Add(task); SaveChangesAsync()` | `INSERT … RETURNING Id` |
| UpdateAsync | `FindAsync`, change, `SaveChangesAsync()` | SELECT, then UPDATE (changed columns) |
| MarkDoneAsync | `Where(…).ExecuteUpdateAsync(…)` | one UPDATE, nothing loaded |

Here’s the repository again, as a table: each method, the EF Core code inside it, and the SQL it sends. You’ll see each of these SQL statements in the real console in a few minutes. `GetAllAsync`: a `SELECT`, with the same `ORDER BY` as in the last chapter. `FindAsync`: a `SELECT` with `WHERE Id = ` a parameter and `LIMIT 1`. `AddAsync`: an `INSERT`, returning the new id. `UpdateAsync`: two statements. A `SELECT`, to load the task, tracked, and then an `UPDATE`, for only the columns that changed.

And `MarkDoneAsync`: a single `UPDATE`, without loading anything. Two different ways of updating, each useful. Load, change and save, when you need the object, for example to check it, or to validate it. `ExecuteUpdateAsync`, when you just want to set a value.

### The controller, with async and await

{{code 23/TaskFlow/Controllers/TasksController.cs 53-64}}

The controller’s actions change in a regular way. Details, for example: line 55, `public async Task<IActionResult>`. There’s `async` in the signature, and a `Task` around the result. Line 57: `await` the repository’s `FindAsync`. `await` waits for the answer without blocking the thread. Everything else is unchanged: the null check, the warning, the 404. Every action that uses the repository got the same three small changes: `async`, `Task`, and `await`. The interface caused all three: its methods now return a `Task`. The move to a database caused none of them, and the controller still doesn’t know any SQL. ASP.NET Core knows how to run asynchronous actions; you don’t change anything else.

Compare the two versions of Details. Which change was caused by the new interface?

<div class="pair" markdown="1">
<div markdown="1">

**Before: chapter 21**

```csharp
public IActionResult Details(int id)
{
    var task = _repository.Find(id);
```

</div>
<div markdown="1">

**After: chapter 23**

```csharp
public async Task<IActionResult> Details(int id)
{
    var task = await _repository.FindAsync(id);
```

</div>
</div>

<details class="answer" markdown="1"><summary>Show the answer</summary>

All of them. `Find` became `FindAsync` and returns a `Task`. So the action must `await` it, and a method that awaits must be marked `async` and return a `Task` itself. The database is hidden behind the interface.

</details>

### The view component’s InvokeAsync, as promised

{{code 23/TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs 25-34}}

And the view component, as promised in Chapter 20. `Invoke` becomes `InvokeAsync`, returning a `Task<IViewComponentResult>`, and line 30 awaits `GetAllAsync`. The `vc` tag in the layout doesn’t change at all: ASP.NET Core finds `InvokeAsync` by itself.

## Does it work? {: data-t="2853" }

### TaskFlow, reading from the database

{{picture 23-057-0 | Screenshot of My tasks, on the first run with the database: 4 of 4 tasks still to do. Write report (overdue), Call supplier, Renew licence and Plan team lunch, now from taskflow.db.}}

Now the moment of truth. Here’s the task list. It looks exactly as before: the four tasks, “Write report” overdue, the menu with one overdue task. But these four rows came from the database file, the ones I inserted with sqlite3. Same inputs, same outputs, which is what a correct replacement looks like.

### Reading one entry in EF Core’s log

```text
# GET /tasks/99
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[@id='?' (DbType = Int32)], CommandType='Text',
        CommandTimeout='30']
      SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority",
        "t"."Title"
      FROM "Tasks" AS "t"
      WHERE "t"."Id" = @id
      LIMIT 1
```

Before we look at the SQL behind the list, let’s learn to read one entry in EF Core’s log, exactly as it appears in the console. This one is from asking for task 99. The first line says who logged it: `Microsoft.EntityFrameworkCore.Database.Command`. The log level is `info`. Then it says that a command was executed, in 2 milliseconds. That’s how long the database took: useful when you’re looking for slow queries. Then the parameters: here `@id`, an `Int32`, with its value hidden as a question mark.

Then the command type, Text, and the timeout: 30 seconds, after which EF Core gives up waiting. And then the SQL itself. In this chapter, I often show just the SQL part, to keep the page readable, but this is what you’ll see in your own console.

### The SQL behind the list

```text
# the query from GetAllAsync
SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."Title"
     FROM "Tasks" AS "t"
     ORDER BY "t"."Done", "t"."Due" IS NULL, "t"."Due"
```

And the SQL EF Core sent for the list, from the console. It selects every column from `Tasks`, with `ORDER BY` on `Done`, then on whether `Due` is null, then on `Due`. Compare it with the query you wrote by hand in the last chapter: it’s the same idea, word for word. Entity Framework Core wrote what you would have written. One observation from the same log: each request for the list ran this query twice. Once for the page, and once for the view component in the menu, which asks for its own data.

For four tasks, that doesn’t matter. On a bigger app, you’d notice it in the log, and could give the component a smaller query of its own. Reading the SQL log is how you find such things.

### A task that doesn’t exist: /tasks/99

```text
$ curl -i localhost:5135/tasks/99   # the console shows:
SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."Title"
     FROM "Tasks" AS "t"
     WHERE "t"."Id" = @id
     LIMIT 1
     parameters: @id='?' (DbType = Int32)
warn: TaskFlow.Controllers.TasksController[0]
      Task 99 was requested but doesn't exist
# and the response
HTTP/1.1 404 Not Found
```

What about a task that doesn’t exist? I asked for task 99. The console shows the query from `FindAsync`: `SELECT`, with `WHERE Id = @id` and `LIMIT 1`. No row came back, so `FirstOrDefaultAsync` returned `null`. The controller’s null check, unchanged since Chapter 18, logged its warning about task 99, and returned `NotFound`. The response: 404. The database changed what’s underneath, but the behaviour you designed is exactly the same.

### The health check now includes the database

```text
$ curl -i localhost:5135/health
HTTP/1.1 200 OK
Content-Type: text/plain
Date: (the date and time)
Server: Kestrel
Cache-Control: no-store, no-cache
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Transfer-Encoding: chunked

Healthy
```

And the health endpoint from Chapter 21. It now includes `AddDbContextCheck`, which asks EF Core whether it can connect to the database. The answer: 200, Healthy. If the database file couldn’t be opened, for example because of a wrong path in the connection string, this endpoint would answer unhealthy, with a 503 status. Hosting platforms call it regularly, which is how they find out that an app is running, but can’t reach its data. You’ll use it in Chapter 29.

### Quick check

{{ask ch23-tracking}}

### Adding a task: CreatedOn is filled in

{{picture 23-063-0 | Screenshot of /tasks/5, just added: Book dentist, priority Low, no due date, status To do, and “Added Sun 8 Nov 2026”.}}

Then Chromium added “Book dentist”, with low priority. It got id 5, from the database. And its details page shows a new line with the date it was added, Sun 8 Nov 2026. For “Write report”, an older row, the same line says “before this was recorded”. That’s the NULL, shown honestly.

### Views/Tasks/Details.cshtml: showing a date that may be missing

{{code 23/TaskFlow/Views/Tasks/Details.cshtml 33-34}}

Here’s the view code behind that line. `CreatedOn` is nullable, so the view has to handle both cases. `Model.CreatedOn?.ToString(…)`, with a format: the day, the date, the month, the year. The `?.` means: if `CreatedOn` is `null`, don’t call `ToString`, just give `null`. Then `??`, the null-coalescing operator from Chapter 6: if the left side is `null`, use the right side instead, which is the text “before this was recorded”.

One line, and the page tells the truth for both new and old tasks. Whenever a column can be NULL, ask yourself what the page should show when it is.

### The INSERT and the UPDATE, with parameters

```text
# adding Book dentist
SQL> INSERT INTO "Tasks" ("CreatedOn", "Done", "Due", "Notes", "Priority", "Title")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5)
     RETURNING "Id";
     parameters: @p0='?' (DbType = Date), @p1='?' (DbType = Boolean), @p2='?' (DbType =
       Date), @p3='?', @p4='?' (Size = 3), @p5='?' (Size = 12)
# clicking Done on Write report
SQL> UPDATE "Tasks" AS "t"
     SET "Done" = @p
     WHERE "t"."Id" = @id
     parameters: @p='?' (DbType = Boolean), @id='?' (DbType = Int32)
```

The `INSERT`, as EF Core sent it: six columns, with the values `@p0` to `@p5`. Every value is a parameter. Then `RETURNING "Id"`: SQLite sends back the id it chose, in the same statement. The values themselves are shown as question marks: EF Core hides them from the log by default, because they might be personal data. And clicking Done on “Write report”: `UPDATE Tasks SET Done = @p WHERE Id = @id`.

One statement, two parameters, exactly what `ExecuteUpdateAsync` promised. The SQL injection lesson from the last chapter is handled for you, everywhere, by default.

### Stop. Start. Book dentist is still there.

{{picture 23-066-0 | Screenshot of My tasks, after stopping and starting the app: 4 of 5 tasks still to do. Book dentist is still in the list, and Write report is still crossed out as done.}}

And now the test this whole part of the book has been building towards. I stopped TaskFlow, and started it again. Here’s the list. Five tasks. “Book dentist” is still there. “Write report” is still done, at the bottom, crossed out. The menu says that there are no overdue tasks. Compare that with the beginning of the last chapter, where “Book dentist” vanished. The data now lives in a file on disk, and the app is just a way to see and change it. Restarts, new versions, even a computer being switched off: the tasks stay.

### What’s in the file now

```text
$ sqlite3 taskflow.db "SELECT * FROM Tasks"
+----+-----------------+----------+------------+------+-------+------------+
| Id |      Title      | Priority |    Due     | Done | Notes | CreatedOn  |
+----+-----------------+----------+------------+------+-------+------------+
| 1  | Write report    | High     | 2026-11-06 | 1    |       |            |
| 2  | Call supplier   | High     | 2026-11-09 | 0    |       |            |
| 3  | Renew licence   | Medium   | 2026-11-13 | 0    |       |            |
| 4  | Plan team lunch | Low      |            | 0    |       |            |
| 5  | Book dentist    | Low      |            | 0    |       | 2026-11-08 |
+----+-----------------+----------+------------+------+-------+------------+
```

And one last check, with sqlite3, outside the app. Five rows. “Write report” has `Done` set to 1. “Book dentist” has id 5, and a `CreatedOn` date. In the four older rows, `CreatedOn` is empty: NULL. Exactly what we expected.

```text
$ sqlite3 taskflow.db "SELECT * FROM __EFMigrationsHistory"
+------------------------------+----------------+
|         MigrationId          | ProductVersion |
+------------------------------+----------------+
| 20261108045217_InitialCreate | 10.0.14        |
| 20261108045440_AddCreatedOn  | 10.0.14        |
+------------------------------+----------------+
```

And the migrations history: both migrations, with the EF Core version that applied them. Every TaskFlow database, on any computer, can now be brought up to date by the app itself.

### Before and after: the two repositories

| What to compare | InMemoryTaskRepository | EfTaskRepository |
| --- | --- | --- |
| Where tasks live | a List in the app’s memory | taskflow.db, a file on disk |
| After a restart | back to the 4 samples | everything is still there |
| Lifetime | singleton (one list) | scoped (one context per request) |
| Ids | counted by the repository | chosen by the database |
| Rules enforced by | C# only | C# and the database (CHECK, NOT NULL) |
| Still useful for | fast tests (Chapter 28) | the real app |

Let’s compare the two repositories, side by side, now that both exist. Where the tasks live: before, a list in the app’s memory. Now, a file on disk. After a restart: before, back to the four samples. Now, everything is still there. Lifetime: before, a singleton, because there was only one list. Now, scoped, because of the context. Ids: before, the repository counted them itself. Now, the database chooses them, which stays correct even with several visitors adding tasks at the same moment. Rules: before, only the C# validation.

Now, the database checks them too: a priority outside high, medium and low is refused, even if a bug lets it through the form. And the in-memory one is still useful: for automated tests, which should be fast and start from known data each time. Because both implement the same interface, the rest of TaskFlow can’t tell them apart. That’s the payoff of Chapter 21’s design.

### Guided exercise 3: prove the tasks survive

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | `dotnet run`; open /tasks | the four tasks (or your own) |
| 2 | Add a task, for example “Book dentist” | its Details page: Added Sun 8 Nov 2026 |
| 3 | Watch the console while you add it | `INSERT INTO "Tasks" … RETURNING "Id"` |
| 4 | Stop the app (Ctrl+C), start it again | no “Applying migration” this time |
| 5 | Open /tasks | Book dentist is still there |
| 6 | `sqlite3 taskflow.db "SELECT Id, Title FROM Tasks"` | the same rows, outside the app |

Guided exercise three: prove it yourself. This is the test that matters. Step one: run your TaskFlow, and open the task list. Step two: add a task. Open its details page, and check the added date is today. Step three: while you add it, watch the console. Find the `INSERT` statement, and its parameters. Step four: stop the app, with Ctrl + C, and start it again. This time, there’s no “Applying migration” in the log, because the history table says both are done. Step five: open the list.

Your task is still there. And step six: look at the same rows with sqlite3, outside the app. If your task is missing after a restart, check two things. Is `Program.cs` registering `EfTaskRepository`, and not the in-memory one? And does your `AddAsync` call `SaveChangesAsync`? You’ll recognise that second mistake in the lab shortly.

### TaskFlow now: how the pieces fit

{{picture 23-071-0 | A diagram. TasksController, with async actions, uses the interface ITaskRepository. EfTaskRepository implements it, with LINQ and SaveChangesAsync. It uses TaskFlowDbContext, scoped, one per request. The context sends SQL to taskflow.db, a SQLite file with Tasks and the history. At startup, MigrateAsync runs, and samples are added if it’s empty.}}

Here’s TaskFlow’s structure now, in one picture, before we go to the lab. The controller, with its asynchronous actions. It only knows the interface, `ITaskRepository`. Which is implemented by `EfTaskRepository`, using LINQ and `SaveChangesAsync`. Which uses the context, one per request. Which sends SQL to the database file. And at startup, before any request, `MigrateAsync` brings the file up to date, and adds the samples if it’s empty. Each piece has one job, and each could be replaced without the others noticing.
