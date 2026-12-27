---
chapter: 22
lesson: 3
---

# Changing data safely

## Changing data {: data-t="2777" }

### Changing data: INSERT, UPDATE, DELETE

| Statement | What it does |
| --- | --- |
| `INSERT` | adds rows |
| `UPDATE` | changes rows |
| `DELETE` | removes rows |

So far, we’ve only read data. Three more statements change it. `INSERT` adds rows. `UPDATE` changes values in existing rows. `DELETE` removes rows. With `SELECT`, these four are often called CRUD: create, read, update, delete. Almost every app, including TaskFlow, is built around them: add a task, list tasks, edit a task, and, one day, remove a task. Chapter 24 is all about building CRUD pages.

### INSERT, and checking the result

```text
sqlite> INSERT INTO Tasks (Title, Priority, Due) VALUES ('Book dentist', 'Low', NULL);
sqlite> SELECT * FROM Tasks WHERE Title = 'Book dentist';
+----+--------------+----------+-----+------+-------+
| Id |    Title     | Priority | Due | Done | Notes |
+----+--------------+----------+-----+------+-------+
| 5  | Book dentist | Low      |     | 0    |       |
+----+--------------+----------+-----+------+-------+
```

`INSERT INTO Tasks`, with a title, a priority, and a due date, and the values: “Book dentist”, Low, and `NULL`, written without quotes, meaning no value. Then a `SELECT` to check. SQLite gave it id 5, the next number, and `Done` is zero, from the default.

### Which id did the database choose?

```text
sqlite> INSERT INTO Tasks (Title) VALUES ('Water the plants');
sqlite> SELECT last_insert_rowid() AS NewId;
+-------+
| NewId |
+-------+
| 6     |
+-------+
sqlite> SELECT * FROM Tasks WHERE Id = last_insert_rowid();
+----+------------------+----------+-----+------+-------+
| Id |      Title       | Priority | Due | Done | Notes |
+----+------------------+----------+-----+------+-------+
| 6  | Water the plants | Medium   |     | 0    |       |
+----+------------------+----------+-----+------+-------+
```

When your app adds a task, it usually needs to know the new id: to redirect to its details page, for example. Here, I inserted “Water the plants”, giving only the title. Then `last_insert_rowid()`, a SQLite function, returned 6: the id chosen for the row I just inserted. And selecting that row shows the defaults at work: priority Medium, done zero. Only the title came from me. TaskFlow’s `Add` method will do exactly this: insert, then ask for the new id.

## Rules the database enforces {: data-t="2876" }

### Three inserts the database refused

```text
sqlite> INSERT INTO Tasks (Priority) VALUES ('High');
Runtime error near line 1: NOT NULL constraint failed: Tasks.Title (19)
sqlite> INSERT INTO Tasks (Title, Priority) VALUES ('Fix bike', 'Urgent');
Runtime error near line 1: CHECK constraint failed: Priority IN ('High', 'Medium', 'Low') (19)
sqlite> INSERT INTO Tasks (Id, Title) VALUES (1, 'Same id as Write report');
Runtime error near line 1: UNIQUE constraint failed: Tasks.Id (19)
```

Now let’s test the rules from the schema, with three bad inserts. First, a task with a priority but no title. The real answer: the `NOT NULL` constraint on `Tasks.Title` failed. Nothing was saved. Second, a priority of Urgent. The `CHECK` constraint failed, and the message even repeats the rule. Third, a task with id 1, which already exists. The `UNIQUE` constraint on `Tasks.Id` failed. A primary key must be unique. The number 19 in brackets is SQLite’s code for a constraint failure. This is a second line of defence. TaskFlow already validates forms in C#, as you learned in Chapter 19.

But the database checks too, so even a bug in your code, or someone using a different tool, can’t put a task without a title into the table. Validate in the app for friendly messages; enforce in the database for safety.

### UNIQUE, on a column that isn’t the key

```text
sqlite> INSERT INTO Projects (Name) VALUES ('Office move');
Runtime error near line 1: UNIQUE constraint failed: Projects.Name (19)
```

