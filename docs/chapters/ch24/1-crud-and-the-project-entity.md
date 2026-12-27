---
chapter: 24
lesson: 1
---

# CRUD and the Project entity

## What CRUD means {: data-t="182" }

### CRUD: four operations, three languages

| Operation | Page / HTTP | SQL | EF Core |
| --- | --- | --- | --- |
| Create | GET a form, POST it | INSERT | Add + SaveChangesAsync |
| Read | GET a list, GET one item | SELECT | ToListAsync, FindAsync |
| Update | GET a filled form, POST it | UPDATE | change + SaveChangesAsync |
| Delete | GET “are you sure?”, POST | DELETE | Remove + SaveChangesAsync |

Let’s connect the four operations with everything you’ve learned so far. Each one appears in three languages: the pages and HTTP requests, the SQL, and the EF Core code. Create: a GET shows an empty form, and a POST sends it. In SQL, an `INSERT`. In EF Core, `Add`, then `SaveChangesAsync`. Read: a GET for a list, or for one item. A `SELECT`. `ToListAsync`, or `FindAsync`. Update: a GET shows a form, already filled in, and a POST sends the changes. An `UPDATE`. Change a tracked object, then save.

And delete: a GET shows an “are you sure?” page, and a POST really deletes. A `DELETE` statement. `Remove`, then save. Notice that every change uses POST, never GET. You’ll see why that matters in a moment, with a real test.

### The status codes a CRUD app answers with

| Code | Meaning | In TaskFlow, when… |
| --- | --- | --- |
| 200 | OK, here’s the page | a list, a details page, a form (also a form with errors) |
| 302 | go to this other address | after a successful POST: post, redirect, get |
| 400 | bad request | a POST without the anti-forgery token |
| 404 | not found | an id that doesn’t exist, or was deleted |

Each CRUD request ends with a status code, from Chapter 16. Four of them cover almost everything in this chapter, so let’s put them side by side. 200: here’s the page. A list, a details page, a form, and also a form shown again with error messages. The request worked; the data just wasn’t accepted. 302: go somewhere else. After every successful POST, so refreshing can’t repeat it. 400: bad request. You’ll see it when a POST arrives without the anti-forgery token.

And 404: not found. An id that doesn’t exist, or that someone deleted. Every action that takes an id must be ready for it to be missing.

### CRUD is everywhere

| App | Create | Read | Update | Delete |
| --- | --- | --- | --- | --- |
| A shop | add a product | browse products | change a price | remove a product |
| A school | enrol a pupil | class lists | new address | a pupil leaves |
| A café menu | a new cake | today’s menu | a new price | off the menu |
| TaskFlow | add a task | my tasks | edit a task | delete a task |

Once you see CRUD, you see it everywhere. A few examples, to make the idea concrete. A shop: add a product, browse them, change a price, remove one. A school: enrol a pupil, print class lists, update an address, and remove a pupil who leaves. A café’s menu, which you’ll build pages for later: a new cake, today’s menu, a new price, and something taken off the menu. And TaskFlow. The details differ, but the four operations, and the five pages, are the same. That’s why learning to build one CRUD section well pays off so many times.

### The five pages of a CRUD section

| Page | Address (projects) | Method(s) |
| --- | --- | --- |
| List | /projects | GET |
| Details | /projects/2 | GET |
| Create | /projects/new | GET form, POST |
| Edit | /projects/2/edit | GET form, POST |
| Delete | /projects/2/delete | GET “are you sure?”, POST |

A complete CRUD section usually has five pages. Here they are for projects, with the addresses we’ll use, which follow the same pattern as TaskFlow’s tasks. The list, at `/projects`. The details of one project, with its id in the address. The create form, at `/projects/new`. The edit form, at `/projects/{id}/edit`. And the delete confirmation, at `/projects/{id}/delete`. Five pages, eight actions in the controller, because three of the pages have both a GET and a POST. Once you’ve built one CRUD section, the next one follows the same shape.

{{ask ch24-crud}}

### Creating, as a conversation

