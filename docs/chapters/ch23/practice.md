---
chapter: 23
---

# Practice for chapter 23

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

A web page can’t open a real SQLite file. So each box has one more file: a tiny copy of EF Core, with a database in memory. Your code is the same as in a real project. `Db.Show = true` prints each command that goes to the database, in short form. Migrations, `dotnet ef` and the real SQL still need your own computer.

## Before you start
- .NET 10 SDK. Install the migrations tool once: `dotnet tool install --global dotnet-ef` (check with `dotnet ef --version`; on Linux/macOS, `~/.dotnet/tools` must be on your PATH).
- sqlite3 from Chapter 22, to look inside the database.
- Code: `ch23/code/TaskFlow` (the app), `ch23/code/EfLab` (the café lab), `ch23/code/Solutions/TaskFlowPractice` (practice solutions).
- Every output in the answers is real: .NET SDK 10.0.114, EF Core 10.0.14, run on Sunday 8 November 2026 (due dates depend on that day).

## Guided exercise 1 — set up EF Core in your TaskFlow
1. Open a terminal in the folder that contains `TaskFlow.csproj`.
2. `dotnet add package Microsoft.EntityFrameworkCore.Sqlite`
3. `dotnet add package Microsoft.EntityFrameworkCore.Design`
4. (optional) `dotnet add package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`
5. `dotnet tool install --global dotnet-ef`, then `dotnet ef --version`
6. `dotnet build` → Build succeeded.

## Guided exercise 2 — create the database, then change it
1. Add `Data/TaskFlowDbContext.cs`, the `ConnectionStrings:TaskFlow` entry (`Data Source=taskflow.db`) and `AddDbContext` in Program.cs. Build.
2. `dotnet ef migrations add InitialCreate` → a Migrations folder with 3 files.
3. `dotnet ef migrations script` → read the CREATE TABLE; compare it with Chapter 22's 01_schema.sql.
4. Add `public DateOnly? CreatedOn { get; set; }` to TaskItem; `dotnet ef migrations add AddCreatedOn`; read it (AddColumn, nullable: true).
5. Add `Data/SampleData.cs` and the startup scope in Program.cs; `dotnet run`; look for "Applying migration" in the console.
6. `sqlite3 taskflow.db "SELECT * FROM __EFMigrationsHistory"` → two rows.

## Guided exercise 3 — prove the tasks survive
1. `dotnet run`, open /tasks.
2. Add a task; its Details page shows "Added" with today's date.
3. Find its `INSERT INTO "Tasks" … RETURNING "Id"` in the console.
4. Stop (Ctrl+C) and start again: no "Applying migration" this time.
5. Open /tasks: your task is still there.
6. `sqlite3 taskflow.db "SELECT Id, Title FROM Tasks"`.
If it's missing: is `EfTaskRepository` registered (not the in-memory one)? Does AddAsync call `SaveChangesAsync`?

## Guided exercise 4 — EfLab: predict, then run
In `ch23/code/EfLab`: `dotnet build`. For each experiment, read its `case` in Program.cs, **write down the SQL you expect**, then run `dotnet run -- <name>` and compare.
Order: query, query-variable, contains, to-query-string, page, aggregates, untranslatable, single, sensitive, add, track, forgot-save, no-tracking, remove, find-twice, add-order, bulk, update-detached, bulk-delete, n-plus-one, no-include, include, project, foreign-key, all-or-nothing, transaction, raw-sql.
Then change `250` to `200` in "query", predict, and run (only Tea is left). Each run recreates cafe.db, so nothing you do lasts.

{{exercise cafe-queries}}

{{exercise save-changes}}

{{exercise one-query}}

## Independent practice (solution: Solutions/TaskFlowPractice)
**A — Search.** `GET /tasks/search?q=…`: tasks whose title contains the text, ignoring capital letters, sorted by title. Add `SearchAsync(string text)` to ITaskRepository and both implementations. An empty search shows nothing, without asking the database. Check the SQL: the text must be a parameter. Test with `re` (Renew licence, Write report) and with `x' OR '1'='1` (no tasks).

