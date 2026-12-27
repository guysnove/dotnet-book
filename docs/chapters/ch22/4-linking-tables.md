---
chapter: 22
lesson: 4
---

# Linking tables

> Tasks can belong to projects. Where does the project’s name go?
>
> Not in every task row: in its own table, linked by an id.

Real data has relationships. Suppose TaskFlow’s tasks can belong to projects: an office move, the quarterly report, team events. Each project has a name, and later perhaps a deadline and an owner. Where should that information go? One tempting answer is a `Project` column in the `Tasks` table, holding the project’s name, typed again in every task. Let’s see why that’s a problem, and what relational databases do instead.

### Why not type the project name in every task?

| Title | ProjectName |
| --- | --- |
| Call supplier | Office move |
| Renew licence | Ofice move |
| Book van | Office Move |

Here’s that design, with an example of what happens in practice. Three tasks for the same project. “Call supplier” says “Office move”. “Renew licence” says “Ofice move”, with a typo. Now a search for the office move’s tasks misses it. “Book van” says “Office Move”, with a capital M. Is that the same project? And if the project is renamed, every task’s text must be changed, and one will always be missed. Repeating the same information in many rows is called redundancy, and it always leads to disagreements like these.

### Normalisation, in three plain rules

- **One value per cell:** not “phone, urgent” in one column, but a separate table of tags.
- **Each fact once:** a project’s name lives in Projects only. Tasks store its id.
- **Columns describe the row’s own thing:** a task’s columns are about the task, not about its project.

Designers have a name for avoiding these problems: normalisation. It has formal rules, called normal forms, but for everyday work, three plain rules cover most of it. One value per cell. Not “phone, urgent” in a single tags column. Several values mean another table, as you’ll see with tags. Each fact is stored once. A project’s name lives only in `Projects`; tasks refer to it by id. And every column describes the row’s own thing.

A project’s deadline belongs in `Projects`, not copied into each task. Follow these, and most data problems never happen. Break them only on purpose, for example for speed in huge reports, and know what you’re giving up.

### The relational way: 03_projects.sql

{{code 22/Sql/03_projects.sql 1-16}}

The relational way: projects get their own table. Lines 2 to 5: `CREATE TABLE Projects`, with an id, and a name that’s `NOT NULL`, and `UNIQUE`, so two projects can’t share a name. Each project’s name is stored exactly once. Line 6 inserts three projects, with one `INSERT` and several sets of values, separated by commas. Line 9: `ALTER TABLE Tasks ADD COLUMN ProjectId INTEGER REFERENCES Projects(Id)`. `ALTER TABLE` changes an existing table’s design.

The new column holds a project’s id, not its name. And `REFERENCES` declares the link: a `ProjectId` must be the id of a real project. A column like this is called a foreign key, because it holds the key of a row in another table. Lines 11 to 13 give each sample task its project, by id. And “Book dentist” gets none: its `ProjectId` stays NULL, which is allowed, because the column isn’t marked `NOT NULL`. A task doesn’t have to belong to a project.

### Two tables, linked by ids

```text
sqlite> CREATE TABLE Projects (
   ...>     Id    INTEGER PRIMARY KEY,
   ...>     Name  TEXT NOT NULL UNIQUE
   ...> );
sqlite> INSERT INTO Projects (Name) VALUES ('Office move'), ('Quarterly report'), ('Team events');
sqlite> ALTER TABLE Tasks ADD COLUMN ProjectId INTEGER REFERENCES Projects (Id);
sqlite> UPDATE Tasks SET ProjectId = 2 WHERE Title = 'Write report';
sqlite> UPDATE Tasks SET ProjectId = 1 WHERE Title IN ('Call supplier', 'Renew licence');
sqlite> UPDATE Tasks SET ProjectId = 3 WHERE Title = 'Plan team lunch';
sqlite> SELECT * FROM Projects;
+----+------------------+
| Id |       Name       |
+----+------------------+
| 1  | Office move      |
| 2  | Quarterly report |
| 3  | Team events      |
+----+------------------+
```

