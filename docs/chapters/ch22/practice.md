---
chapter: 22
---

# Practice for chapter 22

Write your SQL in the box and select “Check my answer”. The page tries it on the sample data, and often on other data too, and shows what works and what does not yet. An exercise without a box is for sqlite3 on your own computer.
{ .lead }

Every check starts with fresh data, so you can’t break anything. Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

## Before you start
- Install sqlite3: macOS has it; Ubuntu/Debian `sudo apt install sqlite3`; Windows: sqlite.org/download.html → "sqlite-tools-win-x64" zip → copy `sqlite3.exe` into the `Sql` folder and run `.\sqlite3`.
- Work in `chapters/ch22/code/Sql`. Start each session with `.headers on` and `.mode table`.
- Results below are the real ones from this chapter (run on 7 November 2026, sqlite3 3.45.1).

## Guided exercise 1 — TaskFlow's table, and your first questions
`sqlite3 taskflow.db` → `.read 01_schema.sql` → `.read 02_seed.sql` → `.tables`, `SELECT * FROM Tasks;`
Write a query for each:

1. High-priority tasks (expected: Write report, Call supplier)
2. Tasks with no due date — use `IS NULL` (Plan team lunch)
3. Titles containing "en" (Renew licence)
4. The two tasks due soonest, dated tasks first (Write report, Call supplier)
5. Number of tasks per priority (High 2, Low 1, Medium 1)
6. Overdue tasks, using '2026-11-07' as today (Write report)

{{exercise high-tasks}}

{{exercise no-date}}

{{exercise title-search}}

{{exercise soonest-two}}

{{exercise per-priority}}

{{exercise overdue-tasks}}

{{exercise repair-queries}}

## Guided exercise 2 — changing data, safely
1. Insert two tasks (one with every column, one with only a title); use `last_insert_rowid()`.
2. Mark one done with `UPDATE … WHERE Id = …`; delete the other by Id. Wrap each change in `BEGIN; … COMMIT;` and check `changes()` first.
3. Try the three inserts that must fail (no title; priority 'Urgent'; an existing Id). Read each message.
4. `BEGIN; UPDATE Tasks SET Done = 1;` — look at the damage — `ROLLBACK;` and check the table is back.
5. (2b) In `cafe.db`: BEGIN, an order and two lines (one with Quantity 0), ROLLBACK, check counts; then again correctly with COMMIT.

{{exercise add-tasks}}

{{exercise safe-change}}

{{exercise missing-where}}

{{exercise cafe-order}}

## Guided exercise 3 — projects, joins and an index
1. `.read 03_projects.sql`
2. Inner join (4 rows), left join (5 rows), tasks per project (Office move 2, Quarterly report 1, Team events 1).
3. An orphan task with ProjectId 99: accepted without `PRAGMA foreign_keys = ON;`, refused with it. Try deleting a project that has tasks.
4. `EXPLAIN QUERY PLAN` for the overdue query, `CREATE INDEX IX_Tasks_Due ON Tasks (Due);`, and again: SCAN becomes SEARCH.

{{exercise rooms-table}}

{{exercise every-task}}

{{exercise project-count}}

{{exercise due-index}}

## Guided exercise 4 — SQL from C#, and the injection test
1. In `Sql`: `sqlite3 demo.db` then `.read 01_schema.sql` and `.read 02_seed.sql`.
2. In `SqlFromCSharp`: `dotnet run -- list`; `dotnet run -- search-unsafe "Write report"`; `… "O'Brien"`; `… "x' OR '1'='1"`. Read the SQL each one sends.
3. `dotnet run -- search-unsafe "x'; DELETE FROM Tasks; --"` then `list` (0 tasks). Recreate demo.db and repeat every input with `search-safe`.
4. Also try `add "Book dentist"`, `objects`, and `add-bad "Fix bike"`.
5. Run TaskFlow's `Data/queries.sql` on a copy of taskflow.db, setting parameters with `.param set`. Dates need inner quotes: `.param set $due "'2026-11-09'"`.

{{ask ch22-inject}}

## Guided exercise 5 — the café's new menu
In a copy of cafe.db: try `.import --csv --skip 1 menu_extra.csv MenuItems` (it fails — read why), import through a staging table, then change one price with `INSERT … ON CONFLICT (Name) DO UPDATE …`, then export the menu to CSV and open it in a spreadsheet.

{{exercise new-price}}

## Independent practice — Sunny Café (cafe.sql)
`sqlite3 cafe.db` → `.read cafe.sql`. Answer in SQL:

1. Drinks under 2.50, cheapest first, prices shown with two decimals
2. How many items in each category
3. Everything Ana has ordered (date, item, quantity)
4. The total of each order
5. The best seller by quantity
6. Items nobody has ordered
7. Raise cake prices by 10%, rounded to whole cents, then check
Solutions: `cafe_solutions.sql`, and the answers at the end of this page.

{{exercise cheap-drinks}}

{{exercise menu-count}}

{{exercise ana-orders}}

{{exercise order-totals}}

{{exercise best-seller}}

{{exercise never-ordered}}

{{exercise cake-prices}}

## Challenge
Add a `Tags` and `TaskTags` table to your taskflow.db, tag three tasks, and write a query listing each tag with the number of **unfinished** tasks that have it. Check for the fan-out problem.

{{exercise tag-count}}

## Answers

Every result here is the real output from this chapter's runs.

<details class="answer" markdown="1"><summary>Guided exercise 1</summary>

```
sqlite> SELECT Id, Title FROM Tasks WHERE Priority = 'High';
+----+---------------+
| Id |     Title     |
+----+---------------+
| 1  | Write report  |
| 2  | Call supplier |
+----+---------------+
```

```
sqlite> SELECT Id, Title FROM Tasks WHERE Due IS NULL;
+----+-----------------+
| Id |      Title      |
+----+-----------------+
| 4  | Plan team lunch |
+----+-----------------+
```

```
sqlite> SELECT Id, Title FROM Tasks WHERE Title LIKE '%en%';
+----+---------------+
| Id |     Title     |
+----+---------------+
| 3  | Renew licence |
+----+---------------+
```

```
sqlite> SELECT Title, Due FROM Tasks ORDER BY Due IS NULL, Due LIMIT 2;
+---------------+------------+
|     Title     |    Due     |
+---------------+------------+
| Write report  | 2026-11-05 |
| Call supplier | 2026-11-08 |
+---------------+------------+
```

```
sqlite> SELECT Priority, COUNT(*) AS Tasks FROM Tasks GROUP BY Priority;
+----------+-------+
| Priority | Tasks |
+----------+-------+
| High     | 2     |
| Low      | 1     |
| Medium   | 1     |
+----------+-------+
```

```
sqlite> SELECT Id, Title, Due FROM Tasks WHERE Done = 0 AND Due < '2026-11-07';
+----+--------------+------------+
| Id |    Title     |    Due     |
+----+--------------+------------+
| 1  | Write report | 2026-11-05 |
+----+--------------+------------+
```


</details>

<details class="answer" markdown="1"><summary>Guided exercise 2</summary>

```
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

```
sqlite> INSERT INTO Tasks (Priority) VALUES ('High');
Runtime error near line 1: NOT NULL constraint failed: Tasks.Title (19)
```

```
sqlite> INSERT INTO Tasks (Title, Priority) VALUES ('Fix bike', 'Urgent');
Runtime error near line 1: CHECK constraint failed: Priority IN ('High', 'Medium', 'Low') (19)
```

```
sqlite> INSERT INTO Tasks (Id, Title) VALUES (1, 'Same id as Write report');
Runtime error near line 1: UNIQUE constraint failed: Tasks.Id (19)
```

```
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

#### 2b — the café order

```
sqlite> PRAGMA foreign_keys = ON;
sqlite> BEGIN;
sqlite> INSERT INTO Orders (Customer, OrderedOn) VALUES ('Cleo', '2026-11-07');
sqlite> INSERT INTO OrderLines (OrderId, MenuItemId, Quantity) VALUES (last_insert_rowid(), 1, 2);
sqlite> INSERT INTO OrderLines (OrderId, MenuItemId, Quantity) VALUES (4, 3, 0);
Runtime error near line 5: CHECK constraint failed: Quantity > 0 (19)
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

```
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


</details>

<details class="answer" markdown="1"><summary>Guided exercise 3</summary>

```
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

```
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