{{picture 24-007-0 | A diagram. GET /projects/new answers 200 with the empty form. POST /projects/new sends the form’s values. Invalid, or the name is taken: 200, the form again with messages. If it’s fine: INSERT with SaveChangesAsync, then 302 to /projects/2 plus a TempData message, and GET /projects/2 shows “Added the project…”.}}

Here’s creating, as a conversation between browser and server, which is the same shape for every create and edit in this chapter. The browser asks for the empty form, with a GET. The visitor fills it in, and the browser POSTs the values. If anything is wrong, a missing name, or a name that’s taken, the server answers with the same form, the values, and the messages. Nothing is saved. If everything is fine, the `INSERT` is sent.

And the server answers with a redirect, a 302, to the new project’s page, after putting a message in `TempData`. The browser follows it with a GET, and shows the page, with the message. Post, redirect, get: from Chapter 17. Refresh now, and it repeats only the harmless GET.

### TaskFlow’s plan for this chapter

1. **Project entity:** a table, a foreign key, migrations.
2. **Unique names:** and a migration that went wrong.
3. **Projects CRUD:** five pages, rules that need data.
4. **Deleting safely:** tasks and projects.
5. **Case study:** two people, one task.
6. **Scaffolding:** generated CRUD, reviewed.

Here’s the plan for the chapter. First, a new entity, Project: a class, a table, a foreign key from tasks, and a migration. Then a rule: two projects can’t have the same name. Making that rule work properly, including capital letters, led to a migration that failed halfway. We’ll look at it closely. Then the five project pages, and rules that need the database to check them. Then deleting, safely, for tasks and projects. Then the case study: two people editing the same task at the same moment. And finally, generating CRUD pages automatically, and reviewing the generated code.

## The Project entity {: data-t="508" }

### Models/Project.cs

{{code 24/TaskFlow/Models/Project.cs 1-12}}

Let’s start. A new entity class, `Project`, in the `Models` folder. An `Id`, which becomes the primary key. A `Name`. An optional `Description`: the question mark means it can be null. And a navigation property: a list of `TaskItem` objects, called `Tasks`. It’s not a column. It’s the way to go from a project to its tasks in C#, like the order’s Lines in the last chapter’s café lab.

### One project, many tasks

{{picture 24-010-0 | A diagram. The table Projects has Id, Name (unique) and Description. The foreign key Tasks.ProjectId points to Projects.Id, and NULL means no project. One project has many tasks.}}

Before the code, the picture. This is the same relationship you designed in SQL in Chapter 22, with the Projects and Tasks tables. One project. Each task can point to one project, through a `ProjectId` column: a foreign key. NULL means the task has no project. And many tasks can point to the same project. One to many. In C#, the foreign key is an `int?` property, and the navigation properties let you go either way: from a task to its project, and from a project to its list of tasks.

### TaskItem: the other side of the relationship

{{code 24/TaskFlow/Models/TaskInput.cs 22-25}}

And `TaskItem` gets the other side. `ProjectId`: a nullable `int`. This will be the foreign key column. Nullable, because a task doesn’t have to belong to a project, and because the tasks that already exist don’t belong to one yet. And `Project`: a navigation property, from a task to its project. Again, not a column. There’s also a property called `Version`, for the case study later. I’ll show you everything in its final form, but we’ll add the pieces to the database one migration at a time, so each step stays small and easy to check.

### TaskInput: two new fields

{{code 24/TaskFlow/Models/TaskInput.cs 21-36}}

And the form’s input class, `TaskInput`, gets two new properties. `ProjectId`, a nullable `int`, with a label that says it’s optional: what the drop-down sends.

{{code 24/TaskFlow/Models/TaskInput.cs 25-40}}

And `Version`: the version the edit form was shown with, which the case study needs. `TaskInput.From` copies both from an existing task, so the edit form starts with the right project selected, and the right version in its hidden field.

### Quick check

{{ask ch24-nullable}}

### Data/TaskFlowDbContext.cs: describing the relationship

{{code 24/TaskFlow/Data/TaskFlowDbContext.cs 14-28}}

The context. One new `DbSet`: `Projects`.

