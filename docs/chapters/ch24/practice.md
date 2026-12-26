---
chapter: 24
---

# Practice for chapter 24

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

A web page can’t open a real SQLite file. And it can’t run a real server. So the boxes have tiny copies of ASP.NET Core and EF Core, with a database in memory. Your code is the same as in a real project. `Db.Show = true` prints each command that goes to the database, in short form. Migrations, `dotnet ef` and the real SQL still need your own computer.

## Before you start
- .NET 10 SDK, `dotnet-ef` (Chapter 23), sqlite3 (Chapter 22). For scaffolding: `dotnet tool install --global dotnet-aspnet-codegenerator`.
- Code: `ch24/code/TaskFlow` (the finished app), `CaseLostUpdate` (Chapter 23's TaskFlow, port 5421), `CafeAdmin` (scaffolded, port 5196), `Solutions/CafeAdminImproved` (port 5197).
- Every output in the answers is real: .NET SDK 10.0.114, EF Core 10.0.14, sqlite3 3.45.1, run on Sunday 8 November 2026.
- If you copy a project, run `dotnet build` once before `dotnet ef` (otherwise: "Assets file … project.assets.json not found").

## Guided exercise 1 — add Project to your TaskFlow
1. `Models/Project.cs`: Id, Name, Description?, `List<TaskItem> Tasks`.
2. TaskItem: `int? ProjectId`, `Project? Project`.
3. Context: `DbSet<Project> Projects`; `HasOne(t => t.Project).WithMany(p => p.Tasks).HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Restrict)`; Name required, max 60, unique index.
4. `dotnet ef migrations add AddProjects`; read it.
5. `dotnet ef migrations script <previous> AddProjects` — find the table rebuild (`ef_temp_Tasks`).
6. `sqlite3 taskflow.db ".backup before-projects.db"`, then `dotnet ef database update`; check `.schema Tasks` for the FOREIGN KEY.

## Guided exercise 2 — names that ignore capitals
1. With sqlite3, insert 'Office move' and 'office move': both accepted.
2. Add `.UseCollation("NOCASE")` to Name; `dotnet ef migrations add ProjectNamesIgnoreCase`.
3. Back up the database.
4. Find duplicates: `SELECT lower(Name), COUNT(*) FROM Projects GROUP BY lower(Name) HAVING COUNT(*) > 1;`
5. Delete the duplicate **by Id** (select first with the same WHERE).
6. Apply the migration; inserting 'OFFICE MOVE' must now fail. (Optional, on a copy: skip step 5 and inspect the half-changed database.)

## Guided exercise 3 — the projects section
ProjectInput, IProjectRepository + EfProjectRepository (AddScoped), ProjectsController (Index, Details, Create, Edit), views (Index, Details, Create, Edit, _ProjectFields), the project drop-down in `_TaskFields` with `LoadProjectChoicesAsync()` on **every** path that shows the form. Check the console: one query per page (LEFT JOIN / two COUNT subqueries).

{{exercise project-names}}

## Guided exercise 4 — deleting safely
DeleteAsync in both task repositories; Delete (GET) + DeleteConfirmed (POST) + view; `curl -i -X POST localhost:5135/tasks/4/delete --data ''` → 400; project delete pages; the two-tab test (open an empty project's delete page, add a task to it in another tab, confirm → refused with a message).

{{exercise delete-project}}

## Guided exercise 5 — the two-window test
Open /tasks/2/edit in two windows. A: change priority, save. B: change title, save → conflict page with the saved values. B: decide, save again. Watch `… AND "Version" = @p…` in the console. Repeat on CaseLostUpdate: A's change is silently lost.

{{exercise lost-update}}

## Guided exercise 6 — scaffold, run, review
New MVC project + EF Core Sqlite + a model + a context. Install the tool, add `Microsoft.VisualStudio.Web.CodeGeneration.Design`, run
`dotnet aspnet-codegenerator controller -name XsController -m X -dc YourContext --relativeFolderPath Controllers --useDefaultLayout`
(add any package it asks for — in this chapter: Microsoft.EntityFrameworkCore.Tools, then Microsoft.EntityFrameworkCore.SqlServer). Migrate, run, test with the CRUD checklist, then remove the scaffolding-only packages and build.

## The CRUD test checklist
Empty and silly form values · /…/99, /…/abc, no id → 404 · refresh after every POST · POST without the token → 400 · two tabs deleting the same item · two windows editing the same item · the SQL log on every page.

## Independent practice — improve CafeAdmin (solution: Solutions/CafeAdminImproved)
- **A — Honest delete:** a missing item → 404; after a delete, "Deleted Lemon tart." on the list.
- **B — Prices for people:** show 220 cents as 2.20 (list, details, delete).
- **C — Edit only what changed:** load, copy the form's values, save; Id never from the form; check the UPDATE lists only changed columns.

{{exercise cafe-admin}}

## Challenges (no solution provided)
1. Give Project a Version (migration, hidden field, conflict message); prove it with the two-window test.
2. On a project's delete page, offer to move its tasks to another project, then delete it.

## Answers

Every output below is real: .NET SDK 10.0.114, EF Core 10.0.14, sqlite3 3.45.1, captured on Sunday 08 November 2026. EF Core hides parameter values ('?') by default.

<details class="answer" markdown="1"><summary>Guided exercise 1 — AddProjects</summary>

The SQL (`dotnet ef migrations script AddCreatedOn AddProjects`):
```
BEGIN TRANSACTION;
ALTER TABLE "Tasks" ADD "ProjectId" INTEGER NULL;

CREATE TABLE "Projects" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NULL
);

CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId");

CREATE UNIQUE INDEX "IX_Projects_Name" ON "Projects" ("Name");

CREATE TABLE "ef_temp_Tasks" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT,
    "CreatedOn" TEXT NULL,
    "Done" INTEGER NOT NULL,
    "Due" TEXT NULL,
    "Notes" TEXT NULL,
    "Priority" TEXT NOT NULL DEFAULT 'Medium',
    "ProjectId" INTEGER NULL,
    "Title" TEXT NOT NULL,
    CONSTRAINT "CK_Tasks_Priority" CHECK (Priority IN ('High', 'Medium', 'Low')),
    CONSTRAINT "FK_Tasks_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE RESTRICT
);

INSERT INTO "ef_temp_Tasks" ("Id", "CreatedOn", "Done", "Due", "Notes", "Priority", "ProjectId", "Title")
SELECT "Id", "CreatedOn", "Done", "Due", "Notes", "Priority", "ProjectId", "Title"
FROM "Tasks";

COMMIT;

PRAGMA foreign_keys = 0;

BEGIN TRANSACTION;
DROP TABLE "Tasks";

ALTER TABLE "ef_temp_Tasks" RENAME TO "Tasks";

COMMIT;

PRAGMA foreign_keys = 1;

BEGIN TRANSACTION;
CREATE INDEX "IX_Tasks_Due" ON "Tasks" ("Due");

CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId");

COMMIT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261108052810_AddProjects', '10.0.14');
```

After `database update AddProjects` — `.schema Projects` and `.schema Tasks`:
```
CREATE TABLE IF NOT EXISTS "Projects" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NULL
);
CREATE UNIQUE INDEX "IX_Projects_Name" ON "Projects" ("Name");
CREATE TABLE IF NOT EXISTS "Tasks" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT,
    "CreatedOn" TEXT NULL,
    "Done" INTEGER NOT NULL,
    "Due" TEXT NULL,
    "Notes" TEXT NULL,
    "Priority" TEXT NOT NULL DEFAULT 'Medium',
    "ProjectId" INTEGER NULL,
    "Title" TEXT NOT NULL,
    CONSTRAINT "CK_Tasks_Priority" CHECK (Priority IN ('High', 'Medium', 'Low')),
    CONSTRAINT "FK_Tasks_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE RESTRICT
);
CREATE INDEX "IX_Tasks_Due" ON "Tasks" ("Due");
CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId");
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 2 — capitals, and the half-finished migration</summary>

Default collation:
```
INSERT INTO Projects (Name) VALUES ('Office move');
INSERT INTO Projects (Name) VALUES ('Office move');
INSERT INTO Projects (Name) VALUES ('office move');
SELECT * FROM Projects;
+----+-------------+-------------+
| Id |    Name     | Description |
+----+-------------+-------------+
| 1  | Office move |             |
| 2  | office move |             |
+----+-------------+-------------+
Runtime error near line 2: UNIQUE constraint failed: Projects.Name (19)
```

The SQL for ProjectNamesIgnoreCase:
```
BEGIN TRANSACTION;
CREATE TABLE "ef_temp_Projects" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT,
    "Description" TEXT NULL,
    "Name" TEXT COLLATE NOCASE NOT NULL
);

INSERT INTO "ef_temp_Projects" ("Id", "Description", "Name")
SELECT "Id", "Description", "Name"
FROM "Projects";

COMMIT;

PRAGMA foreign_keys = 0;

BEGIN TRANSACTION;
DROP TABLE "Projects";

ALTER TABLE "ef_temp_Projects" RENAME TO "Projects";

COMMIT;

PRAGMA foreign_keys = 1;

BEGIN TRANSACTION;
CREATE UNIQUE INDEX "IX_Projects_Name" ON "Projects" ("Name");

COMMIT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261108052841_ProjectNamesIgnoreCase', '10.0.14');
```

Applying it with the duplicates still there (EF's log, SQL only):
```
CREATE TABLE "ef_temp_Projects" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT,
    "Description" TEXT NULL,
    "Name" TEXT COLLATE NOCASE NOT NULL
);
INSERT INTO "ef_temp_Projects" ("Id", "Description", "Name")
SELECT "Id", "Description", "Name"
FROM "Projects";
PRAGMA foreign_keys = 0;
DROP TABLE "Projects";
ALTER TABLE "ef_temp_Projects" RENAME TO "Projects";
PRAGMA foreign_keys = 1;
CREATE UNIQUE INDEX "IX_Projects_Name" ON "Projects" ("Name");
SQLite Error 19: 'UNIQUE constraint failed: Projects.Name'.
```

State afterwards (`migrations list`, `.schema`, `.indexes`, data):
```
20261108052810_AddProjects
20261108052841_ProjectNamesIgnoreCase (Pending)
20261108052901_AddTaskVersion (Pending)
CREATE TABLE IF NOT EXISTS "Projects" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT,
    "Description" TEXT NULL,
    "Name" TEXT COLLATE NOCASE NOT NULL
);
+----+-------------+-------------+
| Id | Description |    Name     |
+----+-------------+-------------+
| 1  |             | Office move |
| 2  |             | office move |
+----+-------------+-------------+
```

The trap — the comparison already ignores capitals:
```
SELECT Id, Name FROM Projects WHERE Name = 'office move';
+----+-------------+
| Id |    Name     |
+----+-------------+
| 1  | Office move |
| 2  | office move |
+----+-------------+
```

Finding duplicates first (on a table with the same two rows):
```
+-------------+-------+
|  SameName   | Times |
+-------------+-------+
| office move | 2     |
+-------------+-------+
```

The fix, by Id, then the check:
```
DELETE FROM Projects WHERE Id = 2;
SELECT changes();
+-----------+
| changes() |
+-----------+
| 1         |
+-----------+
INSERT INTO Projects (Name) VALUES ('OFFICE MOVE');
SELECT Id, Name FROM Projects WHERE Name = 'OFFICE MOVE';
+----+-------------+
| Id |    Name     |
+----+-------------+
| 1  | Office move |
+----+-------------+
.indexes Projects
IX_Projects_Name
Runtime error near line 1: UNIQUE constraint failed: Projects.Name (19)
```

A brand-new database (all five migrations, then the samples):
```
Applying migration '20261108045217_InitialCreate'.
Applying migration '20261108045440_AddCreatedOn'.
Applying migration '20261108052810_AddProjects'.
Applying migration '20261108052841_ProjectNamesIgnoreCase'.
Applying migration '20261108052901_AddTaskVersion'.
+----+----------------------------+------------------+
| Id |        Description         |       Name       |
+----+----------------------------+------------------+
| 1  | Moving to the new building | Office move      |
| 2  |                            | Quarterly report |
+----+----------------------------+------------------+
+----+-----------------+-----------+---------+
| Id |      Title      | ProjectId | Version |
+----+-----------------+-----------+---------+
| 1  | Renew licence   |           | 0       |
| 2  | Plan team lunch |           | 0       |
| 3  | Write report    | 2         | 0       |
| 4  | Call supplier   | 1         | 0       |
+----+-----------------+-----------+---------+
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3 — the projects section</summary>

