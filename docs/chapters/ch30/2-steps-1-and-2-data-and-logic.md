---
chapter: 30
lesson: 2
---

# Steps 1 and 2: data and logic

## Step 1: the data {: data-t="1815" }

### A new entity: TaskStep

{{code 30/TaskFlow/Models/TaskStep.cs 1-14}}

Step one of the work: the data. A new class, `TaskStep`, in the Models folder. Each property becomes a column of the Steps table, exactly as designed. Id, Text, Done, and Position. Then the relationship, in two parts, as in Chapter 24. `TaskItemId` is the foreign key. It’s an int, not a nullable int: a step can’t exist without a task. Compare task item’s Project Id, which is nullable, because a task may have no project.

And `TaskItem` is the navigation property: the task this step belongs to, as an object. You’ll use it in a query soon, to ask: whose task is this step on?

### The other side: a task’s Steps

{{code 30/TaskFlow/Models/TaskItem.cs 22-26}}

On the other side, `TaskItem` gets a list of steps. One task, many steps. Equals new: the list starts empty, never null, so code like `Steps.Count` always works. That small detail will matter for the progress text.

### The rules, in the DbContext

{{code 30/TaskFlow/Data/TaskFlowDbContext.cs 66-75}}

In the DbContext, a new DbSet called Steps, not shown here, and the rules, in On Model Creating. Text is required, with a maximum length of 120. The relationship: each step has one task item, each task has many steps, joined by `TaskItemId`. On delete, cascade: deleting a task deletes its steps. Compare tasks and projects, which use restrict: a project with tasks can’t be deleted at all. Different relationships, different rules. A step makes no sense without its task; a task makes sense without its project.

And an index on `TaskItemId` and Position together, because the most common question will be: this task’s steps, in order. An index makes that fast, even with many thousands of steps.

### What happens to the steps when a task is deleted?

{{picture 30-038-0 | What happens to the steps when a task is deleted? OnDelete(...); What the database does; Fits when... Cascade; Restrict; SetNull; NoAction; deletes the steps too; refuses to delete the task; keeps the steps, with = NULL; like Restrict in most databases; the children make no sense alone (steps); children must be dealt with first (projects' tasks); children can live alone (needs int?); you handle it in code}}

On delete has four common choices. Choosing one is a business decision, not a technical one. Cascade: delete the task, and the database deletes its steps. Right when the children make no sense on their own, like steps. Restrict: the database refuses to delete a task that still has steps. That’s what TaskFlow does for projects with tasks: you must move or delete the tasks first. Set null: keep the steps, but with an empty foreign key. Only possible with a nullable int, and only sensible when children can live alone. No action: in most databases, the same effect as restrict, and the code is expected to handle it. If you’re unsure, ask the person who owns the feature: what should happen to the steps?

### CHECKPOINT - PAUSE AND THINK

{{picture 30-039-0 | Question: A project is deleted. TaskFlow's tasks use Restrict for their project. What happens if the project still has tasks? A) The tasks are deleted too. B) The tasks lose their project. C) The delete is refused. D) Nothing: the project stays and the tasks stay. Note: Restrict: the database refuses, and TaskFlow's delete page explains why (Chapter 24).}}

A checkpoint. A project is deleted. Tasks use restrict for their project. What happens if the project still has tasks?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. The delete is refused. TaskFlow checks first and shows a friendly message, as you built in Chapter 24 and the database’s rule is the safety net underneath.

</details>

### What Git sees so far

{{picture 30-040-0 | What Git sees so far. Real output - .NET SDK 10.0.114 - in the repository; $ git status --short; M TaskFlow/Data/TaskFlowDbContext.cs; M TaskFlow/Models/TaskItem.cs; ?? TaskFlow/Models/TaskStep.cs}}

A quick look at what Git sees. Git status, `--short`: M means modified, two question marks mean a new file Git doesn’t track yet. Two changed files, and one new one. That’s the whole model change, so far, and it’s easy to check before going further.

### The migration

{{picture 30-041-0 | The migration. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 in TaskFlow; $ dotnet ef migrations add AddTaskSteps; Build started... Build succeeded. Done. To undo this action, use migrations remove'; $ git status --short; M TaskFlow/Data/TaskFlowDbContext.cs; M TaskFlow/Models/TaskItem.cs; ?? TaskFlow/Migrations/20261108201139_AddTaskSteps.Designer.cs; ?? TaskFlow/Migrations/20261108201139_AddTaskSteps.cs; ?? TaskFlow/Models/TaskStep.cs}}

Now the migration, as in Chapter 23. Dotnet ef migrations add, and a name that says what it does: `AddTaskSteps`. EF Core compares the model, your classes and rules, with its last snapshot, and writes the difference as code. Git status again: two new files in Migrations, the migration and its designer file, and the model snapshot, modified. All of them belong in the commit. A migration that’s on your computer but not in Git is a classic way to break everyone else’s copy.

### What EF Core wrote

{{code 30/TaskFlow/Migrations/20261108192424_AddTaskSteps.cs 17-31}}

Always read a migration before you apply it. Here’s the Up method. Create table Steps, with the five columns, and their types for SQLite: integer and text. Text has a max length of 120, and isn’t nullable. The foreign key, to `Tasks.Id`, with on delete: cascade.

{{code 30/TaskFlow/Migrations/20261108192424_AddTaskSteps.cs 23-38}}

And the index. One more thing to check: nothing here touches the existing tables. Adding a table is the safest kind of migration: existing data isn’t changed at all. That will matter when we deploy.

### And the Down method?

{{picture 30-044-0 | And the Down method? Down undoes Up: here, DropTable("Steps"). It runs when you go back to an earlier migration: dotnet ef database update AddUsers. Every step is deleted with the table.}}

Every migration also has a Down method, which undoes Up. Here, it’s one line: `DropTable`, Steps. Down runs when you ask to go back to an earlier migration, for example with dotnet ef database update, followed by the name of the migration to return to: `AddUsers`. Be careful: dropping the table deletes every step in it. Down methods are handy on your computer. On a server with real data, a backup is the safer way back, as you’ll see in the deployment.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-045-0 | Question: Why read a migration before applying it? A) To make it faster. B) To check it does only what you intended — especially nothing destructive. C) EF Core requires it. D) To translate it.}}