`UNIQUE` works for any column, not just the primary key. The Projects table, coming later in this chapter, has a unique name. Adding a second project called “Office move” was refused, because of the `UNIQUE` constraint on `Projects.Name`. In a sign-in system, the same rule stops two accounts from using one email address: you’ll see that in Chapter 25.

## Changing data {: data-t="2978" }

### UPDATE one row

```text
sqlite> UPDATE Tasks SET Done = 1 WHERE Id = 1;
sqlite> SELECT Id, Title, Done FROM Tasks WHERE Id = 1;
+----+--------------+------+
| Id |    Title     | Done |
+----+--------------+------+
| 1  | Write report | 1    |
+----+--------------+------+
```

`UPDATE` changes existing rows: `UPDATE Tasks SET Done = 1 WHERE Id = 1`. That’s exactly what the Done button in TaskFlow does. The `SELECT` afterwards shows “Write report” with `Done` set to 1. Look at the shape: update which table, set which columns to which values, and where, to say which rows. Using the primary key, `Id = 1`, guarantees exactly one row. You can set several columns at once, separated by commas, like TaskFlow’s edit page will.

### How many rows changed?

```text
sqlite> UPDATE Tasks SET Priority = 'Medium' WHERE Priority = 'Low';
sqlite> SELECT changes() AS RowsChanged;
+-------------+
| RowsChanged |
+-------------+
| 2           |
+-------------+
```

An `UPDATE` can change many rows at once. This one sets `Priority` to Medium, where it is Low. Then `changes()`, another SQLite function, says how many rows the last statement changed: two. “Plan team lunch” and “Book dentist” were both low. TaskFlow’s repository uses exactly this to know whether an update worked. If someone edits task 99, which doesn’t exist, the `UPDATE` changes zero rows, and the method returns `false`, which becomes a 404 page. Same behaviour as now, but from the database.

### DELETE

```text
sqlite> DELETE FROM Tasks WHERE Title = 'Water the plants';
sqlite> SELECT changes() AS RowsDeleted;
+-------------+
| RowsDeleted |
+-------------+
| 1           |
+-------------+
sqlite> SELECT COUNT(*) AS TasksLeft FROM Tasks;
+-----------+
| TasksLeft |
+-----------+
| 5         |
+-----------+
```

And `DELETE` removes rows: `DELETE FROM Tasks WHERE Title = 'Water the plants';`. `changes()` says one row was deleted. And `COUNT(*)` says five tasks are left. Deleting by title is fine in a practice database. In an app, delete by the primary key, because two tasks could share a title. And there’s no undo button in SQL. Which brings us to this chapter’s case study.

## Case study: the UPDATE without WHERE {: data-t="3097" }

```sql
UPDATE Tasks SET Done = 1;
```

> A perfectly valid statement. It marks **every** task in the table as done.

Now the case study. It’s about the most famous mistake in SQL, and it’s made by beginners and experienced people alike. Someone wants to mark one task as done, types `UPDATE Tasks SET Done = 1`, and presses Enter before typing the `WHERE` clause. It’s not a syntax error. It’s a perfectly valid statement, and it does exactly what it says: set `Done` to 1, in every row, because no `WHERE` clause means no filter. There’s no confirmation, and no undo. Let’s see it happen, safely, and learn the habit that makes it harmless.

### Step 1: the table before

```text
sqlite> SELECT Id, Title, Done FROM Tasks;
+----+-----------------+------+
| Id |      Title      | Done |
+----+-----------------+------+
| 1  | Write report    | 1    |
| 2  | Call supplier   | 0    |
| 3  | Renew licence   | 0    |
| 4  | Plan team lunch | 0    |
| 5  | Book dentist    | 0    |
+----+-----------------+------+
```

Step one: the table before. “Write report” is done, from earlier. The other four are still to do.

### Step 2: the mistake, inside a transaction

```text
sqlite> BEGIN;
sqlite> UPDATE Tasks SET Done = 1;
sqlite> SELECT changes() AS RowsChanged;
+-------------+
| RowsChanged |
+-------------+
| 5           |
+-------------+
sqlite> SELECT Id, Title, Done FROM Tasks;
+----+-----------------+------+
| Id |      Title      | Done |
+----+-----------------+------+
| 1  | Write report    | 1    |
| 2  | Call supplier   | 1    |
| 3  | Renew licence   | 1    |
| 4  | Plan team lunch | 1    |
| 5  | Book dentist    | 1    |
+----+-----------------+------+
```