GET /projects:
```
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

Adding 'office MOVE' (NameTakenAsync):
```
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Projects" AS "p"
         WHERE "p"."Name" = @trimmed)
     parameters: @trimmed='?' (Size = 16)
```

GET /tasks:
```
SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."ProjectId", "t"."Title", "t"."Version", "p"."Id", "p"."Description", "p"."Name"
     FROM "Tasks" AS "t"
     LEFT JOIN "Projects" AS "p" ON "t"."ProjectId" = "p"."Id"
     ORDER BY "t"."Done", "t"."Due" IS NULL, "t"."Due"
```

Pages (text as captured in Chromium):

Add 'office MOVE':
```
Add a project
There is already a project called "office MOVE". Please choose another name.
Name
There is already a project called "office MOVE". Please choose another name.
Description (optional)
Add project Cancel
```

A ProjectId of 999:
```
Add a task
Please choose a project from the list.
Title
Priority
High
Medium
Low
Due date (optional)
Project (optional)
(no project)
Office move
Quarterly report
Please choose a project from the list.
Notes (optional)
Add task Cancel
```

/projects after assigning tasks:
```
Projects

Add a project

Project	Tasks	Still to do
Office move	2	2
Quarterly report
The report for October to December
	1	0
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 4 — deleting</summary>