**B — Statistics.** `GET /tasks/stats`: per priority, the number of tasks and how many are done, computed by **one** GROUP BY query. Use a record `PriorityStats(string Priority, int Tasks, int Done)`.

{{exercise search-stats}}

## Challenge (no solution provided)
Give TaskFlow a page `/tasks/added` listing tasks by the date they were added (newest first), with tasks added "before this was recorded" at the end. Check the SQL: how does EF Core sort NULLs in SQLite, and do you need an extra `OrderBy`?

## Answers

Every output below is real: .NET SDK 10.0.114, EF Core 10.0.14, captured on Sunday 08 November 2026. SQL is shown as EF Core logged it (parameter values hidden as '?', which is EF Core's default).

<details class="answer" markdown="1"><summary>Guided exercise 2 — migrations</summary>

`dotnet ef migrations list` before any database:
```
20261108045217_InitialCreate (Pending)
20261108045440_AddCreatedOn (Pending)
```

`dotnet ef migrations script` (start):
```
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;
CREATE TABLE "Tasks" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL,
    "Priority" TEXT NOT NULL DEFAULT 'Medium',
    "Due" TEXT NULL,
    "Done" INTEGER NOT NULL,
    "Notes" TEXT NULL,
    CONSTRAINT "CK_Tasks_Priority" CHECK (Priority IN ('High', 'Medium', 'Low'))
);

CREATE INDEX "IX_Tasks_Due" ON "Tasks" ("Due");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261108045217_InitialCreate', '10.0.14');

COMMIT;

BEGIN TRANSACTION;
```

After `database update InitialCreate`, `.schema Tasks`:
```
CREATE TABLE IF NOT EXISTS "Tasks" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL,
    "Priority" TEXT NOT NULL DEFAULT 'Medium',
    "Due" TEXT NULL,
    "Done" INTEGER NOT NULL,
    "Notes" TEXT NULL,
    CONSTRAINT "CK_Tasks_Priority" CHECK (Priority IN ('High', 'Medium', 'Low'))
);
CREATE INDEX "IX_Tasks_Due" ON "Tasks" ("Due");
```

The AddCreatedOn step only (`migrations script InitialCreate AddCreatedOn`):
```
BEGIN TRANSACTION;
ALTER TABLE "Tasks" ADD "CreatedOn" TEXT NULL;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261108045440_AddCreatedOn', '10.0.14');

COMMIT;
```

A brand-new database (no taskflow.db, then `dotnet run`), then sqlite3:
```
Applying migration '20261108045217_InitialCreate'.
Applying migration '20261108045440_AddCreatedOn'.
+----+-----------------+------------+------------+
| Id |      Title      |    Due     | CreatedOn  |
+----+-----------------+------------+------------+
| 1  | Write report    | 2026-11-06 | 2026-11-08 |
| 2  | Call supplier   | 2026-11-09 | 2026-11-08 |
| 3  | Renew licence   | 2026-11-13 | 2026-11-08 |
| 4  | Plan team lunch |            | 2026-11-08 |
+----+-----------------+------------+------------+
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3 — the tasks survive</summary>

The INSERT when adding a task, and the UPDATE when clicking Done:
```
SQL> INSERT INTO "Tasks" ("CreatedOn", "Done", "Due", "Notes", "Priority", "Title")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5)
     RETURNING "Id";
     parameters: @p0='?' (DbType = Date), @p1='?' (DbType = Boolean), @p2='?' (DbType = Date), @p3='?', @p4='?' (Size = 3), @p5='?' (Size = 12)
SQL> UPDATE "Tasks" AS "t"
     SET "Done" = @p
     WHERE "t"."Id" = @id
     parameters: @p='?' (DbType = Boolean), @id='?' (DbType = Int32)