Step two. This time, I started with `BEGIN`, which opens a transaction. Inside a transaction, changes aren’t final until you say `COMMIT`. Then the mistake: `UPDATE Tasks SET Done = 1`, with no `WHERE`.

`changes()` says five rows changed. Not one: five. And the `SELECT` confirms it: every task is now done. Imagine this was a real app: every visitor’s tasks would have disappeared from their to-do lists at once.

```text
sqlite> ROLLBACK;
sqlite> SELECT Id, Title, Done FROM Tasks;
+----+-----------------+------+
| Id |      Title      | Done |
+----+-----------------+------+
| 1  | Write report    | 1    |
| 2  | Call supplier   | 0    |
| 3  | Renew licence   | 0    |
| 4  | Plan team lunch | 0    |
| 5  | Book dentist    | 0    |
+----+-----------------+------+
```

But we’re inside a transaction. `ROLLBACK` cancels everything since `BEGIN`. And the final `SELECT` shows the table exactly as it was before: “Write report” done, the other four still to do. The mistake never became permanent.

### Step 3: what a transaction is

{{picture 22-084-0 | A flow. BEGIN starts a group of changes. INSERT, UPDATE and DELETE are visible to you, but not final. Check with SELECT and changes(). Is it what you meant? No: ROLLBACK undoes every change since BEGIN. Yes: COMMIT makes all changes permanent.}}

Step three: understand the tool that saved us. A transaction is a group of changes that succeed or fail together. `BEGIN` starts it. Then any number of changes. They’re visible inside your session, but not final. Then you check: a `SELECT`, and `changes()`. Is this what I meant? If yes, `COMMIT` makes every change permanent, all together. If no, `ROLLBACK` undoes every change since `BEGIN`, as if they never happened. Transactions also protect you from failures: if the power goes off halfway through, the database comes back with either all of the changes, or none. Never half. That’s the A in a famous word for database guarantees, ACID: atomic, meaning all or nothing.

### Two people, one row: why databases lock

- **Without care:** Ana and Ben both read “Tea: 20 left”, both sell 15, and both write “5 left”. The sales of one of them vanished from the count.
- **With transactions:** the database makes the changes take turns, so the second one sees the first one’s result. SQLite allows one writer at a time.

Transactions have one more job, related to the case study from Chapter 21: protecting data when two people change it at once. Imagine two cashiers, each selling 15 teas, at the same moment. Both read 20 left, both subtract 15, both write five. But 30 were sold. The count is wrong, and nobody saw an error. It’s called a lost update. Databases prevent this by making conflicting changes take turns, inside transactions. In SQLite, only one transaction can write at a time, so the second waits, and then works with the first one’s result. Writing the change as one statement, like `SET Stock = Stock - 15`, rather than reading in C# and writing back, also helps, because the database does the read and the write together.

### Step 4: the safe habit

```text
sqlite> BEGIN;
sqlite> SELECT Id, Title, Done FROM Tasks WHERE Title = 'Call supplier';
+----+---------------+------+
| Id |     Title     | Done |
+----+---------------+------+
| 2  | Call supplier | 0    |
+----+---------------+------+
sqlite> UPDATE Tasks SET Done = 1 WHERE Title = 'Call supplier';
sqlite> SELECT changes() AS RowsChanged;
+-------------+
| RowsChanged |
+-------------+
| 1           |
+-------------+
```

Step four: the habit. `BEGIN`. Then, before updating, run a `SELECT` with exactly the `WHERE` clause you plan to use. It shows one row: “Call supplier”. That’s the row the update will change.

Then the `UPDATE`, with the same `WHERE`. `changes()` says 1, which matches what the `SELECT` showed.

```text
sqlite> COMMIT;
sqlite> SELECT Id, Title, Done FROM Tasks;
+----+-----------------+------+
| Id |      Title      | Done |
+----+-----------------+------+
| 1  | Write report    | 1    |
| 2  | Call supplier   | 1    |
| 3  | Renew licence   | 0    |
| 4  | Plan team lunch | 0    |
| 5  | Book dentist    | 0    |
+----+-----------------+------+
```

