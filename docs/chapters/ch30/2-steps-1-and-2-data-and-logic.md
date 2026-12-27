---
chapter: 30
lesson: 2
---

# Steps 1 and 2: data and logic

## Step 1: the data {: data-t="1815" }

### A new entity: TaskStep

{{code 30/TaskFlow/Models/TaskStep.cs 1-14}}

Step one of the work: the data. A new class, `TaskStep`, in the `Models` folder. Each property becomes a column of the `Steps` table, exactly as designed. `Id`, `Text`, `Done`, and `Position`. Then the relationship, in two parts, as in Chapter 24. `TaskItemId` is the foreign key. It’s an `int`, not a nullable `int?`: a step can’t exist without a task. Compare `ProjectId` in `TaskItem`, which is nullable, because a task may have no project.

And `TaskItem` is the navigation property: the task this step belongs to, as an object. You’ll use it in a query soon, to ask: whose task is this step on?

### The other side: a task’s Steps

{{code 30/TaskFlow/Models/TaskItem.cs 22-26}}

On the other side, `TaskItem` gets a list of steps. One task, many steps. `= new()` means that the list starts empty, never `null`, so code like `Steps.Count` always works. That small detail will matter for the progress text.

### The rules, in the DbContext

{{code 30/TaskFlow/Data/TaskFlowDbContext.cs 66-75}}

In the `DbContext`, a new `DbSet` called `Steps`, not shown here, and the rules, in `OnModelCreating`. `Text` is required, with a maximum length of 120. The relationship: each step has one task item, each task has many steps, joined by `TaskItemId`. `OnDelete` with `Cascade`: deleting a task deletes its steps. Compare tasks and projects, which use `Restrict`: a project with tasks can’t be deleted at all. Different relationships, different rules. A step makes no sense without its task; a task makes sense without its project.

And an index on `TaskItemId` and `Position` together, because the most common question will be: this task’s steps, in order. An index makes that fast, even with many thousands of steps.

### What happens to the steps when a task is deleted?

| OnDelete(…) | What the database does | Fits when… |
| --- | --- | --- |
| Cascade | deletes the steps too | the children make no sense alone (steps) |
| Restrict | refuses to delete the task | children must be dealt with first (projects’ tasks) |
| SetNull | keeps the steps, with TaskItemId = NULL | children can live alone (needs `int?`) |
| NoAction | like Restrict in most databases | you handle it in code |

`OnDelete` has four common choices. Choosing one is a business decision, not a technical one. `Cascade`: delete the task, and the database deletes its steps. Right when the children make no sense on their own, like steps. `Restrict`: the database refuses to delete a task that still has steps. That’s what TaskFlow does for projects with tasks: you must move or delete the tasks first. `SetNull`: keep the steps, but with an empty foreign key. Only possible with a nullable `int?`, and only sensible when children can live alone. `NoAction`: in most databases, the same effect as `Restrict`, and the code is expected to handle it. If you’re unsure, ask the person who owns the feature: what should happen to the steps?

### Quick check

{{ask ch30-q21}}

### What Git sees so far

```text
$ git status --short
 M TaskFlow/Data/TaskFlowDbContext.cs
 M TaskFlow/Models/TaskItem.cs
?? TaskFlow/Models/TaskStep.cs
```

A quick look at what Git sees. In `git status --short`, `M` means modified, and `??` means a new file Git doesn’t track yet. Two changed files, and one new one. That’s the whole model change, so far, and it’s easy to check before going further.

### The migration

```text
$ dotnet ef migrations add AddTaskSteps
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
$ git status --short
 M TaskFlow/Data/TaskFlowDbContext.cs
 M TaskFlow/Migrations/TaskFlowDbContextModelSnapshot.cs
 M TaskFlow/Models/TaskItem.cs
?? TaskFlow/Migrations/20261108201139_AddTaskSteps.Designer.cs
?? TaskFlow/Migrations/20261108201139_AddTaskSteps.cs
?? TaskFlow/Models/TaskStep.cs
```

Now the migration, as in Chapter 23. `dotnet ef migrations add`, and a name that says what it does: `AddTaskSteps`. EF Core compares the model, your classes and rules, with its last snapshot, and writes the difference as code. `git status` again: two new files in `Migrations`, the migration and its designer file, and the model snapshot, modified. All of them belong in the commit. A migration that’s on your computer but not in Git is a classic way to break everyone else’s copy.

### What EF Core wrote

{{code 30/TaskFlow/Migrations/20261108192424_AddTaskSteps.cs 17-31}}

