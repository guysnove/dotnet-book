---
chapter: 24
lesson: 2
---

# Unique names, and a failed migration

## Unique names, and capital letters {: data-t="1163" }

### A rule: no two projects with the same name

{{picture 24-031-0 | A rule: no two projects with the same name. Is 'Office move' the same name as 'office move'? For people, yes. For SQLite's default comparison, no. Let's test it.}}

Now the unique name rule. The unique index should stop two projects from having the same name. But here’s a question worth asking before you trust it: is Office move, with a capital O, the same name as office move, all small letters? To a person, obviously yes. Two projects called office move would be confusing. But SQLite compares text exactly, character by character, unless you tell it otherwise. Don’t guess: test it.

### The unique index only stops exact copies

{{picture 24-032-0 | The unique index only stops exact copies. Real output - sqlite3 3.45.1 - in the TaskFlow folder $ sqlite3 -echo taskflow.db INSERT INTO Projects (Name) VALUES (‘Office move'); INSERT INTO Projects (Name) VALUES ('Office move'); INSERT INTO Projects (Name) VALUES (‘office move'); SELECT * FROM Projects; t----$--- 2-2-2 too -- Ht | Id | Name | Description I t----$--- 2-2-2 eto nt | 1 | Office move | | | 2 I office move…}}

Three inserts. Office move: accepted. Office move again, exactly the same: refused, unique constraint failed. That part works. But office move, in small letters: accepted. The select shows both rows. Two projects whose names differ only in capitals. This is SQLite’s default comparison, called BINARY: two texts are equal only if every character is identical. A capital O and a small o are different characters. So we need to tell SQLite that this column should ignore capital letters.

### Ways to make names compare sensibly