curl:
```
GET /health -> HTTP/1.1 200 OK
GET /tasks/4/delete -> HTTP/1.1 200 OK
POST /tasks/4/delete -> HTTP/1.1 400 Bad Request
GET /tasks/4 -> HTTP/1.1 200 OK
GET /projects/99 -> HTTP/1.1 404 Not Found
```

The DELETE statements:
```
SQL> DELETE FROM "Tasks"
     WHERE "Id" = @p0 AND "Version" = @p1
     RETURNING 1;
     parameters: @p0='?' (DbType = Int32), @p1='?' (DbType = Int32)
SQL> DELETE FROM "Projects"
     WHERE "Id" = @p0
     RETURNING 1;
     parameters: @p0='?' (DbType = Int32)
```

Project with tasks:
```
Delete "Office move"?

This project still has 3 task(s). Move them to another project, or delete them, before deleting the project.

Back to the project
```

The two-tab test (after the POST):
```
Delete "Team events"?
"Team events" still has tasks. Move them to another project, or delete them, first.

This project still has 1 task(s). Move them to another project, or delete them, before deleting the project.

Back to the project
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 5 — the two-window test</summary>

CaseLostUpdate (no version):
```
SQL> UPDATE "Tasks" SET "Priority" = @p0
     WHERE "Id" = @p1
     RETURNING 1;
     parameters: @p1='?' (DbType = Int32), @p0='?' (Size = 3)
