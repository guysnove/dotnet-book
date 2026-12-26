---
chapter: 30
lesson: 3
---

# Step 3: the repository

### What the app needs: IStepRepository

{{code 30/TaskFlow/Services/IStepRepository.cs 1-15}}

Step three: the repository. As in Chapter 21, first the interface: what the app needs, in plain words. Get the steps of a task. Find one step. Add a step. Toggle a step: done becomes not done, and not done becomes done. And delete a step. Notice: every method takes the task’s id. A step is always reached through its task, exactly as the addresses do. And many methods return null, for: there’s no such task or step, of yours. The caller turns that into a 404.

### The rule, in one place: MySteps()

{{code 30/TaskFlow/Services/EfStepRepository.cs 20-31}}

Here’s the most important code in the feature. `MySteps`: the starting point of every query. Steps, where the step’s task item’s user id is the signed-in user’s id. Steps don’t have a user id of their own; they don’t need one. `s.TaskItem` dot `userId` follows the navigation property, and Entity Framework turns it into a join with the Tasks table. You’ll see that SQL in a moment. And `TaskIsMineAsync`: does a task with this id exist, belonging to this user? `AnyAsync` asks the database a yes or no question, without loading the task.

Why does this matter so much? Because in Chapter 25’s case study, one missing condition let anyone read anyone’s tasks. Putting the rule in one method, used by every query, means you can’t forget it in one place.

### Reading and adding

{{code 30/TaskFlow/Services/EfStepRepository.cs 33-48}}

Get for task: if the task isn’t mine, null. Otherwise, my steps for that task, ordered by position. Why check the task separately? To tell apart two answers: your task with no steps yet, which is an empty list, and someone else’s task, which is null, and becomes a 404. Find: one step, by its id and its task’s id, through `MySteps`.

{{code 30/TaskFlow/Services/EfStepRepository.cs 48-63}}

And add: check the task, then find the highest position so far. `MaxAsync` of an int with a question mark returns null when there are no steps yet, and the `??` operator turns that into zero. So the first step gets position one. The text is trimmed, so spaces typed by accident don’t end up in the database.

### A question worth asking: two adds at the same moment?

