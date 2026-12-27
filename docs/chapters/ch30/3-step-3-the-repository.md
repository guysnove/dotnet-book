---
chapter: 30
lesson: 3
---

# Step 3: the repository

### What the app needs: IStepRepository

{{code 30/TaskFlow/Services/IStepRepository.cs 1-15}}

Step three: the repository. As in Chapter 21, first the interface: what the app needs, in plain words. Get the steps of a task. Find one step. Add a step. Toggle a step: done becomes not done, and not done becomes done. And delete a step. Notice: every method takes the task’s id. A step is always reached through its task, exactly as the addresses do. And many methods return `null`, which means “you have no such task or step”. The caller turns that into a 404.

### The rule, in one place: MySteps()

{{code 30/TaskFlow/Services/EfStepRepository.cs 20-31}}

Here’s the most important code in the feature. `MySteps`: the starting point of every query. It keeps only the steps whose task belongs to the signed-in user. Steps don’t have a user id of their own; they don’t need one. `s.TaskItem.UserId` follows the navigation property, and Entity Framework turns it into a join with the `Tasks` table. You’ll see that SQL in a moment. And `TaskIsMineAsync`: does a task with this id exist, belonging to this user? `AnyAsync` asks the database a yes or no question, without loading the task.

Why does this matter so much? Because in Chapter 25’s case study, one missing condition let anyone read anyone’s tasks. Putting the rule in one method, used by every query, means you can’t forget it in one place.

### Reading and adding

{{code 30/TaskFlow/Services/EfStepRepository.cs 33-48}}

`GetForTaskAsync`: if the task isn’t mine, it returns `null`. Otherwise, my steps for that task, ordered by position. Why check the task separately? To tell apart two answers: your task with no steps yet, which is an empty list, and someone else’s task, which is `null`, and becomes a 404. `FindAsync`: one step, by its id and its task’s id, through `MySteps`.

{{code 30/TaskFlow/Services/EfStepRepository.cs 48-63}}

And `AddAsync`: check the task, then find the highest position so far. `MaxAsync` of an `int?` returns `null` when there are no steps yet, and the `??` operator turns that into zero. So the first step gets position 1. The text is trimmed, so spaces typed by accident don’t end up in the database.

### A question worth asking: two adds at the same moment?

> **Two requests read “highest position = 4” at the same time, and both new steps get position 5.**
>
> Result: two steps with equal positions; their order is undecided. Annoying, not dangerous. So it’s accepted, and written down.

A question a good reviewer would ask about `AddAsync`. What if two requests add a step to the same task at exactly the same moment? Both read that the highest position is 4. Both save position 5. The result: two steps with the same position, so their order isn’t defined. That’s annoying, but not dangerous: no data is lost, and nobody sees someone else’s steps. For a personal checklist, where one person adds steps by hand, it’s very unlikely.

So it’s accepted, consciously, and noted. If it ever mattered, a unique index on task and position would make the second save fail, and the code could retry. Knowing the weak spots of your own code, and deciding about them on purpose, is part of the job.

### Ticking and removing

{{code 30/TaskFlow/Services/EfStepRepository.cs 66-81}}

`ToggleAsync`: find the step, through `MySteps`, flip `Done`, with the `!` operator, and save. Entity Framework notices which property changed, and updates only that column.

{{code 30/TaskFlow/Services/EfStepRepository.cs 69-84}}

And `DeleteAsync`, with `ExecuteDeleteAsync`, the sister of the `ExecuteUpdateAsync` that marks a task done in the task repository: one delete statement, sent straight to the database, without loading the step first. It returns how many rows were deleted: 1 means it worked; 0 means you have no such step.