```

After stopping and starting, sqlite3:
```
+----+-----------------+----------+------------+------+-------+------------+
| Id |      Title      | Priority |    Due     | Done | Notes | CreatedOn  |
+----+-----------------+----------+------------+------+-------+------------+
| 1  | Write report    | High     | 2026-11-06 | 1    |       |            |
| 2  | Call supplier   | High     | 2026-11-09 | 0    |       |            |
| 3  | Renew licence   | Medium   | 2026-11-13 | 0    |       |            |
| 4  | Plan team lunch | Low      |            | 0    |       |            |
| 5  | Book dentist    | Low      |            | 0    |       | 2026-11-08 |
+----+-----------------+----------+------------+------+-------+------------+
+------------------------------+----------------+
|         MigrationId          | ProductVersion |
+------------------------------+----------------+
| 20261108045217_InitialCreate | 10.0.14        |
| 20261108045440_AddCreatedOn  | 10.0.14        |
+------------------------------+----------------+
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 4 — EfLab outputs</summary>

#### dotnet run -- query
```
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Drink' AND "m"."PriceCents" < 250
     ORDER BY "m"."PriceCents"
     parameters: []
Tea: 180
Coffee: 220
```

#### dotnet run -- query-variable
```
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = @category AND "m"."PriceCents" < @maxPrice
     parameters: [@category='?' (Size = 5), @maxPrice='?' (DbType = Int32)]
2 drinks
```

#### dotnet run -- contains
```
SQL> SELECT "m"."Name"
     FROM "MenuItems" AS "m"
     WHERE instr("m"."Name", 't') > 0
     parameters: []
SQL> SELECT "m"."Name"
     FROM "MenuItems" AS "m"
     WHERE instr(lower("m"."Name"), 't') > 0
     parameters: []
Contains("t"):           Lemon tart
ToLower().Contains("t"): Lemon tart, Tea
```

#### dotnet run -- to-query-string
```
.param set @p 5

SELECT "o"."Id", "o"."Customer", "o"."OrderedOn"
FROM "Orders" AS "o"
WHERE "o"."Customer" = 'Ana'
ORDER BY "o"."OrderedOn" DESC
LIMIT @p
```

#### dotnet run -- page
```
SQL> SELECT "o"."Id"
     FROM "Orders" AS "o"
     ORDER BY "o"."Id"
     LIMIT @p OFFSET @p
     parameters: [@p='?' (DbType = Int32)]
Page 2: orders 6, 7, 8, 9, 10
```

#### dotnet run -- aggregates
```
SQL> SELECT COUNT(*)
     FROM "Orders" AS "o"
     WHERE "o"."Customer" = 'Ana'
     parameters: []
SQL> SELECT EXISTS (
     SELECT 1
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Cake')
     parameters: []
SQL> SELECT COALESCE(SUM("o"."Quantity"), 0)
     FROM "OrderLines" AS "o"
     parameters: []
Ana's orders: 15. Any cake: True. Items sold: 90.
```

#### dotnet run -- untranslatable
```
The LINQ expression 'DbSet<MenuItem>()
    .Where(m => Rules.IsCheap(m))' could not be translated. Either rewrite the query in a
      form that can be translated, or switch to client evaluation explicitly by inserting a
      call to 'AsEnumerable', 'AsAsyncEnumerable', 'ToList', or 'ToListAsync'. See
      https://go.microsoft.com/fwlink/?linkid=2101038 for more information.
```

#### dotnet run -- single
```
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Drink'
     LIMIT 1
     parameters: []
First drink: Tea
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Drink'
     LIMIT 2
     parameters: []
Single: Sequence contains more than one element.
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Soup'
     LIMIT 1
     parameters: []
FirstOrDefault for Soup: null
```

#### dotnet run -- sensitive
```
SQL> SELECT "m"."Name"
     FROM "MenuItems" AS "m"
     WHERE "m"."PriceCents" > @limit
     parameters: [@limit='300']
Lemon tart
```

#### dotnet run -- add
```
Before SaveChanges: Id = 0
SQL> INSERT INTO "MenuItems" ("Category", "Name", "PriceCents")
     VALUES (@p0, @p1, @p2)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 5), @p1='?' (Size = 10), @p2='?' (DbType = Int32)]
After SaveChanges:  Id = 4
```

#### dotnet run -- track
```
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Tea'
     LIMIT 2
     parameters: []
MenuItem {Id: 1} Unchanged
    Id: 1 PK
    Category: 'Drink'
    Name: 'Tea'
    PriceCents: 190 Originally 180

SQL> UPDATE "MenuItems" SET "PriceCents" = @p0
     WHERE "Id" = @p1
     RETURNING 1;
     parameters: [@p1='?' (DbType = Int32), @p0='?' (DbType = Int32)]
```

