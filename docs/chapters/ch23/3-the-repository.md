---
chapter: 23
lesson: 3
---

# The repository

### The repository becomes asynchronous

{{picture 23-045-0 | The repository becomes asynchronous. A database answers over time. While a request waits, the server can work on other requests.}}

Now the repository. First, a change to the interface, which Chapter 20 promised. Every method becomes asynchronous: `GetAllAsync` returns a Task of a list of task items, instead of the list itself. Why? A database is outside your program: on disk, or across a network. Asking it something takes time, during which your code just waits. With async and await, which you met in JavaScript in Chapter 15, the thread handling the request can be released while it waits, and serve other visitors. On a busy site with a database server, that can make a big difference. TaskFlow’s own database, SQLite, is an exception, as you’ll see in a moment.

### Waiting, two ways

{{picture 23-046-0 | Waiting, two ways. Synchronous Asynchronous; the thread waits, doing nothing the thread is released while waiting; Request 1 asks the database Request 1 asks the database, then awaits ...its thread is blocked while waiting ...its thread goes to serve request 2 Request 2 needs another thread The answer arrives: request 1 continues; Many waiting requests = many threads Few threads serve many requests; await doesn't make one request faster. It lets the server handle more at once.}}

Let’s make the idea behind async more concrete, because it’s easy to misunderstand. Synchronous, on the left. A request asks the database something. Its thread, the worker running its code, simply waits, blocked, until the answer comes back. Meanwhile, another request arrives, and needs a different thread. With many requests all waiting for the database, the server needs many threads, and threads are expensive. Asynchronous, on the right. A request asks the database, and awaits. While it waits, its thread is given back, and serves another request.

When the answer arrives, the first request continues, perhaps on a different thread. Fewer threads serve many more requests. An important point: await doesn’t make a single request faster. The database takes the same time to answer. It lets the server handle more requests at once. That’s why web apps usually await their database calls.

!!! note "SQLite is an exception"
    The methods of TaskFlow’s repository return a Task, so the same pattern works with different databases. But TaskFlow uses SQLite, and SQLite can’t work this way. Its .NET package, `Microsoft.Data.Sqlite`, runs even the methods that end in Async synchronously: [the thread is not released](https://learn.microsoft.com/dotnet/standard/data/sqlite/async). SQLite reads a file on the same computer, so the wait is usually very short.

    So the name of a method doesn’t tell you whether a thread was released. Only the database package decides that. With SQL Server or PostgreSQL, the same code can release the thread while it waits.

### The rules of async, in practice

{{picture 23-047-0 | The rules of async, in practice. Rule Example; A method that awaits is marked async public async Details(int id) It returns Task, or Task<T> Task<List< GetAllAsync(); Await every ...Async call var task = await _tasks.FindAsync(id); Async all the way up repository > controller > ASP.NET Core; Don't use .Result or .Wait() blocks the thread, and can freeze the app; Names end in Async SaveChangesAsync, ToListAsync, FindAsync}}

Here are the rules of async, as you’ll use them every day. A method that uses await is marked async. It returns a Task, or a Task of something: the promise of a result, which the caller awaits. Like a JavaScript promise, from Chapter 15. Await every call to a method ending in Async. If you forget, you get a task instead of the result, and usually a compiler warning, or error, telling you so. Async all the way up.

When the repository becomes async, the controller’s actions that call it become async too. ASP.NET Core is at the top, and it knows how to await your actions. Never use `.Result`, or `.Wait`, to get the answer without awaiting. They block the thread, which undoes the whole benefit, and in some apps they can freeze everything. And the convention: methods you should await have names ending in Async. That’s why the repository’s methods were renamed.

### Services/ITaskRepository.cs, asynchronous

{{code 23/TaskFlow/Services/ITaskRepository.cs 1-15}}

Here’s the interface now. The same five operations, each returning a Task, and each named with Async at the end, which is the .NET convention for methods you should await. `FindAsync` returns a Task of a nullable task item: null when there’s no such task, as before. The in-memory repository still exists, updated to match: it wraps each answer in `Task.FromResult`, an already-finished task, because a list in memory answers instantly. It’s no longer used by the app, but Chapter 28’s tests will be glad of it.

### The in-memory repository, updated to match

{{code 23/TaskFlow/Services/InMemoryTaskRepository.cs 25-39}}

Here’s what that looks like in the in-memory repository. `GetAllAsync`, line 25, returns a Task of a list, as the interface demands. But there’s nothing to wait for: the list is in memory. So line 29 wraps the answer in `Task.FromResult`: a task that’s already finished, holding the result. Notice these methods aren’t marked async, and contain no await. They don’t need to: async is only required in a method that uses await. Returning a finished task is the simplest way to satisfy an asynchronous interface with code that answers instantly.

### Services/EfTaskRepository.cs

{{code 23/TaskFlow/Services/EfTaskRepository.cs 3-17}}

And the new class, `EfTaskRepository`. Line 8: it implements `ITaskRepository`. Line 13: its constructor asks for the context, and the time provider.

{{code 23/TaskFlow/Services/EfTaskRepository.cs 33-48}}

Get All Async, lines 20 to 28. This is LINQ, as in Chapter 9: the tasks, ordered by done, then by whether due is null, then by due. The same order as the last chapter’s SQL. Line 23, as no tracking, tells EF Core these objects are only for reading, which saves work. And To List Async runs the query. Find Async, line 32: first or default async, where the id matches, or null.

{{code 23/TaskFlow/Services/EfTaskRepository.cs 52-70}}

Add Async, lines 35 to 48: create a task item from the input, with CreatedOn from the clock, add it to the Tasks set, and line 46, await `SaveChangesAsync`. That’s when the insert is sent. The database chooses the id, and EF Core puts it into `task.Id` for us.

### Each repository method, and the SQL it sends

{{picture 23-053-0 | Each repository method, and the SQL it sends. Method EF Core code SQL; SELECT ORDER BY Done, Due IS; GetAllAsync AsNotTracking().OrderBy...ToListAsync() NULL, Due; FindAsync(id) FirstOrDefaultAsync(t > t.ld id) SELECT WHERE Id = @id LIMIT 1}}

`UpdateAsync`, lines 50 to 63: find the task, this time tracked, change its properties, and save. EF Core notices which properties changed, and updates only those. `MarkDoneAsync`, lines 65 to 71: `ExecuteUpdateAsync`, which sends a single update statement, without loading the task first, and returns the number of rows changed. One, or zero if there’s no such task.

{{picture 23-054-0 | Each repository method, and the SQL it sends. Method; GetAllAsync; FindAsync(id); AddAsync; UpdateAsync; MarkDoneAsync; EF Core code; AsNotracking().OrderBy...ToListAsync(); FirstOrDefaultAsync(t t.ld id); Add(task); SaveChangesAsync(); FindAsync, change, SaveChangesAsync(); Where(...).ExecuteUpdateAsync(...); SQL; SELECT ORDER BY Done, Due IS NULL, Due; SELECT WHERE Id = @id LIMIT 1; INSERT RETURNING Id; SELECT, then UPDATE (changed columns); one UPDATE, nothing loaded}}

Here’s the repository again, as a table: each method, the EF Core code inside it, and the SQL it sends. You’ll see each of these SQL statements in the real console in a few minutes. `GetAllAsync`: a select, with the same order by as in the last chapter. `FindAsync`: a `SELECT` with `WHERE Id = ` a parameter and `LIMIT 1`. `AddAsync`: an insert, returning the new id. `UpdateAsync`: two statements. A select, to load the task, tracked, and then an update, for only the columns that changed.

And `MarkDoneAsync`: a single update, without loading anything. Two different ways of updating, each useful. Load, change and save, when you need the object, for example to check it, or to validate it. Execute update, when you just want to set a value.

### The controller, with async and await

{{code 23/TaskFlow/Controllers/TasksController.cs 53-64}}

The controller’s actions change in a regular way. Details, for example: line 55, public async Task of `IActionResult`. Async in the signature, and a Task around the result. Line 57: await repository dot `FindAsync`. Await waits for the answer without blocking the thread. Everything else is unchanged: the null check, the warning, the 404. Every action that uses the repository got the same three small changes: async, Task, and await. The interface caused all three: its methods now return a Task. The move to a database caused none of them, and the controller still doesn’t know any SQL. ASP.NET Core knows how to run asynchronous actions; you don’t change anything else.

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

All of them. `Find` became `FindAsync` and returns a Task. So the action must await it, and a method that awaits must be marked async and return a Task itself. The database is hidden behind the interface.

</details>

### The view component’s InvokeAsync, as promised

{{code 23/TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs 25-34}}

And the view component, as promised in Chapter 20. Invoke becomes `InvokeAsync`, returning a Task of `IViewComponentResult`, and line 30 awaits `GetAllAsync`. The vc tag in the layout doesn’t change at all: ASP.NET Core finds `InvokeAsync` by itself.

## Does it work? {: data-t="2853" }

### TaskFlow, reading from the database

{{picture 23-057-0 | TaskFlow, reading from the database. Screenshot. Chromium TaskFlow /tasks, first run with the database; TaskFlow (dev) Home My tasks About task due in the next 2 days; My tasks 4 of 4 tasks still to do. Show: all do Sort by: due date - priority - title; Task Priority Due Write report High Fri Nov; Call supplier High Mon 9 Nov; Renew licence Fri 13 Nov; Plan team lunch; 2026 - TaskFlow - Privacy - Chapter 23}}

Now the moment of truth. Here’s the task list. It looks exactly as before: the four tasks, write report overdue, the menu with one overdue task. But these four rows came from the database file, the ones I inserted with sqlite3. Same inputs, same outputs, which is what a correct replacement looks like.

### Reading one entry in EF Core’s log

{{picture 23-058-0 | Reading one entry in EF Core’s log. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console (one log entry, unchanged); $ # GET /tasks/99; info: Microsoft.EntityFrameworkCore.Database.Command[20101]; Executed DbCommand (2ms) [Parameters=[@id='?' (DbType = Int32)], CommandType='Text', SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", FROM "Tasks" AS "t"; WHERE "t"."Id" = @id; LIMIT 1}}

Before we look at the SQL behind the list, let’s learn to read one entry in EF Core’s log, exactly as it appears in the console. This one is from asking for task 99. The first line says who logged it: `Microsoft.EntityFrameworkCore.Database.Command`. The log level, info. Then: executed `DbCommand`, in 2 milliseconds. That’s how long the database took: useful when you’re looking for slow queries. Then the parameters, here at id, an int 32 its value hidden as a question mark.

The command type, text, and the timeout: 30 seconds, after which EF Core gives up waiting. And then the SQL itself. In this chapter, I often show just the SQL part, to keep the screen readable, but this is what you’ll see in your own console.

### The SQL behind the list

{{picture 23-059-0 | The SQL behind the list. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, GET /tasks; $ # the query from; SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."Title"; FROM "Tasks" AS "t"; ORDER BY "t"."Done", "t"."Due" IS NULL, "t"."Due"}}

And the SQL EF Core sent for the list, from the console. Select every column, from Tasks, order by Done, then Due is null, then Due. Compare it with the query you wrote by hand in the last chapter: it’s the same idea, word for word. Entity Framework Core wrote what you would have written. One observation from the same log: each request for the list ran this query twice. Once for the page, and once for the view component in the menu, which asks for its own data.

For four tasks, that doesn’t matter. On a bigger app, you’d notice it in the log, and could give the component a smaller query of its own. Reading the SQL log is how you find such things.

### A task that doesn’t exist: /tasks/99

{{picture 23-060-0 | A task that doesn’t exist: /tasks/99. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, second run; $ curl -i # the console shows: SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."Title"; FROM "Tasks" AS "t"; WHERE "t"."Id" = @id; LIMIT 1; parameters: [@p='?' (DbType = Int32)]; warn: TaskFlow.Controllers.TasksController[0]; Task 99 was requested but doesn't exist; $ and the response; HTTP/1.1 404 Not Found}}

What about a task that doesn’t exist? I asked for task 99. The console shows the query from Find Async: `SELECT`, with `WHERE Id = @id` and `LIMIT 1`. No row came back, so First Or Default returned null. The controller’s null check, unchanged since Chapter 18, logged its warning, task 99 was requested but doesn’t exist, and returned not found. The response: 404. The database changed what’s underneath, but the behaviour you designed is exactly the same.

### The health check now includes the database

{{picture 23-061-0 | The health check now includes the database. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow, second run; $ curl -i; HTTP/1.1 200 OK; Content-Type: text/plain; Date: (the date and time); Server: Kestrel; Cache-Control: no-store, no-cache; Expires: Thu, 01 Jan 1970 00:00:00 GMT; Pragma: no-cache; Transfer-Encoding: chunked}}

{{picture 23-061-1 | Question: The list query uses AsNoTracking(). What would happen if the page changed a task's Title and called SaveChangesAsync? A) The title is updated. B) Nothing is saved. C) An exception. D) The task is deleted.}}

And the health endpoint from Chapter 21. It now includes add Db Context check, which asks EF Core whether it can connect to the database. The answer: 200 healthy. If the database file couldn’t be opened, for example because of a wrong path in the connection string, this endpoint would answer unhealthy, with a 503 status. Hosting platforms call it regularly, which is how they find out that an app is running, but can’t reach its data. You’ll use it in Chapter 29.

### CHECKPOINT - PAUSE AND THINK

{{picture 23-062-0 | Question: The list query uses AsNoTracking(). What would happen if the page changed a task's Title and called SaveChangesAsync? A) The title is updated. B) Nothing is saved. C) An exception. D) The task is deleted. Note: AsNoTracking objects are Detached: EF Core doesn't watch them, so there is nothing to save.}}

Checkpoint. The list’s query uses `AsNoTracking`. Suppose some code changed one of those tasks’ titles, and called `SaveChangesAsync`. What would happen?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Nothing would be saved, and there would be no error. Objects loaded with `AsNoTracking` aren’t watched, so EF Core has nothing to send. You’ll see this for real in the lab, in a few minutes.

</details>

### Adding a task: CreatedOn is filled in

{{picture 23-063-0 | Adding a task: CreatedOn is filled in. Screenshot. Chromium TaskFlow /tasks/5, just added; TaskFlow (dev) Home My tasks About task 1 due in the next 2 days; Book dentist; Priority Low; Due No due date Status To do; Notes; Added Sun 8 Nov 2026; Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 23}}

Then Chromium added book dentist, with low priority. It got id five, from the database. And its details page shows the new line: added, Sun 8 Nov 2026. For write report, an older row, the same line says: before this was recorded. That’s the NULL, shown honestly.

### Views/Tasks/Details.cshtml: showing a date that may be missing

{{picture 23-064-0 | Views/Tasks/Details.cshtml: showing a date that may be missing. TaskFlow/Views/Tasks/Details.cshtml; <dt class="col-sm-2">Added</dt>; <dd class="col-sm-10">@(Model.CreatedOn?.ToString("ddd d MMM yyyy") ?? "before this was recorded")</dd>}}

Here’s the view code behind that line. Created On is nullable, so the view has to handle both cases. `Model.CreatedOn`, question mark, `.ToString`, with a format: the day, the date, the month, the year. The `?.` means: if Created On is null, don’t call To String, just give null. Then the two question marks, the null-coalescing operator from Chapter 6: if the left side is null, use the right side instead. Before this was recorded.

One line, and the page tells the truth for both new and old tasks. Whenever a column can be NULL, ask yourself what the page should show when it is.

### The INSERT and the UPDATE, with parameters

{{picture 23-065-0 | The INSERT and the UPDATE, with parameters. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console; $ # adding Book dentist; SQL> INSERT INTO "Tasks" ("CreatedOn", "Done", "Due", "Notes", "Priority", "Title"); VALUES (@p0, @p1, @p2, @p3, @p4, @p5); RETURNING "Id"; parameters: (DbType = Date), (DbType = Boolean), @p2='?' (DbType =; Date), @p3='?', @p4='?' (Size = 3), (Size = 12); $ # clicking Done on Write report; SQL> UPDATE "Tasks" AS "t"; SET "Done" = @p; WHERE "t"."Id" = @id; parameters: @p='?' (DbType = Boolean), @id='?' (DbType = Int32)}}

The insert, as EF Core sent it: insert into Tasks, six columns, values at p zero to at p five. Every value is a parameter. Then returning Id: SQLite sends back the id it chose, in the same statement. The values themselves are shown as question marks: EF Core hides them from the log by default, because they might be personal data. And clicking Done on write report: `UPDATE Tasks SET Done = @p WHERE Id = @id`.

One statement, two parameters, exactly what execute update async promised. The SQL injection lesson from the last chapter is handled for you, everywhere, by default.

### Stop. Start. Book dentist is still there.

{{picture 23-066-0 | Stop. Start. Book dentist is still there. Screenshot. Chromium - TaskFlow /tasks, after stopping and starting the app; TaskFlow (dev) Home My tasks About No overdue tasks - due in the next 2 days; My tasks 4 of 5 tasks still to do. Show: Sort by: due date - priority - title; Task Priority Due; Call supplier Mon 9 Nov Done Renew licence Fri 13 Nov Done; Plan team lunch Low Done; Book dentist Done; 2026 - TaskFlow - Privacy - Chapter 23}}

And now the test this whole part of the course has been building towards. I stopped TaskFlow, and started it again. Here’s the list. Five tasks. Book dentist is still there. Write report is still done, at the bottom, crossed out. The menu says no overdue tasks. Compare that with the beginning of the last chapter, where book dentist vanished. The data now lives in a file on disk, and the app is just a way to see and change it. Restarts, new versions, even a computer being switched off: the tasks stay.

### What’s in the file now

{{picture 23-067-0 | What’s in the file now. Text in a terminal window. The text of the lesson describes it.}}

And one last check, with sqlite3, outside the app. Five rows. Write report: done, one. Book dentist: id five, with a CreatedOn date. The four older rows: CreatedOn empty, NULL. Exactly what we expected.

{{picture 23-068-0 | What’s in the file now. Text in a terminal window. The text of the lesson describes it.}}

And the migrations history: both migrations, with the EF Core version that applied them. Every TaskFlow database, on any computer, can now be brought up to date by the app itself.

### Before and after: the two repositories

{{picture 23-069-0 | Before and after: the two repositories. InMemoryTaskRepository EfTaskRepository; Where tasks live; After a restart; Lifetime; Ids; Rules enforced by; Still useful for; a List in the app's memory back to the 4 samples singleton (one list) counted by the repository C# only; fast tests (Chapter 28); taskflow.db, a file on disk; everything is still there; scoped (one context per request); chosen by the database; C# and the database (CHECK, NOT NULL); the real app}}

Let’s compare the two repositories, side by side, now that both exist. Where the tasks live: before, a list in the app’s memory. Now, a file on disk. After a restart: before, back to the four samples. Now, everything is still there. Lifetime: before, a singleton, because there was only one list. Now, scoped, because of the context. Ids: before, the repository counted them itself. Now, the database chooses them, which stays correct even with several visitors adding tasks at the same moment. Rules: before, only the C# validation.

Now, the database checks them too: a priority outside high, medium and low is refused, even if a bug lets it through the form. And the in-memory one is still useful: for automated tests, which should be fast and start from known data each time. Because both implement the same interface, the rest of TaskFlow can’t tell them apart. That’s the payoff of Chapter 21’s design.

### Guided exercise 3: prove the tasks survive

{{picture 23-070-0 | Guided exercise 3: prove the tasks survive. Step Do this You should see; 1 dotnet run; open /tasks the four tasks (or your own); its Details page: Added Sunday 8 2 Add a task, e.g. 'Book dentist November 2026; 3 Watch the console while you add it INS RETURNING 4 Stop the app (Ctrl+C), start it again no 'Applying this time 5 Open /tasks Book dentist is still there; 6 sqlite3 taskflow.db "SELECT Title FROM Tasks" the same rows, outside the app}}

Guided exercise three: prove it yourself. This is the test that matters. Step one: run your TaskFlow, and open the task list. Step two: add a task. Open its details page, and check the added date is today. Step three: while you add it, watch the console. Find the insert statement, and its parameters. Step four: stop the app, with control C, and start it again. This time, there’s no applying migration in the log, because the history table says both are done. Step five: open the list.

Your task is still there. And step six: look at the same rows with sqlite3, outside the app. If your task is missing after a restart, check two things. Is `Program.cs` registering EF Task Repository, and not the in-memory one? And does your Add Async call Save Changes Async? You’ll recognise that second mistake in the lab shortly.

### TaskFlow now: how the pieces fit

{{picture 23-071-0 | TaskFlow now: how the pieces fit. TasksController ITaskRepository EfTaskRepository async actions, await the interface: unchanged idea LINQ, SaveChangesAsync; At startup taskflow.db TaskFlowDbContext MigrateAsync, samples if empty SQLite file: Tasks + history scoped, one per request}}

Here’s TaskFlow’s structure now, in one picture, before we go to the lab. The controller, with its asynchronous actions. It only knows the interface, `ITaskRepository`. Which is implemented by EF Task Repository, using LINQ and Save Changes. Which uses the context, one per request. Which sends SQL to the database file. And at startup, before any request, Migrate Async brings the file up to date, and adds the samples if it’s empty. Each piece has one job, and each could be replaced without the others noticing.