{{code 24/TaskFlow/Data/TaskFlowDbContext.cs 29-44}}

Then, in `OnModelCreating`, the relationship, described in words that read almost like English: `HasOne`, `WithMany`, `HasForeignKey`. A task has one project, with many tasks, and the foreign key is `ProjectId`. Then `OnDelete`, with `Restrict`. That answers an important question: what should happen to a project’s tasks, if someone tries to delete the project? `Restrict` means: refuse. The database won’t delete a project that still has tasks. We’ll compare this with the other choices later. Then the project’s own rules. The name is required, at most 60 characters. Ignore the `UseCollation` line for now: it’s the fix for a problem you’ll meet very soon. And an index on `Name`, with `IsUnique`: no two projects can have the same name. The database itself will enforce that.

### A real first attempt: dotnet ef in a freshly copied project

```text
$ dotnet ef migrations add AddProjects
/usr/lib/dotnet/sdk/10.0.114/Sdks/Microsoft.NET.Sdk/targets/Microsoft.PackageDependencyResol
  ution.targets(266,5): error NETSDK1004: Assets file '…/TaskFlow/obj/project.assets.json'
  not found. Run a NuGet package restore to generate this file.
Unable to retrieve project metadata. Ensure it's an SDK-style project.
```

Time for a migration. I’d just copied TaskFlow from the last chapter’s folder, without its `bin` and `obj` folders, which hold build output and are never shared. I ran `dotnet ef migrations add`, and got this error: the assets file, `project.assets.json`, wasn’t found. The project’s packages had never been restored in this new folder. The `obj` folder is where the restore records them, and `dotnet ef` reads it. The fix is simple: run `dotnet build`, which restores first, and then the migration command works. You’ll meet this whenever you copy, or download, a project: build it once before using `dotnet ef`.

### The generated migration: AddProjects

{{code 24/TaskFlow/Migrations/20261108052810_AddProjects.cs 11-26}}

After a build, the migration was created. Let’s read it, as always, before applying it. First, it adds the column `ProjectId` to `Tasks`, a nullable integer. Then it creates the `Projects` table: `Id`, `Name`, `Description`.

{{code 24/TaskFlow/Migrations/20261108052810_AddProjects.cs 36-51}}

Then two indexes: one on `Tasks.ProjectId`, which EF Core adds for every foreign key, because finding a project’s tasks is a common question. And the unique index on the project’s name.

### Guided exercise 1: add Project to your TaskFlow

And finally, it adds the foreign key, from `Tasks.ProjectId` to `Projects.Id`, with `Restrict` for deletes. Readable, and exactly what we described. But the SQL behind that last step is a surprise.

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Add Models/Project.cs (Id, Name, Description, Tasks) | `dotnet build`: succeeded |
| 2 | Add ProjectId (`int?`) and `Project?` to TaskItem | `dotnet build`: succeeded |
| 3 | `DbSet<Project> Projects`; HasOne / WithMany / HasForeignKey / OnDelete(Restrict); unique index on Name | `dotnet build`: succeeded |
| 4 | `dotnet ef migrations add AddProjects` | a migration with CreateTable, AddForeignKey |
| 5 | `dotnet ef migrations script <your last> AddProjects` | `CREATE TABLE "ef_temp_Tasks" …` |
| 6 | `sqlite3 taskflow.db ".backup before-projects.db"`, then `dotnet ef database update` | Done. Then `.schema Tasks` shows the FOREIGN KEY |

Guided exercise one. Add projects to your own TaskFlow, step by step.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Add the `Project` class, with its four properties. Add `ProjectId` and `Project` to `TaskItem`. Both nullable. In the context: the `DbSet`, the relationship, with `Restrict`, and the unique index on the name. For now, you can leave out the collation; you’ll add it in the next exercise, as I did. Create the migration. If you copied the project, remember to build first. Print the SQL with `migrations script`, and find the table rebuild. Back up the database, then apply the migration, and check the schema with sqlite3. You should see the foreign key constraint in the `Tasks` table.

</details>

## Applying the migration {: data-t="931" }

### Starting from Chapter 23’s data

