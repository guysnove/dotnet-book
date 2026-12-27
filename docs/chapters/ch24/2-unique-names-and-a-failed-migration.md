---
chapter: 24
lesson: 2
---

# Unique names, and a failed migration

## Unique names, and capital letters {: data-t="1163" }

### A rule: no two projects with the same name

> **Is “Office move” the same name as “office move”?**
>
> For people, yes. For SQLite’s default comparison, no. Let’s test it.

Now the unique name rule. The unique index should stop two projects from having the same name. But here’s a question worth asking before you trust it: is “Office move”, with a capital O, the same name as “office move”, all small letters? To a person, obviously yes. Two projects called “Office move” would be confusing. But SQLite compares text exactly, character by character, unless you tell it otherwise. Don’t guess: test it.

### The unique index only stops exact copies

```text
$ sqlite3 -echo taskflow.db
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

Three `INSERT`s. “Office move”: accepted. “Office move” again, exactly the same: refused by the unique constraint. That part works. But “office move”, in small letters: accepted. The `SELECT` shows both rows. Two projects whose names differ only in capitals. This is SQLite’s default comparison, called `BINARY`: two texts are equal only if every character is identical. A capital O and a small o are different characters. So we need to tell SQLite that this column should ignore capital letters.

### Ways to make names compare sensibly

| Approach | How | Trade-off |
| --- | --- | --- |
| NOCASE collation (TaskFlow) | `UseCollation("NOCASE")` | SQLite only; ignores case for A–Z only |
| Store a normalised copy | a NameKey column: `Name.Trim().ToUpperInvariant()`, unique | an extra column to keep in step |
| Check only in C# | `ToLower()` on both sides in a query | no guarantee when two save at once |

There’s more than one way to make names compare the way people expect. Let’s see the options before choosing. A collation on the column, `NOCASE`, which TaskFlow uses. One line, and the database does the work everywhere: in the unique index, in `WHERE` clauses, in sorting. The trade-offs: it’s specific to SQLite, other databases have their own collations, and SQLite’s `NOCASE` only folds the 26 letters A to Z. An accented capital, like an É, isn’t matched with é. Or store a normalised copy of the name in a second column, for example trimmed and in capitals, and put the unique index on that. Works on any database, and for any letters your normalising code handles.

But it’s an extra column to keep up to date. Or check only in C#, with `ToLower` on both sides, like the last chapter’s search. That’s fine for searching, but not for a rule: without an index, two people saving at the same moment can still both succeed.

### The fix: a collation that ignores capitals

{{code 24/TaskFlow/Data/TaskFlowDbContext.cs 37-43}}

A collation is a set of rules for comparing and sorting text. SQLite has one called `NOCASE`, which ignores the difference between capital and small letters, for the English alphabet. In EF Core, it’s `UseCollation("NOCASE")`, on the name property. With it, the unique index treats “office move” and “Office Move” as the same name, and so do comparisons like `WHERE Name = …`. Then: `dotnet ef migrations add ProjectNamesIgnoreCase`.

### The SQL for ProjectNamesIgnoreCase

```text
$ dotnet ef migrations script AddProjects ProjectNamesIgnoreCase   # transaction 1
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
```

Again, SQLite can’t change a column’s collation in place, so it’s another table rebuild, this time of `Projects`. Transaction one: create the new table, with `COLLATE NOCASE` on `Name`, and copy the rows.

```text
# transactions 2 and 3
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

Transaction two: drop the old table, rename the new one. Transaction three: create the unique index. Then the history row. Now think about our data. It contains “Office move” and “office move”. Under the new rule, those are the same name. So what will happen when the unique index is created?

## A migration that failed halfway {: data-t="1403" }

### First, a backup

```text
$ sqlite3 taskflow.db ".backup taskflow-before-nocase.db"
(no output: done)
$ ls taskflow*.db
taskflow-before-nocase.db
taskflow.db
```

Before changing a database’s structure, take a backup. Sqlite3 has a command for it: `.backup`, and a file name. It makes a complete, consistent copy, even if the app is running. Then `ls` shows both files. Copying a file by hand also works, but only when nothing is using the database. This habit costs a second, and it’s the difference between an annoying morning and a disaster. Chapter 29 covers backups for a live app.

### dotnet ef database update: it fails

```text
$ dotnet ef database update ProjectNamesIgnoreCase   # (the SQL it ran, part 1)
CREATE TABLE "ef_temp_Projects" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT,
    "Description" TEXT NULL,
    "Name" TEXT COLLATE NOCASE NOT NULL
);
INSERT INTO "ef_temp_Projects" ("Id", "Description", "Name")
SELECT "Id", "Description", "Name"
FROM "Projects";
```

I applied it. Here’s EF Core’s log, shortened to the SQL. The new table was created, and the rows copied, in the first transaction.