#### dotnet run -- forgot-save
```
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Coffee'
     LIMIT 2
     parameters: []
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Coffee'
     LIMIT 2
     parameters: []
In this context: 999. In the database: 220.
```

#### dotnet run -- no-tracking
```
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Tea'
     LIMIT 2
     parameters: []
Rows written: 0
```

#### dotnet run -- remove
```
SQL> INSERT INTO "MenuItems" ("Category", "Name", "PriceCents")
     VALUES (@p0, @p1, @p2)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 4), @p1='?' (Size = 12), @p2='?' (DbType = Int32)]
SQL> DELETE FROM "MenuItems"
     WHERE "Id" = @p0
     RETURNING 1;
     parameters: [@p0='?' (DbType = Int32)]
SQL> SELECT COUNT(*)
     FROM "MenuItems" AS "m"
     parameters: []
Menu items now: 3
```

#### dotnet run -- find-twice
```
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Id" = @p
     LIMIT 1
     parameters: [@p='?' (DbType = Int32)]
Same object: True
```

#### dotnet run -- add-order
```
SQL> INSERT INTO "Orders" ("Customer", "OrderedOn")
     VALUES (@p0, @p1)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 3), @p1='?' (DbType = Date)]
SQL> INSERT INTO "OrderLines" ("MenuItemId", "OrderId", "Quantity")
     VALUES (@p2, @p3, @p4)
     RETURNING "Id";
     parameters: [@p2='?' (DbType = Int32), @p3='?' (DbType = Int32), @p4='?' (DbType =
       Int32)]
Order 31; its line's OrderId: 31
```

#### dotnet run -- bulk
```
SQL> UPDATE "MenuItems" AS "m"
     SET "PriceCents" = "m"."PriceCents" + 20
     WHERE "m"."Category" = 'Drink'
     parameters: []
2 rows changed
```

#### dotnet run -- update-detached
```
SQL> UPDATE "MenuItems" SET "Category" = @p0, "Name" = @p1, "PriceCents" = @p2
     WHERE "Id" = @p3
     RETURNING 1;
     parameters: [@p3='?' (DbType = Int32), @p0='?' (Size = 5), @p1='?' (Size = 3), @p2='?'
       (DbType = Int32)]
```

#### dotnet run -- bulk-delete
```
SQL> DELETE FROM "OrderLines" AS "o"
     WHERE "o"."Id" IN (
     SELECT "o0"."Id"
     FROM "OrderLines" AS "o0"
     INNER JOIN "Orders" AS "o1" ON "o0"."OrderId" = "o1"."Id"
     WHERE "o1"."Customer" = 'Ben'
     )
     parameters: []
30 order lines deleted
```

#### dotnet run -- n-plus-one
```
SQL> SELECT "o"."Id", "o"."Customer", "o"."OrderedOn"
     FROM "Orders" AS "o"
     parameters: []
30 orders, 60 lines, 31 SQL commands
```

#### dotnet run -- no-include
```
SQL> SELECT "o"."Id", "o"."Customer", "o"."OrderedOn"
     FROM "Orders" AS "o"
     LIMIT 1
     parameters: []
Order 1 has 0 lines loaded
```

#### dotnet run -- include
```
SQL> SELECT "o"."Id", "o"."Customer", "o"."OrderedOn", "o0"."Id", "o0"."MenuItemId",
  "o0"."OrderId", "o0"."Quantity"
     FROM "Orders" AS "o"
     LEFT JOIN "OrderLines" AS "o0" ON "o"."Id" = "o0"."OrderId"
     ORDER BY "o"."Id"
     parameters: []
30 orders, 60 lines, 1 SQL command(s)
```

#### dotnet run -- project
```
SQL> SELECT "o"."Id", (
     SELECT COALESCE(SUM("o0"."Quantity" * "m"."PriceCents"), 0)
     FROM "OrderLines" AS "o0"
     INNER JOIN "MenuItems" AS "m" ON "o0"."MenuItemId" = "m"."Id"
     WHERE "o"."Id" = "o0"."OrderId") AS "Total"
     FROM "Orders" AS "o"
     WHERE "o"."Customer" = 'Ana'
     ORDER BY "o"."Id"
     LIMIT @p
     parameters: [@p='?' (DbType = Int32)]
Order 2: 13.05
Order 4: 9.30
Order 6: 5.55
```