Only then, `COMMIT`. The final `SELECT` shows “Call supplier” done, and everything else untouched.

### Even bigger: DROP TABLE

```text
sqlite> DROP TABLE StrictTasks;
sqlite> SELECT * FROM StrictTasks;
Parse error near line 2: no such table: StrictTasks
```

There’s an even more dangerous statement than `UPDATE` without `WHERE`: `DROP TABLE`, which deletes a whole table, its design and all its rows. I dropped a practice table called `StrictTasks`. The next `SELECT` said that there was no such table. No confirmation was asked. You’ll use `DROP TABLE` when redesigning a practice database. On real data, never without a backup. Which brings us to backups.

### A backup you can read: .dump

```text
sqlite> .dump Projects
PRAGMA foreign_keys=OFF;
BEGIN TRANSACTION;
CREATE TABLE Projects (
    Id    INTEGER PRIMARY KEY,
    Name  TEXT NOT NULL UNIQUE
);
INSERT INTO Projects VALUES(1,'Office move');
INSERT INTO Projects VALUES(2,'Quarterly report');
INSERT INTO Projects VALUES(3,'Team events');
COMMIT;
```

Sqlite3 can write a database out as SQL: `.dump`. Here, just the Projects table. The output is a script: create the table, then insert each row, inside a transaction. Running that script on an empty database rebuilds the table exactly. With a file database like SQLite, you can also simply copy the file while the app isn’t writing to it, or use the `.backup` command, which makes a safe copy even while it’s in use. Whatever the database, the rule is the same: before risky changes, make a backup, and check that you can restore it.

### The lessons

- **Write WHERE first:** type the `WHERE` clause before the `SET`. Test it with a `SELECT`.
- **BEGIN, check, COMMIT:** when you change data by hand, use a transaction, and check `changes()` before `COMMIT`.
- **Let code do it:** in TaskFlow, every `UPDATE` and `DELETE` uses `WHERE Id = $id`, written once and tested.

Three lessons. First: write the `WHERE` clause first, and test it with a `SELECT`, before you write `UPDATE` or `DELETE`. Second: when you change data by hand, especially on a real database, start with `BEGIN`, check the number of changes, and only then `COMMIT`. And make sure there’s a backup: you’ll see backups in Chapter 29. And third: in an app, people don’t type `UPDATE` statements. The code does, with `WHERE Id = ` and a parameter, written once, and tested. That’s one more reason apps talk to databases through a repository, as TaskFlow will.

{{ask ch22-change}}