```text
# (part 2)
PRAGMA foreign_keys = 0;
DROP TABLE "Projects";
ALTER TABLE "ef_temp_Projects" RENAME TO "Projects";
PRAGMA foreign_keys = 1;
CREATE UNIQUE INDEX "IX_Projects_Name" ON "Projects" ("Name");
# …and the error at the end
SQLite Error 19: 'UNIQUE constraint failed: Projects.Name'.
```

Then the old `Projects` table was dropped, and the new one renamed. Foreign keys back on. And then came the unique index. It failed, with SQLite error 19: the unique constraint on `Projects.Name`. As predicted: under the new collation, the two rows have the same name, so a unique index is impossible. The command stopped, with an error. So far, that’s the database doing its job.

### But what state is the database in now?

```text
$ dotnet ef migrations list
20261108052810_AddProjects
20261108052841_ProjectNamesIgnoreCase (Pending)
20261108052901_AddTaskVersion (Pending)
```

Here’s the important question: after a failure, what state is the database in? `migrations list` says that `ProjectNamesIgnoreCase` is still pending. You might conclude that nothing happened. Let’s check, instead of assuming.

```text
$ sqlite3 taskflow.db ".schema Projects" ".indexes Projects" "SELECT * FROM Projects"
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

The schema of `Projects`: `Description` now comes before `Name`, and `Name` has `COLLATE NOCASE`. That’s the new table. The rebuild happened. And `.indexes` printed nothing: the unique index on `Name` is gone. The old one was dropped with the old table, and the new one failed. So the database is half-changed. The first two transactions were committed, and only the third failed. The table is new, the rule that made the change worthwhile is missing, and EF Core’s history says the migration never happened. Right now, nothing stops duplicate project names at all.

### The danger: comparisons already ignore capitals

```text
$ sqlite3 -echo taskflow.db
SELECT Id, Name FROM Projects WHERE Name = 'office move';
+----+-------------+
| Id |    Name     |
+----+-------------+
| 1  | Office move |
| 2  | office move |
+----+-------------+
```

And there’s a trap. To clean up, you might write: `DELETE FROM Projects WHERE Name = 'office move'`, in small letters. But the column is now `NOCASE`, so let’s first run a `SELECT` with that condition. Two rows: “Office move”, and “office move”. Both match, because the comparison now ignores capitals. That `DELETE` would have removed both projects, the one you wanted to keep as well. In my first attempt at this chapter, that’s exactly what happened: `changes()` said two. A `SELECT` with the same `WHERE` clause, before a `DELETE`, is the habit from Chapter 22 that catches this.

### Quick check

{{ask ch24-nocase}}

### Fix the data, by Id, then apply again

So I deleted the duplicate by its `Id`: `WHERE Id = 2`. The primary key can only ever match one row. `changes()` said 1.

```text
$ sqlite3 -echo taskflow.db
DELETE FROM Projects WHERE Id = 2;
SELECT changes();
+-----------+
| changes() |
+-----------+
| 1         |
+-----------+
```

Then I applied the migration again. It ran the rebuild once more, on the already-rebuilt table, and this time, `CREATE UNIQUE INDEX` succeeded, and the history row was written.

```text
$ sqlite3 -echo taskflow.db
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

And the test that matters: insert “OFFICE MOVE”, in capitals. Refused by the unique constraint. The `SELECT` finds “Office move” when you search in capitals. And `.indexes` shows the index is back. The rule now works the way a person would expect.

### What this taught us

- **Clean the data first:** before tightening a rule (unique, NOT NULL, a CHECK), query for rows that break it. Fix them, then migrate.
- **Back up before migrating:** `sqlite3 .backup`, or your hosting’s backup. Then a failure is an inconvenience.
- **After a failure, look:** read the schema and the data. “Pending” doesn’t mean “nothing changed”.
- **Delete by key:** `WHERE Id = …`, after a SELECT with the same WHERE.

Four lessons from that experience, which are worth more than a migration that simply worked. One: before you tighten a rule, like `UNIQUE`, or `NOT NULL`, or a `CHECK` constraint, query for rows that already break it, and fix them first. The migration can’t decide which duplicate to keep: you have to. Two: back up before every migration on data you care about. Three: after a failure, look at the actual schema and data. Pending doesn’t mean nothing changed. With SQLite, migrations that rebuild a table run in several transactions, so a failure in the last one can leave the earlier ones done. And four: when cleaning up by hand, delete by primary key, after a `SELECT` with the same `WHERE` clause.

### Before tightening a rule: find the rows that break it

```text
$ SELECT lower(Name) AS SameName, COUNT(*) AS Times
  FROM Projects GROUP BY lower(Name) HAVING COUNT(*) > 1;
+-------------+-------+
|  SameName   | Times |
+-------------+-------+
| office move | 2     |
+-------------+-------+
```

How would you find the duplicates before migrating? With the SQL from Chapter 22: `GROUP BY` the lower-case name, `HAVING` a count greater than one. I ran it on a table holding the same two rows, “Office move” and “office move”. It found one group, with two rows. Every group it lists is a set of names that would collide under the new rule. Run that query, decide which rows to keep, rename or delete the others by id, and only then migrate.