Always read a migration before you apply it. Here’s the `Up` method. It creates the table `Steps`, with the five columns, and their types for SQLite: `INTEGER` and `TEXT`. The `Text` column has a maximum length of 120, and isn’t nullable. Then the foreign key, to `Tasks.Id`, with a cascading delete.

{{code 30/TaskFlow/Migrations/20261108192424_AddTaskSteps.cs 23-38}}

And the index. One more thing to check: nothing here touches the existing tables. Adding a table is the safest kind of migration: existing data isn’t changed at all. That will matter when we deploy.

### And the Down method?

> **Down undoes Up: here, `DropTable("Steps")`.**
>
> It runs when you go back to an earlier migration: `dotnet ef database update AddUsers`. Every step is deleted with the table.

Every migration also has a `Down` method, which undoes `Up`. Here, it’s one line: it drops the table `Steps`. `Down` runs when you ask to go back to an earlier migration, for example with `dotnet ef database update`, followed by the name of the migration to return to: `AddUsers`. Be careful: dropping the table deletes every step in it. `Down` methods are handy on your computer. On a server with real data, a backup is the safer way back, as you’ll see in the deployment.

### Quick check

{{ask ch30-q22}}

### The exact SQL, before it ever runs

```text
$ dotnet ef migrations script AddUsers AddTaskSteps
BEGIN TRANSACTION;
CREATE TABLE "Steps" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Steps" PRIMARY KEY AUTOINCREMENT,
    "Text" TEXT NOT NULL,
    "Done" INTEGER NOT NULL,
    "Position" INTEGER NOT NULL,
    "TaskItemId" INTEGER NOT NULL,
    CONSTRAINT "FK_Steps_Tasks_TaskItemId" FOREIGN KEY ("TaskItemId") REFERENCES "Tasks"
      ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_Steps_TaskItemId_Position" ON "Steps" ("TaskItemId", "Position");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261108201139_AddTaskSteps', '10.0.14');

COMMIT;
```

You can also see the exact SQL a migration will run, without running it. You give `dotnet ef migrations script` two names: `AddUsers`, the previous migration, and `AddTaskSteps`. The SQL is wrapped in a transaction: `BEGIN TRANSACTION`, then `CREATE TABLE`, with the foreign key and `ON DELETE CASCADE`, `CREATE INDEX`, a row in the `__EFMigrationsHistory` table, so EF knows this migration has been applied, and `COMMIT`. If any part fails, none of it happens. On a real project, someone often reviews this SQL before it touches the production database.

### What if you forget the migration?

```text
$ dotnet ef migrations has-pending-model-changes
Changes have been made to the model since the last migration. Add a new migration.
$ dotnet run
Unhandled exception. System.InvalidOperationException: An error was generated for warning
  'Microsoft.EntityFrameworkCore.Migrations.PendingModelChangesWarning': The model for
  context 'TaskFlowDbContext' has pending changes. Add a new migration before updating the
  database. See https://aka.ms/efcore-docs-pending-changes. This exception can be suppressed
  or logged by passing event ID 'RelationalEventId.PendingModelChangesWarning' to the
  'ConfigureWarnings' method in 'DbContext.OnConfiguring' or 'AddDbContext'.
```

What happens if you change the model and forget the migration? I made that mistake on purpose, in a copy: the new classes, but no migration. First, a command made for exactly this question: `dotnet ef migrations has-pending-model-changes`. It compares the model with the last migration, and answers that the model has changed, and that you should add a new migration. It also ends with an exit code of 1, an error, so a continuous integration build can run it, and fail, before the mistake reaches anyone.

And if you run the app anyway: it refuses to start. Since EF Core 9, `MigrateAsync` throws an exception when the model has changes that no migration covers. The message names it `PendingModelChangesWarning`, and tells you to add a new migration first. That’s a good failure: loud, immediate, on your computer, with the fix written in the message. Much better than a server that starts, and then fails on the first request that touches the `Steps` table.

### Safe and risky migrations

| Change | Old code + new database | Risk |
| --- | --- | --- |
| Add a table (this chapter) | works: the old code ignores it | low |
| Add a nullable column | works | low |
| Add a required column | old code’s INSERTs fail without a default | medium |
| Rename a column | old code’s queries fail | high |
| Drop a column or table | data is gone for good | highest: backup first |

Not all migrations are equal. Here’s a guide to how risky each kind is, judged by one question: can the old version of the app still work with the new database? Adding a table, like ours: the old code doesn’t know it exists, and simply ignores it. You’ll see that proven during the deployment. Adding a nullable column: also safe, for the same reason. Adding a required column: the old code’s inserts don’t fill it, so they fail, unless the column has a default value. Renaming a column: the old code still asks for the old name, and every query fails.