SQL> UPDATE "Tasks" SET "Priority" = @p0, "Title" = @p1
     WHERE "Id" = @p2
     RETURNING 1;
     parameters: @p2='?' (DbType = Int32), @p0='?' (Size = 4), @p1='?' (Size = 26)
```
Final task:
```
Call supplier about prices
Priority
High
Due
Monday 9 November 2026
Status
To do
Notes
—
Added
Sun 8 Nov 2026

Edit Back to my tasks
```

TaskFlow (version token):
```
SQL> UPDATE "Tasks" SET "Priority" = @p0, "Version" = @p1
     WHERE "Id" = @p2 AND "Version" = @p3
     RETURNING 1;
     parameters: @p2='?' (DbType = Int32), @p0='?' (Size = 3), @p1='?' (DbType = Int32), @p3='?' (DbType = Int32)
SQL> UPDATE "Tasks" SET "Priority" = @p0, "Title" = @p1, "Version" = @p2
     WHERE "Id" = @p3 AND "Version" = @p4
     RETURNING 1;
     parameters: @p3='?' (DbType = Int32), @p0='?' (Size = 4), @p1='?' (Size = 26), @p2='?' (DbType = Int32), @p4='?' (DbType = Int32)
SQL> UPDATE "Tasks" SET "Title" = @p0, "Version" = @p1
     WHERE "Id" = @p2 AND "Version" = @p3
     RETURNING 1;
     parameters: @p2='?' (DbType = Int32), @p0='?' (Size = 26), @p1='?' (DbType = Int32), @p3='?' (DbType = Int32)
