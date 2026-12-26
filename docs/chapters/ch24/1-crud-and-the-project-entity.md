---
chapter: 24
lesson: 1
---

# CRUD and the Project entity

## What CRUD means {: data-t="182" }

### CRUD: four operations, three languages

{{picture 24-003-0 | CRUD: four operations, three languages. Operation Page HTTP SQL EF Core; Create GET a form, POST it INSERT Add + SaveChangesAsync Read GET a list, GET one item SELECT ToListAsync, FindAsync Update GET a filled form, POST it UPDATE +; SaveChangesAsync Delete GET 'are you sure?', POST DELETE; SaveChangesAsync}}

Let’s connect the four operations with everything you’ve learned so far. Each one appears in three languages: the pages and HTTP requests, the SQL, and the EF Core code. Create: a GET shows an empty form, and a POST sends it. In SQL, an insert. In EF Core, Add, then Save Changes. Read: a GET for a list, or for one item. A select. `ToListAsync`, or `FindAsync`. Update: a GET shows a form, already filled in, and a POST sends the changes. An update. Change a tracked object, then save.

And delete: a GET shows an are you sure page, and a POST really deletes. A delete statement. Remove, then save. Notice that every change uses POST, never GET. You’ll see why that matters in a moment, with a real test.

### The status codes a CRUD app answers with

{{picture 24-004-0 | The status codes a CRUD app answers with. Code Meaning In TaskFlow, when... 200 OK, here's the page a list, a details page, a form (also a form with errors) 302 go to this other address after a successful POST: post, redirect, get 400 bad request a POST without the anti-forgery token; 404 not found an id that doesn't exist, or was deleted}}

Each CRUD request ends with a status code, from Chapter 16. Four of them cover almost everything in this chapter, so let’s put them side by side. 200: here’s the page. A list, a details page, a form, and also a form shown again with error messages. The request worked; the data just wasn’t accepted. 302: go somewhere else. After every successful POST, so refreshing can’t repeat it. 400: bad request. You’ll see it when a POST arrives without the anti-forgery token.

And 404: not found. An id that doesn’t exist, or that someone deleted. Every action that takes an id must be ready for it to be missing.

### CRUD is everywhere