For a rule like `NOT NULL`, look for rows where the column is NULL. For a `CHECK` constraint, look for rows where the condition is false. Always the same idea: look for the rows that would break the rule, before the rule exists.

### Guided exercise 2: names that ignore capitals

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | sqlite3: INSERT 'Office move', then 'office move' | both accepted |
| 2 | Add `UseCollation("NOCASE")`; `migrations add ProjectNamesIgnoreCase` | AlterColumn … collation: "NOCASE" |
| 3 | `sqlite3 taskflow.db ".backup before-nocase.db"` | a second .db file |
| 4 | Find duplicates with `GROUP BY lower(Name) … HAVING COUNT(*) > 1` | one group: office move, 2 |
| 5 | `DELETE FROM Projects WHERE Id = <the duplicate's id>` | changes() = 1 |
| 6 | `dotnet ef database update`; then INSERT 'OFFICE MOVE' | Done. Then: UNIQUE constraint failed |

Guided exercise two. Reproduce the capitals problem, and fix it the safe way, in the right order. Insert “Office move” and “office move” with sqlite3. Both are accepted. Add the collation, and create the migration. Read it: `AlterColumn`, with the collation `NOCASE`. Back up the database. Find the duplicates with the `GROUP BY` query, before migrating. Delete the duplicate by its id. `changes()` should say 1. Apply the migration, and test: inserting “OFFICE MOVE” must now be refused.

If you want to see the half-finished state for yourself, skip step five on a copy of your database, and inspect it afterwards.

### The third migration: AddTaskVersion

```text
$ dotnet ef migrations script ProjectNamesIgnoreCase AddTaskVersion
BEGIN TRANSACTION;
ALTER TABLE "Tasks" ADD "Version" INTEGER NOT NULL DEFAULT 0;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261108052901_AddTaskVersion', '10.0.14');

COMMIT;
```

The last migration is simple, and you’ll understand its purpose in the case study. An `ALTER TABLE` adds `Version` to `Tasks`: an integer, `NOT NULL`, with a default of 0. Existing tasks all get version zero. No rebuild this time: adding a plain column is something SQLite can do directly. This one I let the app apply when it started, with `MigrateAsync`, as in the last chapter.

### A new computer: all five migrations, then the samples

```text
$ rm taskflow.db*; dotnet run
Applying migration '20261108045217_InitialCreate'.
Applying migration '20261108045440_AddCreatedOn'.
Applying migration '20261108052810_AddProjects'.
Applying migration '20261108052841_ProjectNamesIgnoreCase'.
Applying migration '20261108052901_AddTaskVersion'.
```

And the check every migration story should end with: a brand-new computer. I deleted the database, and started the app. All five migrations were applied in order, including both table rebuilds. With no duplicate names in an empty database, the unique index was created without trouble.

```text
# then the sample data
SQL> INSERT INTO "Projects" ("Description", "Name")
SQL> INSERT INTO "Projects" ("Description", "Name")
SQL> INSERT INTO "Tasks" ("CreatedOn", "Done", "Due", "Notes", "Priority", "ProjectId", "Title", "Version")
SQL> INSERT INTO "Tasks" ("CreatedOn", "Done", "Due", "Notes", "Priority", "ProjectId", "Title", "Version")
SQL> INSERT INTO "Tasks" ("CreatedOn", "Done", "Due", "Notes", "Priority", "ProjectId", "Title", "Version")
SQL> INSERT INTO "Tasks" ("CreatedOn", "Done", "Due", "Notes", "Priority", "ProjectId", "Title", "Version")
```

Then the sample data: two `INSERT`s into `Projects`, then four into `Tasks`. EF Core inserted the projects first, because two tasks need their ids for `ProjectId`. You add objects, and EF Core works out the order.

```text
$ sqlite3 taskflow.db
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

Sqlite3 shows the result. Notice the tasks’ ids: “Renew licence” got 1, and “Write report” got 3, which isn’t the order they’re written in `SampleData`. EF Core is free to order the inserts as it likes. That’s a good reminder: an id is just an identifier. Never rely on ids being in any particular order.

### Migrations in this chapter: what to remember

- Build a copied project before `dotnet ef`.
- SQLite rebuilds tables for some changes.
- Rebuilds run in several transactions.
- Find rule-breaking rows before migrating.
- Back up; after a failure, read the schema.

Before we build the pages, here’s what to remember about this chapter’s migrations. A copied or downloaded project must be built, or restored, before `dotnet ef` can read it. Adding a foreign key, or changing a collation, makes SQLite rebuild the table: copy, drop, rename. Those steps run in several transactions, so a failure can leave some of them done. Before tightening a rule, query for rows that break it, and fix them. Back up first, and after any failure, look at the real schema and data.