Here’s the result. The Projects table: three rows, ids one to three.

```text
sqlite> SELECT Id, Title, ProjectId FROM Tasks;
+----+-----------------+-----------+
| Id |      Title      | ProjectId |
+----+-----------------+-----------+
| 1  | Write report    | 2         |
| 2  | Call supplier   | 1         |
| 3  | Renew licence   | 1         |
| 4  | Plan team lunch | 3         |
| 5  | Book dentist    |           |
+----+-----------------+-----------+
```

And the tasks, with their `ProjectId`. “Write report” belongs to project 2, the quarterly report. “Call supplier” and “Renew licence” belong to project 1, the office move. “Plan team lunch” belongs to project 3. “Book dentist” belongs to none. To rename the office move, you’d change one row in `Projects`, and every task would follow, because the tasks only store the number.

### JOIN: putting the tables back together

```text
sqlite> SELECT Tasks.Title, Projects.Name AS Project
   ...> FROM Tasks
   ...> INNER JOIN Projects ON Projects.Id = Tasks.ProjectId;
+-----------------+------------------+
|      Title      |     Project      |
+-----------------+------------------+
| Write report    | Quarterly report |
| Call supplier   | Office move      |
| Renew licence   | Office move      |
| Plan team lunch | Team events      |
+-----------------+------------------+
```

But people want to see names, not numbers. `JOIN` combines rows from two tables. This query selects the task’s title, and the project’s name, from `Tasks`, with an `INNER JOIN` to `Projects`, `ON Projects.Id = Tasks.ProjectId`. The `ON` part says how rows match: a task goes with the project whose `Id` is the same as its `ProjectId`. Writing the table’s name before each column, like `Tasks.Title`, makes it clear which table each column comes from, which matters when both tables have a column with the same name, like `Id`.

Look at the result: four rows. “Book dentist” is missing. An inner join only keeps rows that have a match in both tables, and “Book dentist” has no project. Sometimes that’s what you want. For a task list, it isn’t.

### LEFT JOIN: keep every task

```text
sqlite> SELECT Tasks.Title, Projects.Name AS Project
   ...> FROM Tasks
   ...> LEFT JOIN Projects ON Projects.Id = Tasks.ProjectId;
+-----------------+------------------+
|      Title      |     Project      |
+-----------------+------------------+
| Write report    | Quarterly report |
| Call supplier   | Office move      |
| Renew licence   | Office move      |
| Plan team lunch | Team events      |
| Book dentist    |                  |
+-----------------+------------------+
```

`LEFT JOIN` keeps every row from the left table, the one after `FROM`, even when there’s no match. It’s the same query, with `LEFT JOIN`. Now five rows: “Book dentist” is back, with an empty project, NULL, because there was nothing to match. So: inner join when every row must have a partner, left join when the partner is optional. For TaskFlow, where projects are optional, it would be left join.

### Short names for tables: aliases

```text
sqlite> SELECT t.Title, p.Name AS Project
   ...> FROM Tasks AS t
   ...> JOIN Projects AS p ON p.Id = t.ProjectId
   ...> WHERE p.Name = 'Office move';
+---------------+-------------+
|     Title     |   Project   |
+---------------+-------------+
| Call supplier | Office move |
| Renew licence | Office move |
+---------------+-------------+
```

Writing `Tasks.` and `Projects.` before every column gets long. Tables can have short aliases: `FROM Tasks AS t JOIN Projects AS p`. Then you write `t.Title`, and `p.Name`. The result is the same: the office move’s two tasks. Short aliases, like `t` and `p`, are common in real code. Just keep them obvious. A query full of `a`, `b`, and `c` is hard to read a week later.

### Joining and counting: tasks per project