```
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

```
sqlite> INSERT INTO Tasks (Title, ProjectId) VALUES ('Orphan task', 99);
sqlite> SELECT Id, Title, ProjectId FROM Tasks WHERE ProjectId = 99;
+----+-------------+-----------+
| Id |    Title    | ProjectId |
+----+-------------+-----------+
| 6  | Orphan task | 99        |
+----+-------------+-----------+
```

```
sqlite> PRAGMA foreign_keys = ON;
sqlite> INSERT INTO Tasks (Title, ProjectId) VALUES ('Another orphan', 99);
Runtime error near line 2: FOREIGN KEY constraint failed (19)
```

```
sqlite> PRAGMA foreign_keys = ON;
sqlite> DELETE FROM Projects WHERE Name = 'Office move';
Runtime error near line 2: FOREIGN KEY constraint failed (19)
```

```
sqlite> EXPLAIN QUERY PLAN SELECT * FROM Tasks WHERE Due < '2026-11-07';
QUERY PLAN
`--SCAN Tasks
```

```
sqlite> EXPLAIN QUERY PLAN SELECT * FROM Tasks WHERE Due < '2026-11-07';
QUERY PLAN
`--SEARCH Tasks USING INDEX IX_Tasks_Due (Due<?)
```


</details>

<details class="answer" markdown="1"><summary>Guided exercise 4</summary>

```
$ dotnet run -- list
1  Write report     High    2026-11-05
2  Call supplier    High    2026-11-08
3  Renew licence    Medium  2026-11-12
4  Plan team lunch  Low     —
Tasks in the table now: 4
```

```
$ dotnet run -- search-safe Write report
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = $title;   ($title = Write report)
  found: 1 Write report
Tasks in the table now: 4
```

```
$ dotnet run -- search-unsafe Write report
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = 'Write report';
  found: 1 Write report
Tasks in the table now: 4
```

```
$ dotnet run -- search-unsafe O'Brien
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = 'O'Brien';
Unhandled exception. Microsoft.Data.Sqlite.SqliteException (0x80004005): SQLite Error 1: 'near "Brien": syntax error'.
```

```
$ dotnet run -- search-unsafe x' OR '1'='1
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = 'x' OR '1'='1';
  found: 1 Write report
  found: 2 Call supplier
  found: 3 Renew licence
  found: 4 Plan team lunch
Tasks in the table now: 4
```

```
$ dotnet run -- search-safe x' OR '1'='1
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = $title;   ($title = x' OR '1'='1)
  no task has exactly that title
Tasks in the table now: 4
```

```
$ dotnet run -- search-unsafe x'; DELETE FROM Tasks; --
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = 'x'; DELETE FROM Tasks; --';
Tasks in the table now: 0
```

```
$ dotnet run -- list
Tasks in the table now: 0
```

```
$ dotnet run -- objects
4 TaskRow objects; due before 2026-11-07:
  TaskRow { Id = 1, Title = Write report, Due = 11/05/2026 }
Tasks in the table now: 4
```

```
$ dotnet run -- add Book dentist
Inserted 1 row; the database chose Id 5
Tasks in the table now: 5
```

```
$ dotnet run -- list
1  Write report     High    2026-11-05
2  Call supplier    High    2026-11-08
3  Renew licence    Medium  2026-11-12
4  Plan team lunch  Low     —
5  Book dentist     Low     —
Tasks in the table now: 5
```

```
$ dotnet run -- add-bad Fix bike
Refused. SqliteErrorCode 19: SQLite Error 19: 'CHECK constraint failed: Priority IN ('High', 'Medium', 'Low')'.
Tasks in the table now: 5
```

TaskFlow's queries with parameters:

```
.param set $id 2
.param set $title "Call supplier about the van"
.param set $priority High
.param set $due "'2026-11-09'"
.param set $notes "Ask for the large van"
sqlite> SELECT * FROM Tasks;
+----+-----------------------------+----------+------------+------+-----------------------+
| Id |            Title            | Priority |    Due     | Done |         Notes         |
+----+-----------------------------+----------+------------+------+-----------------------+
| 1  | Write report                | High     | 2026-11-05 | 0    |                       |
| 2  | Call supplier about the van | High     | 2026-11-09 | 1    | Ask for the large van |
| 3  | Renew licence               | Medium   | 2026-11-12 | 0    |                       |
| 4  | Plan team lunch             | Low      |            | 0    |                       |
| 5  | Call supplier about the van | High     | 2026-11-09 | 0    | Ask for the large van |
+----+-----------------------------+----------+------------+------+-----------------------+
```


</details>

<details class="answer" markdown="1"><summary>Guided exercise 5</summary>

```
sqlite> .import --csv menu_extra.csv NewItems
sqlite> INSERT INTO MenuItems (Name, Category, PriceCents)
   ...>     SELECT Name, Category, CAST(PriceCents AS INTEGER) FROM NewItems;