[Repair the UPDATE here and check it](practice.md#missing-where){ .btn }

## Transactions with several steps {: data-t="3483" }

### Transactions protect work with several steps

> An order is one row in Orders, plus one row in OrderLines for each item.
>
> If one line fails, the whole order must fail. Half an order is worse than none.

Transactions aren’t only an undo button for mistakes. Their real job is protecting work that needs several statements. Take the café: placing an order means inserting one row in `Orders`, and one row in `OrderLines` for each item. If the second item fails, perhaps the quantity is wrong, you don’t want an order with only some of its items. All or nothing. Here’s a real test, on a copy of the café database.

### An order that fails halfway

```text
sqlite> PRAGMA foreign_keys = ON;
sqlite> BEGIN;
sqlite> INSERT INTO Orders (Customer, OrderedOn) VALUES ('Cleo', '2026-11-07');
sqlite> INSERT INTO OrderLines (OrderId, MenuItemId, Quantity) VALUES (last_insert_rowid(), 1, 2);
sqlite> INSERT INTO OrderLines (OrderId, MenuItemId, Quantity) VALUES (4, 3, 0);
Runtime error near line 5: CHECK constraint failed: Quantity > 0 (19)
```

`BEGIN`. Insert an order for Cleo. Insert her first line: two teas, using `last_insert_rowid()` for the order’s id. Then the second line, with a quantity of zero, which the `CHECK` rule refuses, because the quantity must be greater than zero.

```text
sqlite> ROLLBACK;
sqlite> SELECT COUNT(*) AS Orders FROM Orders;
+--------+
| Orders |
+--------+
| 3      |
+--------+
sqlite> SELECT COUNT(*) AS Lines FROM OrderLines;
+-------+
| Lines |
+-------+
| 6     |
+-------+
```

So we roll back. And the counts prove it: three orders, six lines, exactly as before. Cleo’s order, and her first line, which had succeeded, were both undone. In an app, the code does exactly this: if anything fails, roll back. Entity Framework Core does it for you when it saves several changes together.

### The same order, done right

```text
sqlite> PRAGMA foreign_keys = ON;
sqlite> BEGIN;
sqlite> INSERT INTO Orders (Customer, OrderedOn) VALUES ('Cleo', '2026-11-07');
sqlite> INSERT INTO OrderLines (OrderId, MenuItemId, Quantity) VALUES (last_insert_rowid(), 1, 2);
sqlite> INSERT INTO OrderLines (OrderId, MenuItemId, Quantity) VALUES (4, 3, 1);
sqlite> COMMIT;
sqlite> SELECT o.Customer, m.Name, l.Quantity FROM Orders AS o
   ...> JOIN OrderLines AS l ON l.OrderId = o.Id JOIN MenuItems AS m ON m.Id = l.MenuItemId
   ...> WHERE o.Customer = 'Cleo';
+----------+---------------+----------+
| Customer |     Name      | Quantity |
+----------+---------------+----------+
| Cleo     | Tea           | 2        |
| Cleo     | Hot chocolate | 1        |
+----------+---------------+----------+
```

And with a quantity of one instead, every statement succeeds, so we `COMMIT`, and the join shows Cleo’s order: two teas and a hot chocolate. Either the whole order exists, or none of it does. That’s what makes transactions essential for anything involving money, stock, or bookings.

## Looking back {: data-t="3591" }

### Recap: transactions

- `BEGIN; … COMMIT;` makes changes permanent together
- `ROLLBACK;` undoes everything since `BEGIN`
- A failure halfway: nothing is saved (atomic)
- Check with `SELECT` and `changes()` before `COMMIT`
- In C#: `BeginTransaction()` … `Commit()`

A short recap of transactions, because you’ll rely on them from now on. `BEGIN` and `COMMIT` make several changes permanent together. `ROLLBACK` undoes everything since `BEGIN`. A failure halfway leaves nothing behind. Check before you commit. And in C#, the same idea: `BeginTransaction`, then `Commit`. You’ll see that soon.

## Guided exercise 2 {: data-t="3621" }

### Guided exercise 2: changing data, safely

> Insert, update and delete in `taskflow.db`, with every change inside `BEGIN … COMMIT`.
>
> Then try the three bad inserts, and the `UPDATE` without `WHERE`, followed by `ROLLBACK`.

Guided exercise two, in your `taskflow.db`. Insert two tasks of your own: one with every column, one with only a title. Use `last_insert_rowid()` to find the second one’s id. Mark one done with `UPDATE`, and delete the other, by id. Wrap each change in `BEGIN`, a check, and `COMMIT`. Then try the three inserts the database should refuse, and read each message. Finally, `BEGIN`, run `UPDATE Tasks SET Done = 1` with no `WHERE`, look at the damage, and `ROLLBACK`. Check that the table is back as it was. Doing it once on purpose is the best way to never do it by accident.

[Write the changes here and check them](practice.md#add-tasks){ .btn }

### Guided exercise 2b: a café order, all or nothing

> In `cafe.db`: `BEGIN`, an order, two lines (one with Quantity 0), `ROLLBACK`. Then again, correctly, with `COMMIT`.
>
> Check the counts of Orders and OrderLines after each attempt.

A second part for this exercise, in the café database. Begin a transaction, insert an order for yourself, and two order lines, the second with a quantity of zero. Read the error, and roll back. Count the orders and order lines: nothing should have changed. Then do it again correctly, commit, and check your order with a join, like solution three. If you forget the pragma for foreign keys, try an order line with a menu item id of 99, and see what happens with and without it.

[Write it here and check it](practice.md#cafe-order){ .btn }