```text
sqlite> SELECT Projects.Name AS Project, COUNT(Tasks.Id) AS Tasks
   ...> FROM Projects
   ...> LEFT JOIN Tasks ON Tasks.ProjectId = Projects.Id
   ...> GROUP BY Projects.Id
   ...> ORDER BY Projects.Name;
+------------------+-------+
|     Project      | Tasks |
+------------------+-------+
| Office move      | 2     |
| Quarterly report | 1     |
| Team events      | 1     |
+------------------+-------+
```

Joins and grouping combine well. Start from `Projects`, `LEFT JOIN` `Tasks`, group by project, and count the tasks. Office move: two. Quarterly report: one. Team events: one. If a project had no tasks, the left join would still list it, with a count of zero, because `COUNT(Tasks.Id)` doesn’t count NULLs.

## A counting bug {: data-t="4118" }

### A counting bug: when a join multiplies rows

> Office move has 2 tasks. Why does this query say 3?
>
> A classic mistake when you join through a one-to-many or many-to-many link.

Before moving on, a second, smaller case study, because this bug appears in real reports all the time. Later in the chapter, tasks get tags, and a task can have several. Someone wants the number of tasks per project, and also needs the tags for another column, so they join the tags too. The office move has two tasks. But the report said three. Let’s find out why, with real output.

### The wrong count, and the rows behind it

```text
sqlite> SELECT p.Name AS Project, COUNT(*) AS Tasks
   ...> FROM Projects AS p
   ...> JOIN Tasks AS t ON t.ProjectId = p.Id
   ...> LEFT JOIN TaskTags AS tt ON tt.TaskId = t.Id
   ...> GROUP BY p.Id;
+------------------+-------+
|     Project      | Tasks |
+------------------+-------+
| Office move      | 3     |
| Quarterly report | 1     |
| Team events      | 1     |
+------------------+-------+
```

The query: projects, joined to tasks, left joined to task tags, grouped by project, `COUNT(*)`. Office move: three. Wrong. Before you read on, write the query that shows the rows behind that number, without counting them.

```text
sqlite> SELECT p.Name AS Project, t.Title, tt.TagId
   ...> FROM Projects AS p
   ...> JOIN Tasks AS t ON t.ProjectId = p.Id
   ...> LEFT JOIN TaskTags AS tt ON tt.TaskId = t.Id
   ...> WHERE p.Name = 'Office move';
+-------------+---------------+-------+
|   Project   |     Title     | TagId |
+-------------+---------------+-------+
| Office move | Call supplier | 1     |
| Office move | Call supplier | 2     |
| Office move | Renew licence |       |
+-------------+---------------+-------+
```

To debug a wrong count, look at the rows before they’re counted. Same joins, no grouping, for the office move. Three rows: “Call supplier” appears twice, once for each of its two tags, and “Renew licence” once. `COUNT(*)` counted rows, not tasks. A join to a table with several matches multiplies the rows. That’s called fan-out.

### The fix: count distinct tasks

```text
sqlite> SELECT p.Name AS Project, COUNT(DISTINCT t.Id) AS Tasks
   ...> FROM Projects AS p
   ...> JOIN Tasks AS t ON t.ProjectId = p.Id
   ...> LEFT JOIN TaskTags AS tt ON tt.TaskId = t.Id
   ...> GROUP BY p.Id;
+------------------+-------+
|     Project      | Tasks |
+------------------+-------+
| Office move      | 2     |
| Quarterly report | 1     |
| Team events      | 1     |
+------------------+-------+
```

The fix: `COUNT(DISTINCT t.Id)`, which counts each task’s id once, however many rows it appears in. Office move: two. Correct. Another fix is not to join the tags at all when you’re counting tasks. The lesson: after any join, ask whether each row is still one task, and if a total looks too big, look at the rows before grouping.

### A method for debugging any query