```text
$ dotnet ef database update AddCreatedOn   # the two Chapter 23 migrations
…
Done.
$ sqlite3 taskflow.db   # the five tasks from the end of Chapter 23
+----+-----------------+----------+------------+------+
| Id |      Title      | Priority |    Due     | Done |
+----+-----------------+----------+------------+------+
| 1  | Write report    | High     | 2026-11-06 | 1    |
| 2  | Call supplier   | High     | 2026-11-09 | 0    |
| 3  | Renew licence   | Medium   | 2026-11-13 | 0    |
| 4  | Plan team lunch | Low      |            | 0    |
| 5  | Book dentist    | Low      |            | 0    |
+----+-----------------+----------+------------+------+
```

To make this realistic, I started with a database exactly like the one at the end of the last chapter: the two older migrations applied, and the same five tasks, with “Write report” done, and “Book dentist” added on the day.

```text
$ dotnet ef migrations list
20261108045217_InitialCreate
20261108045440_AddCreatedOn
20261108052810_AddProjects (Pending)
20261108052841_ProjectNamesIgnoreCase (Pending)
20261108052901_AddTaskVersion (Pending)
```

`migrations list` shows that the first two are applied, and three new ones are pending. `AddProjects`, which you’ve just read. And two more you’ll meet in this chapter: `ProjectNamesIgnoreCase`, and `AddTaskVersion`. Let’s look at the SQL for the first one before applying it.

### Why test migrations on old data?

- **An empty database:** every migration works. There’s nothing to copy, convert or collide.
- **A database with history:** real rows, with duplicates, NULLs and odd values. This is where migrations actually fail.

Why did I bother recreating last chapter’s data, instead of starting from an empty database? Because on an empty database, almost every migration works. There’s nothing to copy, nothing to convert, nothing to collide. Real databases have history: duplicates, empty values, odd values someone typed years ago. That’s where migrations fail, as you’re about to see. So always test a migration on a copy of realistic data, not just on a fresh database.

### The SQL for AddProjects: SQLite rebuilds the Tasks table

```text
$ dotnet ef migrations script AddCreatedOn AddProjects   # (part 1)
BEGIN TRANSACTION;
ALTER TABLE "Tasks" ADD "ProjectId" INTEGER NULL;

CREATE TABLE "Projects" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NULL
);

CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId");

CREATE UNIQUE INDEX "IX_Projects_Name" ON "Projects" ("Name");
```

The first part is what you’d expect: an `ALTER TABLE` that adds `ProjectId`, a `CREATE TABLE` for `Projects`, and the two indexes.

```text
# (part 2)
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
```

But then it creates a table called `ef_temp_Tasks`: a brand-new copy of the `Tasks` table, with every column, the `CHECK` constraint, and, at the end, the new foreign key constraint. Then it copies everything from the old `Tasks` table into it.

```text
# (part 3)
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

Then, foreign keys off, drop the old table, and rename the copy to `Tasks`. Foreign keys back on, the indexes recreated, and the history row. Why all this? SQLite’s `ALTER TABLE` can add a column, but it can’t add a foreign key constraint to a table that already exists. So EF Core does what an expert would do by hand: build a new table with the constraint, copy the rows across, and swap the tables. It’s called a table rebuild.

Notice one detail: it happens in several separate transactions, with `BEGIN` and `COMMIT` more than once. Remember that. It will matter in a few minutes.

### Applied, and checked

```text
$ dotnet ef database update AddProjects
…
CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId");
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261108052810_AddProjects', '10.0.14');
DELETE FROM "__EFMigrationsLock";
Done.
```

I applied it with `dotnet ef database update AddProjects`. The last few commands create the indexes, and add the history row.

```text
$ sqlite3 taskflow.db ".schema Projects" ".schema Tasks"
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

And sqlite3 confirms it. The `Projects` table, with its unique index on `Name`. And the `Tasks` table, rebuilt: the same columns, plus `ProjectId`, and the foreign key constraint, with `ON DELETE RESTRICT`. The five tasks were copied across with their ids, so nothing was lost.

### Quick check

{{ask ch24-rebuild}}