{{picture 30-061-0 | A question worth asking: two adds at the same moment? Two requests read "highest position = 4" at the same time — both new steps get position 5. Result: two steps with equal positions; their order is undecided. Annoying, not dangerous — so it's accepted, and written down.}}

A question a good reviewer would ask about `AddAsync`. What if two requests add a step to the same task at exactly the same moment? Both read: the highest position is four. Both save position five. The result: two steps with the same position, so their order isn’t defined. That’s annoying, but not dangerous: no data is lost, and nobody sees someone else’s steps. For a personal checklist, where one person adds steps by hand, it’s very unlikely.

So it’s accepted, consciously, and noted. If it ever mattered, a unique index on task and position would make the second save fail, and the code could retry. Knowing the weak spots of your own code, and deciding about them on purpose, is part of the job.

### Ticking and removing

{{code 30/TaskFlow/Services/EfStepRepository.cs 66-81}}

Toggle: find the step, through `MySteps`, flip Done, with the not operator, and save. Entity Framework notices which property changed, and updates only that column.

{{code 30/TaskFlow/Services/EfStepRepository.cs 69-84}}

And delete, with `ExecuteDeleteAsync`, the sister of the Execute Update Async that marks a task done in the task repository: one delete statement, sent straight to the database, without loading the step first. It returns how many rows were deleted: one means it worked; zero means there was no such step, of yours.

### Two ways to change data with EF Core

{{picture 30-064-0 | Two ways to change data with EF Core. Load, change, SaveChanges; ToggleAsync; a SELECT, then an UPDATE EF tracks what changed the changed entity can be returned; concurrency tokens are checked; ExecuteUpdate ExecuteDelete; DeleteAsync; one statement, nothing loaded fast, even for many rows returns only a row count; tracked entities aren't updated; Toggle needs the step afterwards (the API returns it), so it loads it. Delete only needs "did it work?".}}

You’ve now seen both ways of changing data with `EntityFrameworkCore`. Let’s compare them. Load, change, save changes: a select, then an update. EF tracks what changed, and you have the changed object afterwards. Toggle uses it, because the API returns the step’s new state. Execute update and execute delete: one statement, nothing loaded, fast even for thousands of rows. But all you get back is a number of rows. So the choice follows from what you need afterwards. Toggle needs the step. Delete only needs to know whether it worked.

### One tick, from click to page

{{picture 30-065-0 | One tick, from click to page. A picture. The text of the lesson describes it.}}

Let’s follow one tick all the way, because it uses almost every chapter of the course. Ana clicks the circle next to buy boxes. Her browser posts the little form: `/tasks/5/steps/1/toggle`, with the hidden anti-forgery token. The middleware: authentication reads her cookie, and now the request belongs to Ana. The rate limiter counts it. Routing picks Steps Controller’s toggle action, and the anti-forgery filter checks the token. `ToggleAsync` runs the select, joined with Tasks, filtered by Ana’s id. Save changes sends one update.

The action answers 302, to the task’s page, at the checklist. The browser follows it with a get. `FindAsync` loads the task, its project, and its steps, in order. And the details view, with the `_steps` partial, draws a tick, and one of four steps done. About ten chapters of the course, in less than a tenth of a second.

### The SQL behind one tick

{{picture 30-066-0 | The SQL behind one tick. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, Development, Ana ticks "Buy boxes"; $ # SELECT: find the step, only through my tasks; SELECT "s"."Id", "s"."Done", "s"."Position", "s"."TaskItemId", "s"."Text"; FROM "Steps" AS "s"; INNER JOIN "Tasks" AS "t" ON "S"."TaskItemId" = "t"."Id"; WHERE "t"."UserId" = @userId AND "s"."Id" = @stepId AND "s"."TaskItemId" = @taskId; -- parameters: @userId='?' (DbType = Int32), @stepId='?' (DbType = Int32), @taskId='?'; (DbType = Int32) … The picture shows more.}}

{{picture 30-066-1 | Question: Ben sends a toggle for Ana's step, through MySteps(). What does the SELECT return? A) Ana's step. B) No row: the WHERE needs Ben's user id on the task. C) An error. D) All of Ana's steps.}}

Here’s the real SQL, from TaskFlow’s console in Development, when Ana ticked buy boxes. First, the select. Look for the inner join with Tasks, on the task’s id. And the where clause: the step’s id, the task’s id, and the task’s user id, all three as parameters. That’s `MySteps`, turned into SQL. Then the update: one column, Done, for one row, by its id. Entity Framework only sends what changed.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-067-0 | Question: Ben sends a toggle for Ana's step, through MySteps(). What does the SELECT return? A) Ana's step. B) No row: the WHERE needs Ben's user id on the task. C) An error. D) All of Ana's steps. Note: The user id is part of the WHERE: no row matches, so ToggleAsync returns null > 404.}}

A checkpoint. Ben sends a toggle for Ana’s step. What does the select return?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. No row. The where clause requires the task’s user id to be Ben’s id, and Ana’s task has Ana’s id. So the select finds nothing, toggle returns null, and the controller answers 404. Nothing is updated.

</details>

### The task list: one query, not one per task

{{picture 30-068-0 | The task list: one query, not one per task. Text in a terminal window. The text of the lesson describes it.}}

And here’s the query behind the task list, now that it includes the steps. One query, with two left joins: one to Projects, one to Steps. Left join, because a task with no project, or no steps, must still appear. Entity Framework then groups the rows back into tasks, each with its list of steps. A task with four steps comes back as four rows, which EF turns into one task object. The alternative, one extra query per task to fetch its steps, is a classic performance mistake called N plus one. Include avoids it.

### Is loading every step just to count them wasteful?

{{picture 30-069-0 | Is loading every step just to count them wasteful? Include(t > t.Steps); what TaskFlow does; simple: StepProgress() works everywhere; loads every step's text, too; fine for dozens of steps per user; the same code for the page and the list; Count in the database a projection; Select(t > new {t, Done = t.Steps.Count(s > s.Done), only two numbers per task better for thousands of steps; more code: a separate view model; Start simple. Measure. Optimise when the numbers say so — not before.}}

{{picture 30-069-1 | Question: Why does MySteps() join the Tasks table? A) Steps have no Text without it. B) Steps have no UserId: the owner is found through the task. C) SQLite requires joins. D) To sort the steps.}}