1. **Shrink it:** remove `GROUP BY`, `ORDER BY` and extra joins. Add them back one at a time.
2. **Look at the rows:** `SELECT` the raw rows (with `LIMIT`) before you count or sum them.
3. **Check one by hand:** pick one group, and work out the right answer yourself.
4. **Read it in order:** `FROM`, `WHERE`, `GROUP BY`, `HAVING`, `SELECT`, `ORDER BY`, `LIMIT`.

That bug suggests a general method for any query that gives a surprising answer. One: shrink it. Remove the grouping, the sorting, and extra joins, then add them back one at a time, until the answer goes wrong. Two: look at the rows before they’re counted or summed, with a limit if there are many. Most surprises become obvious. Three: pick one group, like the office move, and work out the right answer by hand.

Then you know what you’re aiming for. And four: read the query in the order the database works it out. It’s the same patient approach as debugging C# in Chapter 10: make the problem small, and look at real values.

## Foreign keys {: data-t="4272" }

### A trap: SQLite doesn’t check foreign keys by default

```text
sqlite> INSERT INTO Tasks (Title, ProjectId) VALUES ('Orphan task', 99);
sqlite> SELECT Id, Title, ProjectId FROM Tasks WHERE ProjectId = 99;
+----+-------------+-----------+
| Id |    Title    | ProjectId |
+----+-------------+-----------+
| 6  | Orphan task | 99        |
+----+-------------+-----------+
sqlite> PRAGMA foreign_keys = ON;
sqlite> INSERT INTO Tasks (Title, ProjectId) VALUES ('Another orphan', 99);
Runtime error near line 2: FOREIGN KEY constraint failed (19)
```

Now a real SQLite trap. Our schema says that `ProjectId` references `Projects`. So inserting a task with project 99, which doesn’t exist, should fail. I tried it. It worked: a task with project 99 was saved without a complaint. That’s because SQLite, for historical reasons, doesn’t enforce foreign keys unless you switch the check on, for each connection, with `PRAGMA foreign_keys = ON`. With that line first, the same kind of insert was refused, because the foreign key constraint failed. Other databases check foreign keys always. With SQLite, remember the `PRAGMA`. In the next chapter, Entity Framework Core turns it on for you.

### Protecting the other direction

```text
sqlite> PRAGMA foreign_keys = ON;
sqlite> DELETE FROM Projects WHERE Name = 'Office move';
Runtime error near line 2: FOREIGN KEY constraint failed (19)
```

Foreign keys also protect the other direction. After removing the orphan task, I tried to delete the office move project, with the check on. It was refused, because two tasks still point at it. Without this rule, those tasks would point at a project that no longer exists. To delete a project, you’d first move or delete its tasks, or declare in the schema what should happen automatically, for example `ON DELETE SET NULL`, which empties the tasks’ `ProjectId`. Deciding that is part of designing a database.

### ON DELETE SET NULL

```text
sqlite> PRAGMA foreign_keys = ON;
sqlite> CREATE TABLE Projects (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL);
sqlite> CREATE TABLE Tasks (
   ...>     Id INTEGER PRIMARY KEY,
   ...>     Title TEXT NOT NULL,
   ...>     ProjectId INTEGER REFERENCES Projects (Id) ON DELETE SET NULL
   ...> );
```

Here’s that other choice, for real, in a small separate database. The foreign key says: `REFERENCES Projects … ON DELETE SET NULL`.

```text
sqlite> INSERT INTO Projects (Name) VALUES ('Office move');
sqlite> INSERT INTO Tasks (Title, ProjectId) VALUES ('Call supplier', 1), ('Renew licence', 1);
sqlite> DELETE FROM Projects WHERE Id = 1;
sqlite> SELECT * FROM Tasks;
+----+---------------+-----------+
| Id |     Title     | ProjectId |
+----+---------------+-----------+
| 1  | Call supplier |           |
| 2  | Renew licence |           |
+----+---------------+-----------+
```