{{picture 24-005-0 | CRUD is everywhere. App Create Read Update Delete; remove a A shop add a product browse products price product A school enrol a pupil class lists new address a pupil leaves A café menu a new cake today's menu a new price off the menu; TaskFlow add task my tasks edit a task delete a task}}

Once you see CRUD, you see it everywhere. A few examples, to make the idea concrete. A shop: add a product, browse them, change a price, remove one. A school: enrol a pupil, print class lists, update an address, and remove a pupil who leaves. A café’s menu, which you’ll build pages for later: a new cake, today’s menu, a new price, and something taken off the menu. And TaskFlow. The details differ, but the four operations, and the five pages, are the same. That’s why learning to build one CRUD section well pays off so many times.

### The five pages of a CRUD section

{{picture 24-006-0 | The five pages of a CRUD section. Page; List; Details; Create; Edit; Delete; Address (projects); /projects; /projects/2; /projects/new; /projects/2/edit; /projects/2/delete; Method(s); GET; GET; GET form, POST; GET form, POST; GET 'are you sure?', POST}}

A complete CRUD section usually has five pages. Here they are for projects, with the addresses we’ll use, which follow the same pattern as TaskFlow’s tasks. The list, at `/projects`. The details of one project, with its id in the address. The create form, at `/projects/new`. The edit form, at the project’s address, `/edit`. And the delete confirmation, `/delete`. Five pages, eight actions in the controller, because three of the pages have both a GET and a POST. Once you’ve built one CRUD section, the next one follows the same shape.

### Creating, as a conversation

{{picture 24-007-0 | Creating, as a conversation. GET /projects/new POST /projects/new Invalid, or name taken? 200: the empty form the form's values 200: the form again, with messages; if fine; GET /projects/2 302 to /projects/2 Valid: INSERT 200: "Added the project..." plus a TempData message SaveChangesAsync}}

Here’s creating, as a conversation between browser and server, which is the same shape for every create and edit in this chapter. The browser asks for the empty form, with a GET. The visitor fills it in, and the browser POSTs the values. If anything is wrong, a missing name, or a name that’s taken, the server answers with the same form, the values, and the messages. Nothing is saved. If everything is fine, the insert is sent.

And the server answers with a redirect, a 302, to the new project’s page, after putting a message in Temp Data. The browser follows it with a GET, and shows the page, with the message. Post, redirect, get: from Chapter 17. Refresh now, and it repeats only the harmless GET.

### TaskFlow’s plan for this chapter

{{picture 24-008-0 | TaskFlow’s plan for this chapter. 1. Project entity 3. Projects CRUD a table, a foreign key, migrations five pages, rules that need data; 6. Scaffolding 4. Deleting safely generated CRUD, reviewed tasks and projects}}

Here’s the plan for the chapter. First, a new entity, Project: a class, a table, a foreign key from tasks, and a migration. Then a rule: two projects can’t have the same name. Making that rule work properly, including capital letters, led to a migration that failed halfway. We’ll look at it closely. Then the five project pages, and rules that need the database to check them. Then deleting, safely, for tasks and projects. Then the case study: two people editing the same task at the same moment. And finally, generating CRUD pages automatically, and reviewing the generated code.

## The Project entity {: data-t="508" }

### Models/Project.cs

{{code 24/TaskFlow/Models/Project.cs 1-12}}

Let’s start. A new entity class, Project, in the Models folder. An Id, which becomes the primary key. A Name. An optional Description: the question mark means it can be null. And a navigation property: a list of task items, called Tasks. It’s not a column. It’s the way to go from a project to its tasks in C#, like the order’s Lines in the last chapter’s café lab.

### One project, many tasks

{{picture 24-010-0 | One project, many tasks. A picture. The text of the lesson describes it.}}

Before the code, the picture. This is the same relationship you designed in SQL in Chapter 22, with the Projects and Tasks tables. One project. Each task can point to one project, through a Project Id column: a foreign key. NULL means the task has no project. And many tasks can point to the same project. One to many. In C#, the foreign key is an int property, and the navigation properties let you go either way: from a task to its project, and from a project to its list of tasks.

### TaskItem: the other side of the relationship

{{code 24/TaskFlow/Models/TaskInput.cs 22-25}}

And task item gets the other side. `ProjectId`: a nullable int. This will be the foreign key column. Nullable, because a task doesn’t have to belong to a project, and because the tasks that already exist don’t belong to one yet. And Project: a navigation property, from a task to its project. Again, not a column. There’s also a property called Version, for the case study later. I’ll show you everything in its final form, but we’ll add the pieces to the database one migration at a time, so each step stays small and easy to check.

### TaskInput: two new fields

{{code 24/TaskFlow/Models/TaskInput.cs 21-36}}

And the form’s input class, `TaskInput`, gets two new properties. `ProjectId`, a nullable int, displayed as Project, optional: what the drop-down sends.

{{code 24/TaskFlow/Models/TaskInput.cs 25-40}}

{{picture 24-013-1 | Question: Why is Taskitem.Projectid an int? (nullable) rather than an int? A) To save space. B) A task may have no project, and existing tasks have none yet. C) EF Core requires it. D) So the id can be negative.}}

And Version: the version the edit form was shown with, which the case study needs. `TaskInput.From` copies both from an existing task, so the edit form starts with the right project selected, and the right version in its hidden field.

### CHECKPOINT - PAUSE AND THINK

{{picture 24-014-0 | Question: Why is Taskitem.Projectid an int? (nullable) rather than an int? A) To save space. B) A task may have no project, and existing tasks have none yet. C) EF Core requires it. D) So the id can be negative. Note: A non-nullable int would force every existing task into some project during the migration.}}

Checkpoint. Why is `ProjectId` a nullable int, with a question mark?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Because a task doesn’t have to belong to a project, and the five tasks that already exist don’t belong to one. A plain int would force a value onto every existing row when the column is added.

</details>

### Data/TaskFlowDbContext.cs: describing the relationship

{{code 24/TaskFlow/Data/TaskFlowDbContext.cs 14-28}}

The context. One new DbSet: Projects.

{{code 24/TaskFlow/Data/TaskFlowDbContext.cs 29-44}}

Then, in On Model Creating, the relationship, described in words that read almost like English. Has one project, with many tasks, has foreign key `ProjectId`. And `OnDelete`, Restrict. That answers an important question: what should happen to a project’s tasks, if someone tries to delete the project? Restrict means: refuse. The database won’t delete a project that still has tasks. We’ll compare this with the other choices later. Then the project’s own rules. The name is required, at most 60 characters. Ignore the `UseCollation` line for now: it’s the fix for a problem you’ll meet very soon. And an index on Name, with `IsUnique`: no two projects can have the same name. The database itself will enforce that.

### A real first attempt: dotnet ef in a freshly copied project