A checkpoint. Why read a migration before applying it?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-045-2 | Question: Why read a migration before applying it? A) To make it faster. B) To check it does only what you intended — especially nothing destructive. C) EF Core requires it. D) To translate it. Note: A migration is code that changes production data's shape.}}

B. To check it does only what you intended. EF Core writes what the model’s differences imply, and a renamed property, for example, can come out as a dropped column and a new one, which loses data. Reading takes a minute.

</details>

### The exact SQL, before it ever runs

{{picture 30-046-0 | The exact SQL, before it ever runs. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script; $ dotnet ef migrations script AddUsers AddTaskSteps; BEGIN TRANSACTION; CREATE TABLE "Steps" (; "Id" INTEGER NOT NULL CONSTRAINT PRIMARY KEY AUTOINCREMENT, "Text" TEXT NOT NULL, "Done" INTEGER NOT NULL, "Position" INTEGER NOT NULL, "TaskItemId" INTEGER NOT NULL, CONSTRAINT "FK_Steps_Tasks_TaskItemId" FOREIGN KEY ("TaskItemId") REFERENCES; ("Id") ON DELETE CASCADE; CREATE INDEX ON "Steps" ("TaskItemId", "Position") … The picture shows more.}}

You can also see the exact SQL a migration will run, without running it. Dotnet ef migrations script, from `AddUsers`, the previous migration, to `AddTaskSteps`. It’s wrapped in a transaction: begin transaction, then create table, with the foreign key and `onDelete` cascade, `CreateIndex`, a row in the EF migrations history table, so EF knows this migration has been applied, and commit. If any part fails, none of it happens. On a real project, someone often reviews this SQL before it touches the production database.

### What if you forget the migration?

{{picture 30-047-0 | What if you forget the migration? Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - a copy without AddTaskSteps (a deliberate mistake); $ dotnet ef migrations has-pending-model-changes; Changes have been made to the model since the last migration. Add a new migration. $ dotnet run; Unhandled exception. System.InvalidOperationException: An error was generated for warning; 'Microsoft.EntityFrameworkCore.Migrations.PendingModelChangesWarning': The model for; context 'TaskFlowDbContext' has pending changes. Add a new migration before updating the … The picture shows more.}}

What happens if you change the model and forget the migration? I made that mistake on purpose, in a copy: the new classes, but no migration. First, a command made for exactly this question: dotnet ef migrations has pending model changes. It compares the model with the last migration, and answers: changes have been made to the model since the last migration; add a new migration. It also ends with an exit code of one, an error, so a continuous integration build can run it, and fail, before the mistake reaches anyone.

And if you run the app anyway: it refuses to start. Since EF Core nine, Migrate Async throws an exception when the model has changes that no migration covers: `PendingModelChangesWarning`, add a new migration before updating the database. That’s a good failure: loud, immediate, on your computer, with the fix written in the message. Much better than a server that starts, and then fails on the first request that touches the Steps table.

### Safe and risky migrations

{{picture 30-048-0 | Safe and risky migrations. Change Old code + new database Risk; Add a table (this chapter) works: the old code ignores it low; Add a nullable column works low; Add a required column INSERTs fall without a medium; Rename a column old code's queries fail high; Drop a column or table data is gone for good highest: backup first}}

Not all migrations are equal. Here’s a guide to how risky each kind is, judged by one question: can the old version of the app still work with the new database? Adding a table, like ours: the old code doesn’t know it exists, and simply ignores it. You’ll see that proven during the deployment. Adding a nullable column: also safe, for the same reason. Adding a required column: the old code’s inserts don’t fill it, so they fail, unless the column has a default value. Renaming a column: the old code still asks for the old name, and every query fails.

And dropping a column or a table: the data is gone. No rollback brings it back, except a backup. Teams often split risky changes into several safe deployments: add the new column, copy the data, switch the code, and only much later remove the old column.

## Step 2: logic, test first {: data-t="2409" }

### The one piece of pure logic

{{picture 30-049-0 | The one piece of pure logic. "2 of 4 steps done" — or nothing at all, when a task has no steps. No database, no web page: just a task and its list. The perfect candidate for a unit test, written first.}}

Step two: the logic. Most of this feature is plumbing: moving data between the database, the pages and the API. But there’s one piece of pure logic: the progress text. Two of four steps done, or nothing at all when a task has no steps. It needs no database and no web page, just a task and its list of steps. That makes it the perfect candidate for test-driven development, from Chapter 28: write the test first, watch it fail, then write just enough code to pass.

### The tests, before the method exists

{{code 30/TaskFlow.Tests/Unit/StepProgressTests.cs 9-24}}

Here are the tests, written before the method existed. Three facts, three examples. One: a task with no steps has no progress: null. The list shows nothing extra for it. Two: two of three steps done. The steps are built in memory, in the test: no database needed.

{{code 30/TaskFlow.Tests/Unit/StepProgressTests.cs 18-33}}

Three: none done, which must say zero of one, not nothing. Writing the tests first forced a decision: what exactly should the text be in each case? That decision is a design decision, made before any code exists.

### Red: it doesn’t even compile

{{picture 30-052-0 | Red: it doesn’t even compile. Real output - .NET SDK 10.0.114 - dotnet test, before StepProgress() exists; $ dotnet test; TaskF Low. Tests/Unit/StepProgressTests.cs(12,26): error CS1061: 'TaskItem' does not contain a; definition for 'StepProgress' and no accessible extension method 'StepProgress' accepting; a first argument of type 'TaskItem' could be found (are you missing a using directive or; an assembly reference?) [TaskFlow. Tests/Unit/StepProgressTests.cs(23,48): error CS1061: 'TaskItem' does not contain a … The picture shows more.}}

Red. In C#, red often means: it doesn’t compile. 3 errors, one for each line that calls `StepProgress`: `TaskItem` does not contain a definition for `StepProgress`. That’s a perfectly good red. The test describes a method that doesn’t exist yet, and the compiler confirms it. Now we write the method, and nothing more.

### Green: the method

{{code 30/TaskFlow/Models/TaskItem.cs 40-49}}

Here’s `StepProgress`, on task item. No steps: return null. Otherwise, count the done ones with the LINQ method Count, and a condition, from Chapter 9, and build the text with string interpolation. The return type is string, with a question mark: it may be null. The compiler will now remind everyone who calls it to handle that case. One honest note: two of one steps would read better as step, singular, for one step. That’s an exercise for you: write the failing test first.

### Green

{{picture 30-054-0 | Green. Real output - .NET SDK 10.0.114 - only these tests; $ dotnet test --filter StepProgress; Passed! Failed: 0, Passed: 3, Skipped: 0, Total: 3, Duration: 177 ms - TaskFlow.Tests.d1l (net10.0)}}

Green. `--filter` `StepProgress` runs only the tests whose names contain those words: three passed. Then the whole suite, and a commit: `StepProgress`, written test-first. Each commit is a small, working step you can go back to.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-055-0 | Question: Why does StepProgress() return null for a task without steps, instead of "O of O steps done"? A) null is faster. B) So the page can show nothing at all for those tasks. C) C# can't divide by zero. D) The database requires it. Note: Most tasks have no steps: the list would be cluttered with '0 of 0'.}}

A checkpoint. Why does `StepProgress` return null for a task without steps, instead of zero of zero steps done?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. So the pages can show nothing at all for those tasks. Most tasks have no steps. A list full of zero of zero steps done would be noise. And no division happens here, so C. isn’t the reason.

</details>

### Test first — always?

{{picture 30-056-0 | Test first — always? Test first works best for... pure logic; rules with clear inputs and outputs StepProgress(), IsOverdue(), IsDueSoon() bugs: write the failing test, then fix; run, easy to read; Test soon after works for... plumbing; wiring: controllers, views, the API things you shape as you build them integration tests, once the shape exists; but before the commit that says "done"; In this chapter: unit test first for the logic; integration tests right after the pages and API. Both before merging.}}

Should you always write the test first? In practice, it depends on the code. Test first works best for pure logic: clear inputs and outputs, like `StepProgress`, `IsOverdue` and `IsDueSoon`. And for bugs: write the failing test, then fix. You’ll see that with problem four. For plumbing, controllers, views and the API, many developers shape the code first, and write the integration tests right after, once the shape exists. That’s what this chapter did. The rule that matters: the tests exist before anyone says done, and certainly before the merge.