Two tasks belong to project one. Then the project is deleted, and this time it’s allowed. The tasks remain, with their `ProjectId` set to NULL: they simply no longer belong to a project. Other choices are `ON DELETE CASCADE`, which deletes the tasks too, and the default, which refuses, as you saw. `CASCADE` is powerful and dangerous: one delete can remove thousands of rows.

### Three kinds of relationship

| Kind | Example | How |
| --- | --- | --- |
| one-to-many | a project has many tasks | a foreign key on the “many” side (`Tasks.ProjectId`) |
| many-to-many | tasks have many tags; tags have many tasks | a third table: `TaskTags (TaskId, TagId)` |
| one-to-one | a user has one profile | a foreign key that is also unique |

Projects and tasks are one example of three kinds of relationship. One to many: one project, many tasks. The foreign key goes on the many side: each task stores its one project. Many to many: a task can have many tags, like urgent and phone, and a tag belongs to many tasks. Neither table can hold the other’s id, so a third table, sometimes called a join table, holds pairs: this task has this tag.

The café practice has one: order lines link orders and menu items. And one to one, less common: a user and their profile. A foreign key that’s also unique.

{{ask ch22-join}}

### Many-to-many, for real: tags

```text
sqlite> CREATE TABLE Tags (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL UNIQUE);
sqlite> CREATE TABLE TaskTags (
   ...>     TaskId INTEGER NOT NULL REFERENCES Tasks (Id),
   ...>     TagId  INTEGER NOT NULL REFERENCES Tags (Id),
   ...>     PRIMARY KEY (TaskId, TagId)
   ...> );
```

Here’s a many-to-many relationship, built for real. A `Tags` table, and a join table, `TaskTags`, with just two columns, a task id and a tag id. Its primary key is both columns together, so the same pair can’t appear twice.

```text
sqlite> INSERT INTO Tags (Name) VALUES ('phone'), ('urgent'), ('outside');
sqlite> INSERT INTO TaskTags (TaskId, TagId) VALUES (1, 2), (2, 1), (2, 2), (4, 3);
sqlite> SELECT t.Title, group_concat(g.Name, ', ') AS Tags
   ...> FROM Tasks AS t
   ...> LEFT JOIN TaskTags AS tt ON tt.TaskId = t.Id
   ...> LEFT JOIN Tags AS g ON g.Id = tt.TagId
   ...> GROUP BY t.Id;
+-----------------+---------------+
|      Title      |     Tags      |
+-----------------+---------------+
| Write report    | urgent        |
| Call supplier   | phone, urgent |
| Renew licence   |               |
| Plan team lunch | outside       |
| Odd row         |               |
+-----------------+---------------+
```

Three tags, and four pairs: “Write report” is urgent, “Call supplier” is phone and urgent, and “Plan team lunch” is outside. Then two left joins, through the join table, and `GROUP_CONCAT`, which joins each task’s tag names into one text. “Call supplier” has phone and urgent. “Renew licence” has none. And the last row is the strange task from the type experiment earlier.

### The pair can’t be added twice

```text
sqlite> INSERT INTO TaskTags (TaskId, TagId) VALUES (2, 1);
Runtime error near line 1: UNIQUE constraint failed: TaskTags.TaskId, TaskTags.TagId (19)
```

And the composite primary key at work: adding “phone” to “Call supplier” a second time was refused, naming both columns. The design itself prevents duplicate tags.

### Sunny Café’s tables, as a diagram

{{picture 22-122-0 | Three tables. OrderLines is in the middle. Many lines belong to one order in Orders, and many lines refer to one item in MenuItems.}}

Designers draw databases as diagrams like this, called entity relationship diagrams. Here’s the café’s, from the practice. Orders, and menu items, are the two main tables. Order lines sits between them, with a foreign key to each. Many lines belong to one order, and many lines refer to one menu item. Together, that’s a many-to-many relationship between orders and menu items, with an extra fact on each link: the quantity. Drawing the diagram before writing `CREATE TABLE` is a good habit: mistakes are much cheaper to fix on paper.
