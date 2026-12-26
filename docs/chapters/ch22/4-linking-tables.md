---
chapter: 22
lesson: 4
---

# Linking tables

{{picture 22-099-0 | Linking tables. Tasks can belong to projects. Where does the project's name go? Not in every task row: in its own table, linked by an id.}}

Real data has relationships. Suppose TaskFlow’s tasks can belong to projects: an office move, the quarterly report, team events. Each project has a name, and later perhaps a deadline and an owner. Where should that information go? One tempting answer is a Project column in the Tasks table, holding the project’s name, typed again in every task. Let’s see why that’s a problem, and what relational databases do instead.

### Why not type the project name in every task?

{{picture 22-100-0 | Why not type the project name in every task? Title ProjectName; Call supplier Office move; Renew licence Ofice move; Book van Office Move}}

Here’s that design, with an example of what happens in practice. Three tasks for the same project. Call supplier: Office move. Renew licence: Ofice move, with a typo. Now a search for the office move’s tasks misses it. Book van: Office Move, with a capital M. Is that the same project? And if the project is renamed, every task’s text must be changed, and one will always be missed. Repeating the same information in many rows is called redundancy, and it always leads to disagreements like these.

### Normalisation, in three plain rules

{{picture 22-101-0 | Normalisation, in three plain rules. One value per cell; not 'phone, urgent' in one column: a separate table of tags; Each fact once; a project's name lives in Projects only; tasks store its id; Columns describe the row's own thing; a task's columns are about the task, not about its project}}

Designers have a name for avoiding these problems: normalisation. It has formal rules, called normal forms, but for everyday work, three plain rules cover most of it. One value per cell. Not phone comma urgent in a single tags column. Several values mean another table, as you’ll see with tags. Each fact is stored once. A project’s name lives only in Projects; tasks refer to it by id. And every column describes the row’s own thing.

A project’s deadline belongs in Projects, not copied into each task. Follow these, and most data problems never happen. Break them only on purpose, for example for speed in huge reports, and know what you’re giving up.

### The relational way: 03_projects.sql

{{code 22/Sql/03_projects.sql 1-16}}

The relational way: projects get their own table. Lines 2 to 5: create table Projects, with an id, and a name that’s not null, and unique, so two projects can’t share a name. Each project’s name is stored exactly once. Line 6 inserts three projects, with one insert and several sets of values, separated by commas. Line 9: alter table Tasks, add column ProjectId, integer, references Projects, Id. Alter table changes an existing table’s design.

The new column holds a project’s id, not its name. And references declares the link: a ProjectId must be the id of a real project. A column like this is called a foreign key, because it holds the key of a row in another table. Lines 11 to 13 give each sample task its project, by id. And book dentist gets none: its ProjectId stays NULL, which is allowed, because the column isn’t marked not null. A task doesn’t have to belong to a project.

### Two tables, linked by ids

{{picture 22-103-0 | Two tables, linked by ids. Real output - sqlite3 3.45.1; $ # sqlite3 taskflow.db; sqlite> CREATE TABLE Projects (; Id INTEGER PRIMARY KEY, Name TEXT NOT NULL UNIQUE; INSERT INTO Projects (Name) VALUES ('Office move'), ('Quarterly report'), ('Team events'); ALTER TABLE Tasks ADD COLUMN ProjectId INTEGER REFERENCES Projects (Id); UPDATE Tasks SET ProjectId = 2 WHERE Title = 'Write report'; UPDATE Tasks SET ProjectId = 1 WHERE Title IN ('Call supplier', 'Renew licence'); UPDATE Tasks SET ProjectId = 3 WHERE Title = 'Plan team lunch' … The picture shows more.}}

Here’s the result. The Projects table: three rows, ids one to three.

{{picture 22-104-0 | Two tables, linked by ids. Real output sqlite3 3.45.1; $ # sqlite3 taskflow.db; SELECT Id, Title, ProjectId FROM Tasks; +----+--------------+------------+; Id Title ProjectId; +----+--------------+------------+; 1 Write report 1; 2 Call supplier 1; 3 Renew licence 1; 4 Plan team lunch 1; 5 Book dentist 1; +----+--------------+------------+}}

And the tasks, with their ProjectId. Write report belongs to project two, the quarterly report. Call supplier and renew licence to project one, the office move. Plan team lunch to three. Book dentist to none. To rename the office move, you’d change one row in Projects, and every task would follow, because the tasks only store the number.

### JOIN: putting the tables back together

{{picture 22-105-0 | JOIN: putting the tables back together. Real output sqlite3 3.45.1; $ # sqlite3 taskflow.db; sqlite> SELECT Tasks.Title, Projects.Name AS Project; ...> FROM Tasks; ...> INNER JOIN Projects ON Projects.Id = Tasks.ProjectId; +-----------------+------------------+; Title Project; +-----------------+------------------+; Write report Quarterly report; Call supplier Office move; Renew licence Office move; Plan team lunch Team events}}

But people want to see names, not numbers. JOIN combines rows from two tables. Select the task’s title, and the project’s name, as Project, from Tasks, inner join Projects, on `Projects.Id = Tasks.ProjectId`. The on part says how rows match: a task goes with the project whose `Id` is the same as its `ProjectId`. Writing the table’s name before each column, like `Tasks.Title`, makes it clear which table each column comes from, which matters when both tables have a column with the same name, like Id.

Look at the result: four rows. Book dentist is missing. An inner join only keeps rows that have a match in both tables, and book dentist has no project. Sometimes that’s what you want. For a task list, it isn’t.

### LEFT JOIN: keep every task

{{picture 22-106-0 | LEFT JOIN: keep every task. Real output - sqlite3 3.45.1; $ # sqlite3 taskflow.db; sqlite> SELECT Tasks.Title, Projects.Name AS Project; ...> FROM Tasks; ...> LEFT JOIN Projects ON Projects.Id = Tasks.ProjectId; +-----------------+------------------+; Title Project; Write report Quarterly report; Call supplier Office move; Renew licence Office move; Plan team lunch Team events; Book dentist; +-----------------+------------------+}}

Left join keeps every row from the left table, the one after FROM, even when there’s no match. Same query, with left join. Now five rows: book dentist is back, with an empty project, NULL, because there was nothing to match. So: inner join when every row must have a partner, left join when the partner is optional. For TaskFlow, where projects are optional, it would be left join.

### Short names for tables: aliases

{{picture 22-107-0 | Short names for tables: aliases. Text in a terminal window. The text of the lesson describes it.}}

Writing `Tasks.` and `Projects.` before every column gets long. Tables can have short aliases: from Tasks as t, join Projects as p. Then `t.Title`, and `p.Name`. The result is the same: the office move’s two tasks. Short aliases, like t and p, are common in real code. Just keep them obvious. A query full of a, b, and c is hard to read a week later.

### Joining and counting: tasks per project

{{picture 22-108-0 | Joining and counting: tasks per project. Real output - sqlite3 3.45.1; $ # sqlite3 taskflow.db; sqlite> SELECT Projects.Name AS Project, COUNT(Tasks.Id) AS Tasks; ...> FROM Projects; ...> LEFT JOIN Tasks ON Tasks.ProjectId = Projects.Id; ...> GROUP BY Projects.Id; ...> ORDER BY Projects.Name; +------------------+-------+; Project Tasks; +------------------+-------+; Office move 2; Quarterly report 1; Team events 1; +------------------+-------+}}

Joins and grouping combine well. Starting from Projects, left join Tasks, group by project, and count the tasks. Office move: two. Quarterly report: one. Team events: one. If a project had no tasks, the left join would still list it, with a count of zero, because count of `Tasks.Id` doesn’t count NULLs.

## A counting bug {: data-t="4118" }

### A counting bug: when a join multiplies rows

{{picture 22-109-0 | A counting bug: when a join multiplies rows. Office move has 2 tasks. Why does this query say 3? A classic mistake when joining through a one-to-many or many-to-many link.}}

Before moving on, a second, smaller case study, because this bug appears in real reports all the time. Later in the chapter, tasks get tags, and a task can have several. Someone wants the number of tasks per project, and also needs the tags for another column, so they join the tags too. The office move has two tasks. But the report said three. Let’s find out why, with real output.

### The wrong count, and the rows behind it

{{picture 22-110-0 | The wrong count, and the rows behind it. Real output - sqlite3 3.45.1 - extra.db (with tags); $ # sqlite3 extra.db; sqlite> SELECT p.Name AS Project, COUNT(*) AS Tasks; ...> FROM Projects; ...> JOIN Tasks AS t ON t.ProjectId = p.Id; ...> LEFT JOIN TaskTags AS tt ON tt.TaskId = t.Id; ...> GROUP BY p.Id; Project Tasks; +------------------+-------+; Office move 2; Quarterly report 1; Team events 1; +------------------+-------+}}

The query: projects, joined to tasks, left joined to task tags, grouped by project, `COUNT(*)`. Office move: three. Wrong. Before you read on, write the query that shows the rows behind that number, without counting them.

{{picture 22-111-0 | The wrong count, and the rows behind it. Real output - sqlite3 3.45.1 - extra.db (with tags); $ # sqlite3 extra.db; sqlite> SELECT p.Name AS Project, t.Title, ...> FROM Projects; ...> JOIN Tasks AS t ON t.ProjectId = p.Id; ...> LEFT JOIN TaskTags AS tt ON tt.TaskId = t.Id; ...> WHERE p.Name = move'; +----------+---------------+----------+; Project Title; Office move Call supplier 1; Office move Call supplier 2; Office move Renew licence; +----------+---------------+----------+}}

To debug a wrong count, look at the rows before they’re counted. Same joins, no grouping, for the office move. Three rows: call supplier appears twice, once for each of its two tags, and renew licence once. `COUNT(*)` counted rows, not tasks. A join to a table with several matches multiplies the rows. That’s called fan-out.

### The fix: count distinct tasks

{{picture 22-112-0 | The fix: count distinct tasks. Real output - sqlite3 3.45.1; $ # sqlite3 extra.db; sqlite> SELECT Projects.Name AS Project, COUNT(Tasks.Id) AS Tasks; ...> FROM Projects; JOIN Tasks AS t ON t.ProjectId = p.Id; ...> LEFT JOIN TaskTags AS tt ON tt.TaskId = t.Id; ...> GROUP BY p.Id; +------------------+-------+; Project Tasks; +------------------+-------+; Office move 2; Quarterly report 1; Team events 1; +------------------+-------+}}

The fix: count distinct `t.Id`: count each task’s id once, however many rows it appears in. Office move: two. Correct. Another fix is not to join the tags at all when you’re counting tasks. The lesson: after any join, ask whether each row is still one task, and if a total looks too big, look at the rows before grouping.

### A method for debugging any query

{{picture 22-113-0 | A method for debugging any query. 1. Shrink it; remove GROUP BY, ORDER BY and extra joins; add them back one at; 3. Check one by hand; pick one group and work out the right answer yourself; 2. Look at the rows; SELECT the raw rows (with LIMIT) before counting or summing them; 4. Read it in order; FROM, WHERE, GROUP BY, HAVING, SELECT, ORDER BY, LIMIT}}

That bug suggests a general method for any query that gives a surprising answer. One: shrink it. Remove the grouping, the sorting, and extra joins, then add them back one at a time, until the answer goes wrong. Two: look at the rows before they’re counted or summed, with a limit if there are many. Most surprises become obvious. Three: pick one group, like the office move, and work out the right answer by hand.

Then you know what you’re aiming for. And four: read the query in the order the database works it out. It’s the same patient approach as debugging C# in Chapter 10: make the problem small, and look at real values.

## Foreign keys {: data-t="4272" }

### A trap: SQLite doesn’t check foreign keys by default

{{picture 22-114-0 | A trap: SQLite doesn’t check foreign keys by default. Text in a terminal window. The text of the lesson describes it.}}

Now a real SQLite trap. Our schema says ProjectId references Projects. So inserting a task with project 99 which doesn’t exist, should fail. I tried it. It worked: orphan task, project 99 saved without a complaint. That’s because SQLite, for historical reasons, doesn’t enforce foreign keys unless you switch the check on, for each connection, with `PRAGMA foreign_keys = ON`. With that line first, the same kind of insert was refused: FOREIGN KEY constraint failed. Other databases check foreign keys always. With SQLite, remember the pragma. In the next chapter, Entity Framework Core turns it on for you.

### Protecting the other direction

{{picture 22-115-0 | Protecting the other direction. Real output sqlite3 3.45.1; $ # sqlite3 taskflow.db (after removing the orphan); sqlite> PRAGMA foreign_keys = ON; sqlite> DELETE FROM Projects WHERE Name = 'Office move'; Runtime error near line 2: FOREIGN KEY constraint failed (19)}}

Foreign keys also protect the other direction. After removing the orphan task, I tried to delete the office move project, with the check on. Refused: foreign key constraint failed, because two tasks still point at it. Without this rule, those tasks would point at a project that no longer exists. To delete a project, you’d first move or delete its tasks, or declare in the schema what should happen automatically, for example on delete set null, which empties the tasks’ ProjectId. Deciding that is part of designing a database.

### ON DELETE SET NULL

{{picture 22-116-0 | ON DELETE SET NULL. Real output sqlite3 3.45.1 - a separate small database (fk2.db); $ # sqlite3 fk2.db; sqlite> PRAGMA foreign_keys = ON; CREATE TABLE Projects (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL UNIQUE); sqlite> CREATE TABLE Tasks (; Id INTEGER PRIMARY KEY, Title TEXT NOT NULL, ProjectId INTEGER REFERENCES Projects (Id) ON DELETE SET NULL}}

Here’s that other choice, for real, in a small separate database. The foreign key says: references Projects, on delete set null.

{{picture 22-117-0 | ON DELETE SET NULL. Real output - sqlite3 3.45.1 - a separate small database (fk2.db); $ # sqlite3 fk2.db; sqlite> INSERT INTO Projects (Name) VALUES ('Office move'); sqlite> INSERT INTO Tasks (Title, ProjectId) VALUES ('Call supplier', 1), ('Renew licence', 1); sqlite> DELETE FROM Projects WHERE Id = 1; sqlite> SELECT * FROM Tasks; Id Title ProjectId; +----+--------------+------------+; 2 Call supplier 1; 3 Renew licence 1}}

Two tasks belong to project one. Then the project is deleted, and this time it’s allowed. The tasks remain, with their ProjectId set to NULL: they simply no longer belong to a project. Other choices are on delete cascade, which deletes the tasks too, and the default, which refuses, as you saw. Cascade is powerful and dangerous: one delete can remove thousands of rows.

### Three kinds of relationship

{{picture 22-118-0 | Three kinds of relationship. Kind Example How; a foreign key on the 'many' side; one-to-many a project has many tasks; tasks have many tags; tags have a third table: TaskTags; many tasks Tagld); one-to-one a user has one profile a foreign key that is also unique}}

Projects and tasks are one example of three kinds of relationship. One to many: one project, many tasks. The foreign key goes on the many side: each task stores its one project. Many to many: a task can have many tags, like urgent and phone, and a tag belongs to many tasks. Neither table can hold the other’s id, so a third table, sometimes called a join table, holds pairs: this task has this tag.

The café practice has one: order lines link orders and menu items. And one to one, less common: a user and their profile. A foreign key that’s also unique.

### Many-to-many, for real: tags

{{picture 22-119-0 | Many-to-many, for real: tags. Text in a terminal window. The text of the lesson describes it.}}

Here’s a many-to-many relationship, built for real. A Tags table, and a join table, `TaskTags`, with just two columns, a task id and a tag id. Its primary key is both columns together, so the same pair can’t appear twice.

{{picture 22-120-0 | Many-to-many, for real: tags. Text in a terminal window. The text of the lesson describes it.}}

Three tags, and four pairs: write report is urgent, call supplier is phone and urgent, plan team lunch is outside. Then two left joins, through the join table, and group concat, which joins each task’s tag names into one text. Call supplier: phone, urgent. Renew licence has none. And the last row, odd row, is the strange task from the type experiment earlier.

### The pair can’t be added twice

{{picture 22-121-0 | The pair can’t be added twice. Real output - sqlite3 3.45.1; $ # sqlite3 extra.db; Sqlite> INSERT INTO TaskTags (TaskId, TagId) VALUES (2, 1); Runtime error near Line 1: UNIQUE constraint failed: TaskTags.TaskId, (19)}}

And the composite primary key at work: adding phone to call supplier a second time was refused, naming both columns. The design itself prevents duplicate tags.

### Sunny Cafeé’s tables, as a diagram

{{picture 22-122-0 | Sunny Cafeé’s tables, as a diagram. A picture. The text of the lesson describes it.}}

Designers draw databases as diagrams like this, called entity relationship diagrams. Here’s the café’s, from the practice. Orders, and menu items, are the two main tables. Order lines sits between them, with a foreign key to each. Many lines belong to one order, and many lines refer to one menu item. Together, that’s a many-to-many relationship between orders and menu items, with an extra fact on each link: the quantity. Drawing the diagram before writing create table is a good habit: mistakes are much cheaper to fix on paper.