And dropping a column or a table: the data is gone. No rollback brings it back, except a backup. Teams often split risky changes into several safe deployments: add the new column, copy the data, switch the code, and only much later remove the old column.

## Step 2: logic, test first {: data-t="2409" }

### The one piece of pure logic

> **“2 of 4 steps done”, or nothing at all, when a task has no steps.**
>
> No database, no web page: just a task and its list. The perfect candidate for a unit test, written first.

Step two: the logic. Most of this feature is plumbing: moving data between the database, the pages and the API. But there’s one piece of pure logic: the progress text. “2 of 4 steps done”, or nothing at all when a task has no steps. It needs no database and no web page, just a task and its list of steps. That makes it the perfect candidate for test-driven development, from Chapter 28: write the test first, watch it fail, then write just enough code to pass.

### The tests, before the method exists

{{code 30/TaskFlow.Tests/Unit/StepProgressTests.cs 9-24}}

Here are the tests, written before the method existed. Three facts, three examples. One: a task with no steps has no progress: `null`. The list shows nothing extra for it. Two: “2 of 3 steps done”. The steps are built in memory, in the test: no database needed.

{{code 30/TaskFlow.Tests/Unit/StepProgressTests.cs 18-33}}

Three: none done, which must say “0 of 1 steps done”, not nothing. Writing the tests first forced a decision: what exactly should the text be in each case? That decision is a design decision, made before any code exists.

### Red: it doesn’t even compile

```text
$ dotnet test
TaskFlow.Tests/Unit/StepProgressTests.cs(12,26): error CS1061: 'TaskItem' does not contain a
  definition for 'StepProgress' and no accessible extension method 'StepProgress' accepting
  a first argument of type 'TaskItem' could be found (are you missing a using directive or
  an assembly reference?) [TaskFlow.Tests/TaskFlow.Tests.csproj]
TaskFlow.Tests/Unit/StepProgressTests.cs(23,48): error CS1061: 'TaskItem' does not contain a
  definition for 'StepProgress' … (the same message)
TaskFlow.Tests/Unit/StepProgressTests.cs(31,48): error CS1061: 'TaskItem' does not contain a
  definition for 'StepProgress' … (the same message)
```

Red. In C#, red often means “it doesn’t compile”. 3 errors, one for each line that calls `StepProgress`: `TaskItem` has no definition for it. That’s a perfectly good red. The test describes a method that doesn’t exist yet, and the compiler confirms it. Now we write the method, and nothing more.

### Green: the method

{{code 30/TaskFlow/Models/TaskItem.cs 40-49}}

Here’s `StepProgress`, on `TaskItem`. No steps: return `null`. Otherwise, count the done ones with the LINQ method `Count`, and a condition, from Chapter 9, and build the text with string interpolation. The return type is `string?`, with a question mark: it may be `null`. The compiler will now remind everyone who calls it to handle that case. One honest note: “1 of 1 steps done” would read better with “step”, singular. That’s an exercise for you: write the failing test first.

[Write it here and check it](practice.md#step-progress){ .btn }

### Green

```text
$ dotnet test --filter StepProgress
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3, Duration: 177 ms - TaskFlow.Tests.dll (net10.0)
```

Green. `--filter StepProgress` runs only the tests whose names contain those words: three passed. Then the whole suite, and a commit with the message “StepProgress, written test-first”. Each commit is a small, working step you can go back to.

### Quick check

{{ask ch30-q23}}

### Test first — always?

| What to compare | Test first works best for… | Test soon after works for… |
| --- | --- | --- |
| Kind of code | pure logic | plumbing: controllers, views, the API |
| Shape | clear inputs and outputs | things you shape as you build them |
| Examples | `StepProgress()`, `IsOverdue()`, `IsDueSoon()` | integration tests, once the shape exists |
| Remember | for a bug: write the failing test, then fix | do it before the commit that says “done” |

In this chapter: unit test first for the logic; integration tests right after the pages and API. Both before merging.

Should you always write the test first? In practice, it depends on the code. Test first works best for pure logic: clear inputs and outputs, like `StepProgress`, `IsOverdue` and `IsDueSoon`. And for bugs: write the failing test, then fix. You’ll see that with problem four. For plumbing, controllers, views and the API, many developers shape the code first, and write the integration tests right after, once the shape exists. That’s what this chapter did. The rule that matters: the tests exist before anyone says done, and certainly before the merge.