sqlite> DROP TABLE NewItems;
sqlite> SELECT Id, Name, Category, PriceCents FROM MenuItems WHERE Id > 6;
+----+-----------------+----------+------------+
| Id |      Name       | Category | PriceCents |
+----+-----------------+----------+------------+
| 7  | Flat white      | Drink    | 260        |
| 8  | Banana bread    | Cake     | 320        |
| 9  | Soup of the day | Food     | 480        |
+----+-----------------+----------+------------+
```

```
sqlite> INSERT INTO MenuItems (Name, Category, PriceCents) VALUES ('Tea', 'Drink', 190)
   ...> ON CONFLICT (Name) DO UPDATE SET PriceCents = excluded.PriceCents;
sqlite> SELECT Name, PriceCents FROM MenuItems WHERE Name = 'Tea';
+------+------------+
| Name | PriceCents |
+------+------------+
| Tea  | 190        |
+------+------------+
```


</details>

<details class="answer" markdown="1"><summary>Independent practice (cafe_solutions.sql)</summary>

```
sqlite> SELECT Name, printf('%.2f', PriceCents / 100.0) AS Price
   ...> FROM MenuItems
   ...> WHERE Category = 'Drink' AND PriceCents < 250
   ...> ORDER BY PriceCents;
+--------+-------+
|  Name  | Price |
+--------+-------+
| Tea    | 1.80  |
| Coffee | 2.20  |
+--------+-------+
```

```
sqlite> SELECT Category, COUNT(*) AS Items
   ...> FROM MenuItems
   ...> GROUP BY Category
   ...> ORDER BY Category;
+----------+-------+
| Category | Items |
+----------+-------+
| Cake     | 2     |
| Drink    | 3     |
| Food     | 1     |
+----------+-------+
```

```
sqlite> SELECT Orders.OrderedOn, MenuItems.Name, OrderLines.Quantity
   ...> FROM Orders
   ...> JOIN OrderLines ON OrderLines.OrderId = Orders.Id
   ...> JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId
   ...> WHERE Orders.Customer = 'Ana'
   ...> ORDER BY Orders.OrderedOn, MenuItems.Name;
+------------+-------------+----------+
| OrderedOn  |    Name     | Quantity |
+------------+-------------+----------+
| 2026-11-06 | Coffee      | 2        |
| 2026-11-06 | Lemon tart  | 1        |
| 2026-11-07 | Carrot cake | 2        |
| 2026-11-07 | Coffee      | 1        |
+------------+-------------+----------+
```

```
sqlite> SELECT Orders.Id, Orders.Customer,
   ...>        printf('%.2f', SUM(OrderLines.Quantity * MenuItems.PriceCents) / 100.0) AS Total
   ...> FROM Orders
   ...> JOIN OrderLines ON OrderLines.OrderId = Orders.Id
   ...> JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId
   ...> GROUP BY Orders.Id
   ...> ORDER BY Orders.Id;
+----+----------+-------+
| Id | Customer | Total |
+----+----------+-------+
| 1  | Ana      | 8.15  |
| 2  | Ben      | 7.30  |
| 3  | Ana      | 9.20  |
+----+----------+-------+
```

```
sqlite> SELECT MenuItems.Name, SUM(OrderLines.Quantity) AS Sold
   ...> FROM OrderLines
   ...> JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId
   ...> GROUP BY MenuItems.Id
   ...> ORDER BY Sold DESC
   ...> LIMIT 1;
+--------+------+
|  Name  | Sold |
+--------+------+
| Coffee | 3    |
+--------+------+
```

```
sqlite> SELECT MenuItems.Name
   ...> FROM MenuItems
   ...> LEFT JOIN OrderLines ON OrderLines.MenuItemId = MenuItems.Id
   ...> WHERE OrderLines.Id IS NULL;
+---------------+
|     Name      |
+---------------+
| Hot chocolate |
+---------------+
```

```
sqlite> UPDATE MenuItems
   ...> SET PriceCents = CAST(ROUND(PriceCents * 1.10) AS INTEGER)
   ...> WHERE Category = 'Cake';
```

```
sqlite> SELECT Name, printf('%.2f', PriceCents / 100.0) AS Price
   ...> FROM MenuItems
   ...> WHERE Category = 'Cake';
+-------------+-------+
|    Name     | Price |
+-------------+-------+
| Lemon tart  | 4.13  |
| Carrot cake | 3.85  |
+-------------+-------+
```


</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/22).