A fair review question: the list only needs two numbers per task. Isn’t loading every step’s text wasteful? Including the steps is simple: `StepProgress` works the same everywhere. It does load every step’s text, which is fine for the dozens of steps a person typically has. The alternative: ask the database to count, with a projection, a Select that builds just the numbers you need. Only two numbers per task cross the wire. Better for thousands of steps, but more code, and a separate view model.

The professional answer: start simple, measure, and optimise when the numbers say so. The request timing middleware from Chapter 21 already logs how long each page takes. If the task list ever gets slow, you’ll see it there first.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-070-0 | Question: Why does MySteps() join the Tasks table? A) Steps have no Text without it. B) Steps have no UserId: the owner is found through the task. C) SQLite requires joins. D) To sort the steps. Note: Ownership lives on the task; the join reaches it.}}

A checkpoint. Why does the query for `MySteps` join the Tasks table?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Steps don’t store a user id. A step’s owner is its task’s owner, so the query must reach the task to check it. One fact, stored in one place.

</details>

### One change to the task repository

{{code 30/TaskFlow/Services/EfTaskRepository.cs 34-49}}

One more change, in the existing task repository. The task list needs each task’s steps, to show the progress. So Get All Async now includes them: Include `t.Steps`, next to Include `t.Project`. And `FindAsync`, for a task’s page, includes the steps sorted by position. You can put `OrderBy` inside an Include: that’s called a filtered include. Remember this Include. In the case study, you’ll see what happens without it: no error at all, just a feature that silently doesn’t work.

### Registering it: a one-line diff

{{picture 30-072-0 | Registering it: a one-line diff. Real output - .NET SDK 10.0.114 git diff, before the commit; $ git diff -U1 TaskFlow/Program.cs; diff --git a/TaskFlow/Program.cs b/TaskFlow/Program.cs; index 25b6181..c046073 100644; --- a/TaskFlow/Program.cs; +++ b/TaskFlow/Program.cs; @@ -33,2 +33,3 @@ builder.Services.AddScoped<ITaskRepository, EfTaskRepository>(); builder.Services.AddScoped<IProjectRepository, EfProjectRepository>(); // Chapter 24; builder.Services.AddScoped<IStepRepository, EfStepRepository>(); // Chapter 30}}

{{picture 30-072-1 | Question: Why is EfStepRepository registered with AddScoped, not AddSingleton? A) Singletons are slower. B) It uses the DbContext and the current user which belong to one request. C) AddSingleton doesn't work with interfaces. D) Scoped is the default.}}

And the repository must be registered with dependency injection. Here’s the change as Git shows it, with git diff. Lines starting with a plus were added. One line: add scoped, `IStepRepository`, `EfStepRepository`. Scoped, like the DbContext it uses, as you learned in Chapter 21. Reading your own diff before every commit is a great habit. It’s the cheapest code review there is: you’ll often spot a debugging line you forgot to remove, or a change you didn’t mean to make.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-073-0 | Question: Why is EfStepRepository registered with AddScoped, not AddSingleton? A) Singletons are slower. B) It uses the DbContext and the current user, which belong to one request. C) AddSingleton doesn't work with interfaces. D) Scoped is the default. Note: A singleton would keep one DbContext and one 'current user' for every request: Chapter 21's captive dependency.}}

A checkpoint. Why add scoped, and not add singleton?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The repository uses the DbContext and the current user, and both belong to one request. A singleton would keep the first ones forever, for every visitor. In Development, ASP.NET Core would refuse to start, as you saw in Chapter 21.

</details>