{{picture 24-033-0 | Ways to make names compare sensibly. Approach How Trade-off NOCASE collation SQLite only; ignores case for (TaskFlow) UseCollation('NOCASE') A-Z only Store a normalised copy a NameKey column: an extra column to keep in step Name.Trim().ToUpperlInvariant(), unique no guarantee when two save at Check only in C# ToLower() on both sides in a query once}}

There’s more than one way to make names compare the way people expect. Let’s see the options before choosing. A collation on the column, NOCASE, which TaskFlow uses. One line, and the database does the work everywhere: in the unique index, in where clauses, in sorting. The trade-offs: it’s specific to SQLite, other databases have their own collations, and SQLite’s NOCASE only folds the 26 letters A to Z. An accented capital, like an É, isn’t matched with é. Or store a normalised copy of the name in a second column, for example trimmed and in capitals, and put the unique index on that. Works on any database, and for any letters your normalising code handles.

But it’s an extra column to keep up to date. Or check only in C#, with to lower on both sides, like the last chapter’s search. That’s fine for searching, but not for a rule: without an index, two people saving at the same moment can still both succeed.

### The fix: a collation that ignores capitals

{{picture 24-034-0 | The fix: a collation that ignores capitals. TaskFlow/Data/TaskFlowDbContext.cs modelBuilder.Entity<Project>(project => project.Property(p => p.Name).IsRequired() .HasMaxLength(60) UseCollation('NOCASE') ; project.HasIndex(p => p.Name).IsUnique(); project.Property(p => p.Description) .HasMaxLength(300); hn;}}

A collation is a set of rules for comparing and sorting text. SQLite has one called NOCASE, which ignores the difference between capital and small letters, for the English alphabet. In EF Core, `UseCollation`, NOCASE, on the name property. With it, the unique index treats office move and Office Move as the same name, and so do comparisons like where name equals. Then: dotnet ef migrations add, Project Names Ignore Case.

### The SQL for ProjectNamesIgnoreCase

{{picture 24-035-0 | The SQL for ProjectNamesIgnoreCase. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script AddProjects ProjectNamesIgnoreCase $ dotnet ef migrations script AddProjects ProjectNamesIgnoreCase # transaction 1 BEGIN TRANSACTION; CREATE TABLE 'ef_temp_Projects' ( 'Td' INTEGER NOT NULL CONSTRAINT 'PK_Projects' PRIMARY KEY AUTOINCREMENT, 'Description' TEXT NULL, 'Name' TEXT COLLATE NOCASE NOT NULL …}}

Again, SQLite can’t change a column’s collation in place, so it’s another table rebuild, this time of Projects. Transaction one: create the new table, with Name, text, collate NOCASE, and copy the rows.

{{picture 24-036-0 | The SQL for ProjectNamesIgnoreCase. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script AddProjects ProjectNamesIgnoreCase $ # transactions 2 and 3 PRAGMA foreign_keys = 0; BEGIN TRANSACTION; DROP TABLE 'Projects'; ALTER TABLE “ef_temp_Projects' RENAME TO 'Projects'; COMMIT; PRAGMA foreign_keys = 1; BEGIN TRANSACTION; CREATE UNIQUE INDEX 'IX_Projects_Name' ON 'Projects' ('Name'); COMMIT; I…}}

Transaction two: drop the old table, rename the new one. Transaction three: create the unique index. Then the history row. Now think about our data. It contains Office move and office move. Under the new rule, those are the same name. So what will happen when the unique index is created?


## A migration that failed halfway {: data-t="1403" }

### First, a backup

{{picture 24-037-0 | First, a backup. Real output - sqlite3 3.45.1 - in the TaskFlow folder $ sqlite3 taskflow.db '.backup taskflow-before-nocase.db' (no output: done) $ ls taskflowx.db taskflow-before-nocase.db taskflow.db}}

Before changing a database’s structure, take a backup. Sqlite3 has a command for it: `.backup`, and a file name. It makes a complete, consistent copy, even if the app is running. Then ls shows both files. Copying a file by hand also works, but only when nothing is using the database. This habit costs a second, and it’s the difference between an annoying morning and a disaster. Chapter 29 covers backups for a live app.

### dotnet ef database update: it fails

{{picture 24-038-0 | dotnet ef database update: it fails. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - EF's log, shortened $ dotnet ef database update ProjectNamesIgnoreCase # (the SQL it ran, part 1) CREATE TABLE “ef_temp_Projects' ( 'Id' INTEGER NOT NULL CONSTRAINT 'PK_Projects' PRIMARY KEY AUTOINCREMENT, 'Description' TEXT NULL, 'Name' TEXT COLLATE NOCASE NOT NULL De INSERT INTO “ef_temp_Projects' ('Id', 'Description', 'Name') …}}

I applied it. Here’s EF Core’s log, shortened to the SQL. The new table was created, and the rows copied, in the first transaction.

{{picture 24-039-0 | dotnet ef database update: it fails. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - EF's log, shortened $ # (part 2) PRAGMA foreign_keys = 0; DROP TABLE 'Projects'; ALTER TABLE '“ef_temp_Projects' RENAME TO 'Projects'; PRAGMA foreign_keys = 1; CREATE UNIQUE INDEX 'IX_Projects_Name' ON 'Projects' ('Name'); $ # and the error at the end SQLite Error 19: 'UNIQUE constraint failed: Projects.Name'.}}

Then the old Projects table was dropped, and the new one renamed. Foreign keys back on. And then: create unique index. It failed. SQLite error 19: unique constraint failed, `Projects.Name`. As predicted: under the new collation, the two rows have the same name, so a unique index is impossible. The command stopped, with an error. So far, that’s the database doing its job.

### But what state is the database in now?

{{picture 24-040-0 | But what state is the database in now?. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 and sqlite3 $ dotnet ef migrations List 20261108052810_AddProjects 20261108052841_ProjectNamesIgnoreCase (Pending) 20261108052901_AddTaskVersion (Pending)}}

Here’s the important question: after a failure, what state is the database in? Migrations list says Project Names Ignore Case is still pending. You might conclude that nothing happened. Let’s check, instead of assuming.

{{picture 24-041-0 | But what state is the database in now?. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 and sqlite3 $ sqlite3 taskflow.db '.schema Projects' '.indexes Projects' 'SELECT * FROM Projects' CREATE TABLE IF NOT EXISTS 'Projects' ( 'Td' INTEGER NOT NULL CONSTRAINT 'PK_Projects' PRIMARY KEY AUTOINCREMENT, 'Description' TEXT NULL, 'Name' TEXT COLLATE NOCASE NOT NULL eg De en en | | Id | Description | Name De en ns J) 1 | |…}}

The schema of Projects: Description now comes before Name, and Name is collate NOCASE. That’s the new table. The rebuild happened. And `.indexes` printed nothing: the unique index on Name is gone. The old one was dropped with the old table, and the new one failed. So the database is half-changed. The first two transactions were committed, and only the third failed. The table is new, the rule that made the change worthwhile is missing, and EF Core’s history says the migration never happened. Right now, nothing stops duplicate project names at all.

### The danger: comparisons already ignore capitals

{{picture 24-042-0 | The danger: comparisons already ignore capitals. Real output - sqlite3 3.45.1 - in the TaskFlow folder $ sqlite3 -echo taskflow.db SELECT Id, Name FROM Projects WHERE Name = ‘office move'; $----$---- 2-2-2 H+ | Id | Name | $----+------ 2-2-2 H+ | 1 | Office move | | 2 I office move | $----$------ +}}

And there’s a trap. To clean up, you might write: delete from Projects, where name equals office move, small letters. But the column is now NOCASE, so let’s first select with that condition. Two rows: Office move, and office move. Both match, because the comparison now ignores capitals. That delete would have removed both projects, the one you wanted to keep as well. In my first attempt at this chapter, that’s exactly what happened: changes said two. A select with the same where clause, before a delete, is the habit from Chapter 22 that catches this.

### CHECKPOINT - PAUSE AND THINK

{{picture 24-043-0 | CHECKPOINT - PAUSE AND THINK. The Name column is now NOCASE. What does DELETE FROM Projects WHERE Name = ‘office move' delete? A) Only the lower-case row rB Both 'Office move' and ‘office move' rc) Nothing D The whole table}}

Checkpoint, to make the trap stick. With the column now NOCASE, which rows would delete where name equals office move, in small letters, remove?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 24-043-1 | CHECKPOINT - PAUSE AND THINK. The Name column is now NOCASE. What does DELETE FROM Projects WHERE Name = ‘office move' delete? A) Only the lower-case row rc) Nothing D The whole table Real: the SELECT with the same WHERE returned both rows (and the first capture run deleted both).}}

B. Both. The comparison follows the column’s collation. Select first, then delete by id.

So I deleted the duplicate by its Id: where Id equals two. The primary key can only ever match one row. Changes: one.

</details>

### Fix the data, by Id, then apply again

{{picture 24-045-0 | Fix the data, by Id, then apply again. Real output - sqlite3 3.45.1 - in the TaskFlow folder - then dotnet ef $ sqlite3 -echo taskflow.db DELETE FROM Projects WHERE Id = 2; SELECT changes(); $-----------4+ I changes() | $-----------+4+ | 1 | $-----------4+}}

Then I applied the migration again. It ran the rebuild once more, on the already-rebuilt table, and this time, create unique index succeeded, and the history row was written. Done.

{{picture 24-046-0 | Fix the data, by Id, then apply again. Real output - sqlite3 3.45.1 - in the TaskFlow folder - then dotnet ef $ sqlite3 -echo taskflow.db INSERT INTO Projects (Name) VALUES ('OFFICE MOVE'); SELECT Id, Name FROM Projects WHERE Name = ‘OFFICE MOVE'; Ho ---4---- oot | Id | Name | Hoo -t--- o-oo Ht | 1 | Office move | +----4-------- t+ .indexes Projects IX_Projects_Name Runtime error near Line 1: UNIQUE constraint failed…}}

And the test that matters: insert OFFICE MOVE, in capitals. Refused: unique constraint failed. The select finds Office move when you search in capitals. And `.indexes` shows the index is back. The rule now works the way a person would expect.

### What this taught us

{{picture 24-047-0 | What this taught us. clean the data first Back up before migrating Before tightening a rule (unique, NOT sqlite3 .backup, or your hosting's backup NULL, a CHECK), query for rows that break Then a failure is an inconvenience. it. Fix them, then migrate. After a failure, look Delete by key Read the schema and the data. 'Pending' WHERE ld = ..., after a SELECT with the doesn't mean 'nothing changed’. same WHERE.}}

Four lessons from that experience, which are worth more than a migration that simply worked. One: before you tighten a rule, like unique, or not null, or a check constraint, query for rows that already break it, and fix them first. The migration can’t decide which duplicate to keep: you have to. Two: back up before every migration on data you care about. Three: after a failure, look at the actual schema and data. Pending doesn’t mean nothing changed. With SQLite, migrations that rebuild a table run in several transactions, so a failure in the last one can leave the earlier ones done. And four: when cleaning up by hand, delete by primary key, after a select with the same where clause.

### Before tightening a rule: find the rows that break it

{{picture 24-048-0 | Before tightening a rule: find the rows that break it. Real output - sqlite3, on a table holding the same two rows $ SELECT Lower(Name) AS SameName, COUNT(*) AS Times FROM Projects GROUP BY Lower(Name) HAVING COUNT(*) > 1; t---- 2-2 + | SameName | Times I t---- 2-2-2 4+ I office move | 2 I t---- 2-2-2 +}}

How would you find the duplicates before migrating? With the SQL from Chapter 22: group by the lower-case name, having count greater than one. I ran it on a table holding the same two rows, Office move and office move. One group: office move, two times. Every group it lists is a set of names that would collide under the new rule. Run that query, decide which rows to keep, rename or delete the others by id, and only then migrate.

For a rule like not null, the first query is where the column is null. For a check constraint, where the condition is false. Always the same idea: look for the rows that would break the rule, before the rule exists.

### Guided exercise 2: names that ignore capitals

{{picture 24-049-0 | Guided exercise 2: names that ignore capitals. Step Do this You should see sqlite3: INSERT ‘Office move’, then ‘office move' both accepted Add UseCollation('NOCASE'); migrations add AlterColumn ... collation: 'NOCASE' ProjectNamesIgnoreCase sqlite3 taskflow.db '.backup before-nocase.db' a second .db file Find duplicates with GROUP BY lower(Name) ... HAVING one group: office move, 2 COUNT(*) > 1 DELETE FROM Projects W…}}

Guided exercise two. Reproduce the capitals problem, and fix it the safe way, in the right order. Insert Office move and office move with sqlite3. Both are accepted. Add the collation, and create the migration. Read it: `AlterColumn`, with collation NOCASE. Back up the database. Find the duplicates with the group by query, before migrating. Delete the duplicate by its id. Changes should say one. Apply the migration, and test: inserting OFFICE MOVE must now be refused.

If you want to see the half-finished state for yourself, skip step five on a copy of your database, and inspect it afterwards.

### The third migration: AddTaskVersion

{{picture 24-050-0 | The third migration: AddTaskVersion. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 $ dotnet ef migrations script ProjectNamesIgnoreCase AddTaskVersion BEGIN TRANSACTION; ALTER TABLE 'Tasks' ADD 'Version' INTEGER NOT NULL DEFAULT 0; INSERT INTO '__EFMigrationsHistory' ('MigrationId', 'ProductVersion') VALUES ('20261108052901_AddTaskVersion', '10.0.14'); COMMIT;}}

The last migration is simple, and you’ll understand its purpose in the case study. Alter table Tasks, add Version, an integer, not null, default zero. Existing tasks all get version zero. No rebuild this time: adding a plain column is something SQLite can do directly. This one I let the app apply when it started, with Migrate Async, as in the last chapter.

### A new computer: all five migrations, then the samples

{{picture 24-051-0 | A new computer: all five migrations, then the samples. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow started with no taskflow.db (EF's log, shortened) $ rm taskflow.db*; dotnet run Applying migration '20261108045217_InitialCreate'. Applying migration '20261108045440_AddCreatedOn'. Applying migration '20261108052810_AddProjects'. Applying migration '20261108052841_ProjectNamesIgnoreCase'. Applying migra…}}

And the check every migration story should end with: a brand-new computer. I deleted the database, and started the app. All five migrations were applied in order, including both table rebuilds. With no duplicate names in an empty database, the unique index was created without trouble.

{{picture 24-052-0 | A new computer: all five migrations, then the samples. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow started with no taskflow.db (EF's log, shortened) $ # then the sample data SQL> INSERT INTO 'Projects' ('Description', 'Name') SQL> INSERT INTO 'Projects' ('Description', 'Name') SQL> INSERT INTO 'Tasks' ('CreatedOn', 'Done', 'Due', 'Notes', 'Priority', 'ProjectId', 'Title', 'Version') SQL> INSERT INTO …}}

Then the sample data: two inserts into Projects, then four into Tasks. EF Core inserted the projects first, because two tasks need their ids for `ProjectId`. You add objects, and EF Core works out the order.

{{picture 24-053-0 | A new computer: all five migrations, then the samples. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow started with no taskflow.db (EF's log, shortened) $ sqlite3 taskflow.db to - ota 2 ooo oe oo po ee Ht | Id | Description | Name I o-oo tn - - -n non ne nn ee pe e - -nt | 1 | Moving to the new building | Office move | |) 2 | | Quarterly report | 4o-- ot - 2 oo oe oo $e oe et t---- $22 2-2-2 oe po pt | I…}}

Sqlite3 shows the result. Notice the tasks’ ids: renew licence got one, and write report got three, which isn’t the order they’re written in Sample Data. EF Core is free to order the inserts as it likes. That’s a good reminder: an id is just an identifier. Never rely on ids being in any particular order.

### Migrations in this chapter: what to remember

{{picture 24-054-0 | Migrations in this chapter: what to remember. Build a copied project before dotnet ef SQLite rebuilds tables for some changes Rebuilds run in several transactions Find rule-breaking rows before migrating Back up; after a failure, read the schema}}

Before we build the pages, here’s what to remember about this chapter’s migrations. A copied or downloaded project must be built, or restored, before dotnet ef can read it. Adding a foreign key, or changing a collation, makes SQLite rebuild the table: copy, drop, rename. Those steps run in several transactions, so a failure can leave some of them done. Before tightening a rule, query for rows that break it, and fix them. Back up first, and after any failure, look at the real schema and data.