[Write it here and check it](practice.md#steps-repository){ .btn }

### Two ways to change data with EF Core

| What to compare | Load, change, SaveChanges | ExecuteUpdate / ExecuteDelete |
| --- | --- | --- |
| Used in | `ToggleAsync` | `DeleteAsync` |
| SQL | a SELECT, then an UPDATE | one statement, nothing loaded |
| Good at | EF tracks what changed | fast, even for many rows |
| You get back | the changed entity | only a row count |
| Watch out | concurrency tokens are checked | tracked entities aren’t updated |

Toggle needs the step afterwards (the API returns it), so it loads it. Delete only needs “did it work?”.

You’ve now seen both ways of changing data with Entity Framework Core. Let’s compare them. Load, change, `SaveChangesAsync`: a `SELECT`, then an `UPDATE`. EF tracks what changed, and you have the changed object afterwards. Toggle uses it, because the API returns the step’s new state. `ExecuteUpdateAsync` and `ExecuteDeleteAsync`: one statement, nothing loaded, fast even for thousands of rows. But all you get back is a number of rows. So the choice follows from what you need afterwards. Toggle needs the step. Delete only needs to know whether it worked.

### One tick, from click to page

1. **Click the ○ button:** POST /tasks/5/steps/1/toggle.
2. **Middleware:** cookie → Ana; rate limits.
3. **Routing + anti-forgery:** StepsController.Toggle, token OK.
4. **ToggleAsync:** SELECT … JOIN Tasks … UserId.
5. **SaveChanges:** UPDATE Steps SET Done.
6. **302 → /tasks/5#steps:** Post/Redirect/Get.
7. **GET /tasks/5:** FindAsync, with the steps.
8. **Details + _Steps:** ✓ and “1 of 4 steps done”.

Let’s follow one tick all the way, because it uses almost every chapter of the book. Ana clicks the circle next to “Buy boxes”. Her browser posts the little form: `/tasks/5/steps/1/toggle`, with the hidden anti-forgery token. The middleware: authentication reads her cookie, and now the request belongs to Ana. The rate limiter counts it. Routing picks the `Toggle` action of `StepsController`, and the anti-forgery filter checks the token. `ToggleAsync` runs the `SELECT`, joined with `Tasks`, filtered by Ana’s id. `SaveChangesAsync` sends one `UPDATE`.

The action answers 302, to the task’s page, at the checklist. The browser follows it with a GET. `FindAsync` loads the task, its project, and its steps, in order. And the `Details` view, with the `_Steps` partial, draws a tick, and “1 of 4 steps done”. About ten chapters of the book, in less than a tenth of a second.

### The SQL behind one tick

```text
# SELECT: find the step, only through my tasks
SELECT "s"."Id", "s"."Done", "s"."Position", "s"."TaskItemId", "s"."Text"
FROM "Steps" AS "s"
INNER JOIN "Tasks" AS "t" ON "s"."TaskItemId" = "t"."Id"
WHERE "t"."UserId" = @userId AND "s"."Id" = @stepId AND "s"."TaskItemId" = @taskId
LIMIT 1
-- parameters: @userId='?' (DbType = Int32), @stepId='?' (DbType = Int32), @taskId='?'
  (DbType = Int32)
# UPDATE: one column
UPDATE "Steps" SET "Done" = @p0
WHERE "Id" = @p1
RETURNING 1;
-- parameters: @p1='?' (DbType = Int32), @p0='?' (DbType = Boolean)
```

Here’s the real SQL, from TaskFlow’s console in Development, when Ana ticked “Buy boxes”. First, the `SELECT`. Look for the `INNER JOIN` with `Tasks`, on the task’s id. And the `WHERE` clause: the step’s id, the task’s id, and the task’s user id, all three as parameters. That’s `MySteps`, turned into SQL. Then the `UPDATE`: one column, `Done`, for one row, by its id. Entity Framework only sends what changed.

### Quick check

{{ask ch30-q31}}

### The task list: one query, not one per task

```text
# GetAllAsync, with Include(Project) and Include(Steps)
SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority",
  "t"."ProjectId", "t"."Title", "t"."UserId", "t"."Version", "p"."Id", "p"."Description",
  "p"."Name", "p"."UserId", "s"."Id", "s"."Done", "s"."Position", "s"."TaskItemId",
  "s"."Text"
FROM "Tasks" AS "t"
LEFT JOIN "Projects" AS "p" ON "t"."ProjectId" = "p"."Id"
LEFT JOIN "Steps" AS "s" ON "t"."Id" = "s"."TaskItemId"
WHERE "t"."UserId" = @userId
ORDER BY "t"."Done", "t"."Due" IS NULL, "t"."Due", "t"."Id", "p"."Id"
-- parameters: @userId='?' (DbType = Int32)
```

And here’s the query behind the task list, now that it includes the steps. One query, with two left joins: one to `Projects`, one to `Steps`. `LEFT JOIN`, because a task with no project, or no steps, must still appear. Entity Framework then groups the rows back into tasks, each with its list of steps. A task with four steps comes back as four rows, which EF turns into one task object. The alternative, one extra query per task to fetch its steps, is a classic performance mistake called N+1. `Include` avoids it.

### Is loading every step just to count them wasteful?

| What to compare | `Include(t => t.Steps)` | Count in the database |
| --- | --- | --- |
| What it is | what TaskFlow does | a projection: `Select(t => new { t, Done = t.Steps.Count(s => s.Done), … })` |
| What it loads | every step’s text, too | only two numbers per task |
| Fits | dozens of steps per user | thousands of steps |
| Code | simple: `StepProgress()` works everywhere | more: a separate view model |

Start simple. Measure. Optimise when the numbers say so, not before.

A fair review question: the list only needs two numbers per task. Isn’t loading every step’s text wasteful? Including the steps is simple: `StepProgress` works the same everywhere. It does load every step’s text, which is fine for the dozens of steps a person typically has. The alternative: ask the database to count, with a projection, a `Select` that builds just the numbers you need. Only two numbers per task cross the wire. Better for thousands of steps, but more code, and a separate view model.

The professional answer: start simple, measure, and optimise when the numbers say so. The request timing middleware from Chapter 21 already logs how long each page takes. If the task list ever gets slow, you’ll see it there first.

### Quick check

{{ask ch30-q32}}

### One change to the task repository

{{code 30/TaskFlow/Services/EfTaskRepository.cs 34-49}}

One more change, in the existing task repository. The task list needs each task’s steps, to show the progress. So `GetAllAsync` now includes them: `Include(t => t.Steps)`, next to `Include(t => t.Project)`. And `FindAsync`, for a task’s page, includes the steps sorted by position. You can put `OrderBy` inside an `Include`: that’s called a filtered include. Remember this `Include`. In the case study, you’ll see what happens without it: no error at all, just a feature that silently doesn’t work.

### Registering it: a one-line diff

```text
$ git diff -U1 TaskFlow/Program.cs
diff --git a/TaskFlow/Program.cs b/TaskFlow/Program.cs
index 25b6181..c046073 100644
--- a/TaskFlow/Program.cs
+++ b/TaskFlow/Program.cs
@@ -33,2 +33,3 @@ builder.Services.AddScoped<ITaskRepository, EfTaskRepository>();
 builder.Services.AddScoped<IProjectRepository, EfProjectRepository>();   // Chapter 24
+builder.Services.AddScoped<IStepRepository, EfStepRepository>();         // Chapter 30
```

And the repository must be registered with dependency injection. Here’s the change as Git shows it, with `git diff`. Lines starting with a plus were added. One line: `AddScoped<IStepRepository, EfStepRepository>()`. Scoped, like the `DbContext` it uses, as you learned in Chapter 21. Reading your own diff before every commit is a great habit. It’s the cheapest code review there is: you’ll often spot a debugging line you forgot to remove, or a change you didn’t mean to make.

### Quick check

{{ask ch30-q33}}