```
B's conflict page:
```
Edit task
Someone else saved this task while you were editing it. Your changes were not saved. Check the saved values below, then save again to replace them with yours.
Saved now: "Call supplier", Low priority, due 9 Nov 2026, project: Office move.
Title
Priority
High
Medium
Low
Due date (optional)
Project (optional)
(no project)
Office move
Quarterly report
Notes (optional)
Save Cancel
```
Final task:
```
Call supplier about prices
Priority
Low
Due
Monday 9 November 2026
Status
To do
Project
Office move
Notes
—
Added
before this was recorded

Edit Delete Back to my tasks
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 6 — scaffolding</summary>

`scaffold_missing_tools.txt` (stack trace lines removed):
```
Building project ...
Finding the generator 'controller'...
Running the generator 'controller'...
To scaffold controllers and views using models, install Entity Framework core packages and try again: Microsoft.EntityFrameworkCore.Tools
RunTime 00:00:17.22
```

`scaffold_missing_sqlserver.txt` (stack trace lines removed):
```
Building project ...
Finding the generator 'controller'...
Running the generator 'controller'...
To scaffold, install the following Entity Framework core packages and try again: Microsoft.EntityFrameworkCore.SqlServer.
RunTime 00:00:13.06
```

`scaffold.txt` (stack trace lines removed):
```
Building project ...
Finding the generator 'controller'...
Running the generator 'controller'...

Minimal hosting scenario!
Attempting to figure out the EntityFramework metadata for the model and DbContext: 'MenuItem'

Using database provider 'Microsoft.EntityFrameworkCore.Sqlite'!

Added Controller : '/Controllers/MenuItemsController.cs'.
Added View : /Views/MenuItems/Create.cshtml
Added View : /Views/MenuItems/Edit.cshtml
Added View : /Views/MenuItems/Details.cshtml
Added View : /Views/MenuItems/Delete.cshtml
Added View : /Views/MenuItems/Index.cshtml
RunTime 00:00:28.13
```

Generated Edit, changing only the price:
```
SQL> UPDATE "MenuItems" SET "Available" = @p0, "Category" = @p1, "Name" = @p2, "PriceCents" = @p3
     WHERE "Id" = @p4
     RETURNING 1;
     parameters: @p4='?' (DbType = Int32), @p0='?' (DbType = Boolean), @p1='?' (Size = 5), @p2='?' (Size = 6), @p3='?' (DbType = Int32)
```
Generated delete, posted again from a stale tab:
```
POST /MenuItems/Delete/3 -> 302
GET /MenuItems -> 200
```

</details>

<details class="answer" markdown="1"><summary>Independent practice — CafeAdminImproved</summary>

Code: `Solutions/CafeAdminImproved` — Controllers/MenuItemsController.cs (Edit: load/copy/save; DeleteConfirmed: 404 + message; Create: message), Models/MenuItem.cs (PriceText), Views/MenuItems/Index, Details, Delete.

```csharp
        // POST: MenuItems/Edit/5
        // Practice C: load the item (tracked), copy the form's values onto it, save.
        // Only the columns that really changed are updated, and Id can't come from the form.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Name,Category,PriceCents,Available")] MenuI…
        {
            if (!ModelState.IsValid)
            {
                input.Id = id;
                return View(input);
            }
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }
            menuItem.Name = input.Name;
            menuItem.Category = input.Category;
            menuItem.PriceCents = input.PriceCents;
            menuItem.Available = input.Available;
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Saved {menuItem.Name}.";
            return RedirectToAction(nameof(Index));
        }
```

Results:
```
SQL> UPDATE "MenuItems" SET "PriceCents" = @p0
     WHERE "Id" = @p1
     RETURNING 1;
     parameters: @p1='?' (DbType = Int32), @p0='?' (DbType = Int32)
POST /MenuItems/Delete/3 -> 404
```
List after the edit:
```
Index
Saved Coffee.

Create New

Name	Category	Price	Available	
Tea	Drink	1.80		Edit | Details | Delete
Coffee	Drink	2.40		Edit | Details | Delete
Lemon tart	Cake	3.75		Edit | Details | Delete
```

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/24).