#### dotnet run -- foreign-key
```
Refused: SQLite Error 19: 'FOREIGN KEY constraint failed'.
```

#### dotnet run -- all-or-nothing
```
SQL> INSERT INTO "Orders" ("Customer", "OrderedOn")
     VALUES (@p0, @p1)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 4), @p1='?' (DbType = Date)]
SQL> INSERT INTO "OrderLines" ("MenuItemId", "OrderId", "Quantity")
     VALUES (@p2, @p3, @p4)
     RETURNING "Id";
     parameters: [@p2='?' (DbType = Int32), @p3='?' (DbType = Int32), @p4='?' (DbType =
       Int32)]
Refused: SQLite Error 19: 'CHECK constraint failed: CK_OrderLines_Quantity'.
Orders for Cleo: 0
```

#### dotnet run -- transaction
```
SQL> INSERT INTO "MenuItems" ("Category", "Name", "PriceCents")
     VALUES (@p0, @p1, @p2)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 4), @p1='?' (Size = 5), @p2='?' (DbType = Int32)]
SQL> INSERT INTO "Orders" ("Customer", "OrderedOn")
     VALUES (@p0, @p1)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 3), @p1='?' (DbType = Date)]
SQL> SELECT EXISTS (
     SELECT 1
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Scone')
     parameters: []
SQL> SELECT EXISTS (
     SELECT 1
     FROM "Orders" AS "o"
     WHERE "o"."Customer" = 'Eve')
     parameters: []
Scone saved: False. Eve's order saved: False.
```

#### dotnet run -- raw-sql
```
SQL> SELECT * FROM MenuItems WHERE Name = @p0
     parameters: [p0='?' (Size = 12)]
Found 0 items
```

</details>

<details class="answer" markdown="1"><summary>Independent practice</summary>

Solution code: `Solutions/TaskFlowPractice` — `Services/EfTaskRepository.cs` (SearchAsync, StatsAsync), `Services/InMemoryTaskRepository.cs`, `Controllers/TasksController.cs` (Search, Stats), `Views/Tasks/Search.cshtml`, `Views/Tasks/Stats.cshtml`.

```csharp
    // Practice A. With SQLite, Contains alone is case-sensitive (it becomes instr),
    // so both sides are made lower case first. The text still travels as a parameter.
    public Task<List<TaskItem>> SearchAsync(string text)
    {
        string lower = text.ToLower();
        return _db.Tasks.AsNoTracking()
                  .Where(t => t.Title.ToLower().Contains(lower))
                  .OrderBy(t => t.Title)
                  .ToListAsync();
    }

    // Practice B: GroupBy becomes GROUP BY.
    public Task<List<PriorityStats>> StatsAsync()
    {
        return _db.Tasks
                  .GroupBy(t => t.Priority)
                  .Select(g => new PriorityStats(g.Key, g.Count(), g.Count(t => t.Done)))
                  .ToListAsync();
    }
```

The SQL (search for `re`, then stats):
```
SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."Title"
     FROM "Tasks" AS "t"
     WHERE instr(lower("t"."Title"), @lower) > 0
     ORDER BY "t"."Title"
     parameters: @lower='?' (Size = 2)
SQL> SELECT "t"."Priority", COUNT(*), COUNT(CASE
         WHEN "t"."Done" THEN 1
     END)
     FROM "Tasks" AS "t"
     GROUP BY "t"."Priority"
```

Pages (as captured in Chromium):

Search `re`:
```
Search tasks
Title contains
Search

2 tasks found for "re".

Renew licence
Write report
```

Search `x' OR '1'='1`:
```
Search tasks
Title contains
Search

0 tasks found for "x' OR '1'='1".
```

Stats:
```
Tasks by priority
Priority	Tasks	Done
High	2	0
Low	1	0
Medium	1	0
```

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/23).