{{picture 24-017-0 | A real first attempt: dotnet ef in a freshly copied project. Real output .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow copied from Chapter 23, without bin and obj; $ dotnet ef migrations add AddProjects; /usr/Lib/dotnet/sdk/10.0.114/Sdks/Microsoft.NET.Sdk/targets/Microsoft.PackageDependencyResol; error NETSDK1004: Assets file '../TaskFlow/obj/project.assets.json'; not found. Run a NuGet package restore to generate this file. Unable to retrieve project metadata. Ensure it's an SDK-style project.}}

Time for a migration. I’d just copied TaskFlow from the last chapter’s folder, without its bin and obj folders, which hold build output and are never shared. I ran dotnet ef migrations add, and got this. Assets file, `project.assets.json`, not found. Run a NuGet package restore. The project’s packages had never been restored in this new folder. The obj folder is where the restore records them, and dotnet ef reads it. The fix is simple: run dotnet build, which restores first, and then the migration command works. You’ll meet this whenever you copy, or download, a project: build it once before using dotnet ef.

### The generated migration: AddProjects

{{code 24/TaskFlow/Migrations/20261108052810_AddProjects.cs 11-26}}

After a build, the migration was created. Let’s read it, as always, before applying it. First: add column `ProjectId` to Tasks, an integer, nullable. Then create table Projects: Id, Name, Description.

{{code 24/TaskFlow/Migrations/20261108052810_AddProjects.cs 36-51}}

Then two indexes: one on `Tasks.ProjectId`, which EF Core adds for every foreign key, because finding a project’s tasks is a common question. And the unique index on the project’s name.

### Guided exercise 1: add Project to your TaskFlow

{{picture 24-020-0 | Guided exercise 1: add Project to your TaskFlow. Step Do this You should see; 1 Add Models/Project.cs (Id, Name, Description, Tasks) dotnet build: succeeded; Add Projectid (int?) and Project? to dotnet build: succeeded}}

And finally, add foreign key, from `Tasks.ProjectId` to `Projects.Id`, with on delete restrict. Readable, and exactly what we described. But the SQL behind that last step is a surprise.

{{picture 24-021-0 | Guided exercise 1: add Project to your TaskFlow. Step Do this You should see; 1 Add Models/Project.cs (Id, Name, Description, Tasks) dotnet build: succeeded 2 Add Projectid (int?) and Project? to dotnet build: succeeded 3 DbSet<Project> Projects; HasOne/WithMany/HasForeignKey/OnDelete(Restrict); dotnet build: succeeded; unique index on Name … The picture shows more.}}

Guided exercise one. Add projects to your own TaskFlow, step by step.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Add the Project class, with its four properties. Add `ProjectId` and Project to task item. Both nullable. In the context: the DbSet, the relationship, `onDelete` restrict, and the unique index on the name. For now, you can leave out the collation; you’ll add it in the next exercise, as I did. Create the migration. If you copied the project, remember to build first. Print the SQL with migrations script, and find the table rebuild. Back up the database, then apply the migration, and check the schema with sqlite3. You should see the foreign key constraint in the Tasks table.

</details>

## Applying the migration {: data-t="931" }

### Starting from Chapter 23’s data

{{picture 24-022-0 | Starting from Chapter 23’s data. Text in a terminal window. The text of the lesson describes it.}}

To make this realistic, I started with a database exactly like the one at the end of the last chapter: the two older migrations applied, and the same five tasks, with write report done, and book dentist added on the day.

{{picture 24-023-0 | Starting from Chapter 23’s data. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow folder; $ dotnet ef migrations list; 20261108045217_InitialCreate; 20261108052810_AddProjects (Pending); 20261108052841_ProjectNamesIgnoreCase (Pending); 20261108052901_AddTaskVersion (Pending)}}

Migrations list: the first two are applied, and three new ones are pending. `AddProjects`, which you’ve just read. And two more you’ll meet in this chapter: Project Names Ignore Case, and Add Task Version. Let’s look at the SQL for the first one before applying it.

### Why test migrations on old data?

{{picture 24-024-0 | Why test migrations on old data? An empty database A database with history; every migration works: there's nothing to real rows: duplicates, NULLs, odd values. copy, convert or collide Where migrations actually fail}}

Why did I bother recreating last chapter’s data, instead of starting from an empty database? Because on an empty database, almost every migration works. There’s nothing to copy, nothing to convert, nothing to collide. Real databases have history: duplicates, empty values, odd values someone typed years ago. That’s where migrations fail, as you’re about to see. So always test a migration on a copy of realistic data, not just on a fresh database.

### The SQL for AddProjects: SQLite rebuilds the Tasks table

{{picture 24-025-0 | The SQL for AddProjects: SQLite rebuilds the Tasks table. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script AddCreatedOn AddProjects; The SQL (`dotnet ef migrations script AddCreatedOn AddProjects`): BEGIN TRANSACTION; ALTER TABLE "Tasks" ADD "ProjectId" INTEGER NULL; CREATE TABLE "Projects" (; "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT, "Name" TEXT NOT NULL, "Description" TEXT NULL; CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId"); CREATE UNIQUE INDEX "IX_Projects_Name" ON "Projects" ("Name")}}

The first part is what you’d expect: alter table Tasks, add `ProjectId`. Create table Projects. The two indexes.

{{picture 24-026-0 | The SQL for AddProjects: SQLite rebuilds the Tasks table. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script AddCreatedOn AddProjects; $ # (part 2); CREATE TABLE "ef_temp_Tasks" (; "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT, "CreatedOn" TEXT NULL, "Done" INTEGER NOT NULL, "Due" TEXT NULL, "Notes" TEXT NULL, "Priority" TEXT NOT NULL DEFAULT 'Medium', "ProjectId" INTEGER NULL, "Title" TEXT NOT NULL, CONSTRAINT "CK_Tasks_Priority" CHECK (Priority IN ('High', 'Medium', 'Low')), CONSTRAINT "FK_Tasks_Projects_ProjectId" … The picture shows more.}}

But then: `CreateTable` EF temp Tasks. A brand-new copy of the Tasks table, with every column, the check constraint, and, at the end, the new foreign key constraint. Then insert into the copy, select everything from the old Tasks table.

{{picture 24-027-0 | The SQL for AddProjects: SQLite rebuilds the Tasks table. Real output - .NET SDK 10.0.114 EF Core 10.0.14 - dotnet ef migrations script AddCreatedOn AddProjects; $ # (part 3); PRAGMA foreign_keys = 0; BEGIN TRANSACTION; DROP TABLE "Tasks"; ALTER TABLE "ef_temp_Tasks" RENAME TO "Tasks"; COMMIT; PRAGMA foreign_keys = 1; BEGIN TRANSACTION; CREATE INDEX "IX_Tasks_Due" ON "Tasks" ("Due"); CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId"); COMMIT; INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion"); VALUES ('20261108052810_AddProjects', '10.0.14')}}

Then, foreign keys off, drop the old table, and rename the copy to Tasks. Foreign keys back on, the indexes recreated, and the history row. Why all this? SQLite’s alter table can add a column, but it can’t add a foreign key constraint to a table that already exists. So EF Core does what an expert would do by hand: build a new table with the constraint, copy the rows across, and swap the tables. It’s called a table rebuild.

Notice one detail: it happens in several separate transactions, with begin and commit more than once. Remember that. It will matter in a few minutes.

### Applied, and checked

{{picture 24-028-0 | Applied, and checked. Real output - sqlite3 3.45.1 - in the TaskFlow folder; $ dotnet ef database update AddProjects; CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId"); INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion"); VALUES ('20261108052810_AddProjects', '10.0.14'); DELETE FROM; Done.}}

I applied it with database update, `AddProjects`. The last few commands: the indexes, the history row, and done.

{{picture 24-029-0 | Applied, and checked. Real output - sqlite3 3.45.1 - in the TaskFlow folder; $ sqlite3 taskflow.db ".schema Projects" ".schema Tasks"; CREATE TABLE IF NOT EXISTS "Projects" (; "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT, "Name" TEXT NOT NULL, "Description" TEXT NULL; CREATE UNIQUE INDEX "IX_Projects_Name" ON "Projects" ("Name"); CREATE TABLE IF NOT EXISTS "Tasks" ( … The picture shows more.}}

And sqlite3 confirms it. The Projects table, with its unique index on Name. And the Tasks table, rebuilt: the same columns, plus `ProjectId`, and the foreign key constraint, references Projects, `onDelete` restrict. The five tasks were copied across with their ids, so nothing was lost.

### CHECKPOINT - PAUSE AND THINK

{{picture 24-030-0 | Question: The AddProjects migration rebuilt the Tasks table. What happened to the five existing tasks? A) They were deleted. B) They were copied into the new table, with the same ids. C) Only finished tasks were kept. D) They were moved to Projects.}}

A checkpoint. The migration rebuilt the Tasks table: create a copy, drop the old one, rename. What happened to the five tasks that were already there?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 24-030-2 | Question: The AddProjects migration rebuilt the Tasks table. What happened to the five existing tasks? A) They were deleted. B) They were copied into the new table, with the same ids. C) Only finished tasks were kept. D) They were moved to Projects. Note: INSERT INTO ef_temp_Tasks ... SELECT ... FROM Tasks copies every row, ids included.}}

B. They were copied across, with the same ids, by the insert into, select from, before the old table was dropped. That’s why a rebuild is safe when it finishes. As you’ll see, the danger is when it doesn’t.

</details>
