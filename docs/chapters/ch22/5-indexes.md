---
chapter: 22
lesson: 5
---

# Indexes

```sql
CREATE INDEX IX_Tasks_Due ON Tasks (Due);
```

> Like the index at the back of a book: find rows without reading every one.

With four tasks, any question is instant. With 4 million, a question like which tasks are overdue could mean reading every single row. Indexes prevent that. An index is like the index at the back of a book. Instead of reading every page to find a word, you look it up in a sorted list, which tells you where to go. A database index is a sorted list of one column’s values, pointing at the rows. You create one with `CREATE INDEX`, a name, `ON`, the table, and the column.

### Before and after: EXPLAIN QUERY PLAN

```text
sqlite> EXPLAIN QUERY PLAN SELECT * FROM Tasks WHERE Due < '2026-11-07';
QUERY PLAN
`--SCAN Tasks
sqlite> CREATE INDEX IX_Tasks_Due ON Tasks (Due);
sqlite> EXPLAIN QUERY PLAN SELECT * FROM Tasks WHERE Due < '2026-11-07';
QUERY PLAN
`--SEARCH Tasks USING INDEX IX_Tasks_Due (Due<?)
sqlite> EXPLAIN QUERY PLAN SELECT * FROM Tasks WHERE Id = 3;
QUERY PLAN
`--SEARCH Tasks USING INTEGER PRIMARY KEY (rowid=?)
```

You don’t have to guess whether an index is used: ask. `EXPLAIN QUERY PLAN`, before a `SELECT`, shows how SQLite intends to find the rows, without running the query. For tasks due before the seventh, before any index, the plan says `SCAN`. Scan means read every row. Then I created an index on `Due`, and asked again: the plan says `SEARCH`, using the index `IX_Tasks_Due`. Search means jump straight to the right place, using the index. On a big table, that’s the difference between milliseconds and seconds.

And searching by `Id` needed no index at all: SQLite searched with the integer primary key. Every table already has one for its primary key. So finding task three, for the details page, is always fast.

### When to add an index

- **Worth it:** columns that you often search, sort or join by, such as Due, ProjectId or a user’s email.
- **The cost:** every `INSERT`, `UPDATE` and `DELETE` must also update each index, and indexes take space.

So should every column have an index? No. Add them for columns you often search by, sort by, or join on: the due date, foreign keys like `ProjectId`, a user’s email address for signing in. But each index must be updated whenever rows change, and takes space. So for a table that’s written to constantly, too many indexes slow it down. Measure with `EXPLAIN QUERY PLAN`, and add indexes where they actually help.

{{ask ch22-index}}

### Many users at once: what SQLite does

- **Reading:** many connections can read at the same time.
- **Writing:** one write transaction at a time. The others wait briefly. That is fine for most small and medium sites.

Earlier I said a database lets many requests work at the same time. Here’s what that means for SQLite, honestly. Many connections can read at the same time. But SQLite allows only one write transaction at a time, for the whole file. Other writers wait their turn, usually for a few milliseconds. For TaskFlow, and for most small and medium sites, that’s plenty. Very busy sites, with many simultaneous writes, use server databases like PostgreSQL or SQL Server, which can let many writers work on different rows at once. Moving later is much easier when your app talks to the database through one repository class.

### Measured: 200,000 rows, without and with an index

```text
sqlite> CREATE TABLE Tasks (Id INTEGER PRIMARY KEY, Title TEXT NOT NULL, Due TEXT);
sqlite> WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < 200000)
   ...> INSERT INTO Tasks (Title, Due) SELECT 'Task ' || i, date('2020-01-01', '+' || (i % 2500) || ' days') FROM n;
sqlite> SELECT COUNT(*) AS Rows FROM Tasks;
+--------+
|  Rows  |
+--------+
| 200000 |
+--------+
```

Let’s measure, instead of just reading query plans. I made a test database with 200,000 tasks. The insert uses a recursive query, with `RECURSIVE`, which counts from 1 to 200,000, and makes one task for each number, with due dates spread over about seven years. You don’t need to understand that query yet: it’s just a quick way to make test data. 200,000 rows. The file is about 10 megabytes.

```text
sqlite> SELECT COUNT(*) AS DueThatDay FROM Tasks WHERE Due = '2024-06-01';
+------------+
| DueThatDay |
+------------+
| 80         |
+------------+
Run Time: real 0.016 user 0.003437 sys 0.004965
sqlite> SELECT COUNT(*) AS DueThatDay FROM Tasks WHERE Due = '2024-06-01';
+------------+
| DueThatDay |
+------------+
| 80         |
+------------+
Run Time: real 0.012 user 0.006451 sys 0.000739
```

Then `.timer on`, which shows how long each statement takes, and a count of tasks due on one day, twice. 80 tasks. The time the processor spent, shown as user, was a few thousandths of a second each time. The real time was larger, more than a hundredth of a second, because it includes waiting for the disk, and that number varies between runs and between computers.

```text
sqlite> SELECT COUNT(*) AS DueThatDay FROM Tasks WHERE Due = '2024-06-01';
+------------+
| DueThatDay |
+------------+
| 80         |
+------------+
Run Time: real 0.000 user 0.000092 sys 0.000009
sqlite> SELECT COUNT(*) AS DueThatDay FROM Tasks WHERE Due = '2024-06-01';
+------------+
| DueThatDay |
+------------+
| 80         |
+------------+
Run Time: real 0.000 user 0.000047 sys 0.000004
```

Then create the index, and the same query, twice: the user time drops below a tenth of a thousandth of a second, and the real time rounds to zero. Same answer, 80, found by looking it up, instead of reading 200,000 rows. With millions of rows and many visitors, this difference decides whether a page feels instant or broken.

### Dates in SQLite

```text
sqlite> SELECT date('now') AS Today, date('now', '+2 days') AS InTwoDays;
+------------+------------+
|   Today    | InTwoDays  |
+------------+------------+
| 2026-11-08 | 2026-11-10 |
+------------+------------+
```

One last SQLite detail, about dates. SQLite has date functions that work with the year, month, day text format. `date('now')` gives today’s date. And `date('now', '+2 days')` gives the date in two days. TaskFlow’s due soon count from Chapter 21 could be written this way. One caution: `date('now')` is today in UTC, universal time, not necessarily your local date. It matched here, but just after midnight, or just before, in some time zones, it would be a day off. That’s one reason TaskFlow takes today from its `TimeProvider`, in C#, and sends it to the database as a parameter.

### TaskFlow’s table, at the end of the experiments

```text
sqlite> SELECT * FROM Tasks;
+----+-----------------+----------+------------+------+-------+-----------+
| Id |      Title      | Priority |    Due     | Done | Notes | ProjectId |
+----+-----------------+----------+------------+------+-------+-----------+
| 1  | Write report    | High     | 2026-11-05 | 1    |       | 2         |
| 2  | Call supplier   | High     | 2026-11-08 | 1    |       | 1         |
| 3  | Renew licence   | Medium   | 2026-11-12 | 0    |       | 1         |
| 4  | Plan team lunch | Medium   |            | 0    |       | 3         |
| 5  | Book dentist    | Medium   |            | 0    |       |           |
+----+-----------------+----------+------------+------+-------+-----------+
```

Here’s TaskFlow’s table after all our experiments: five tasks, a `ProjectId` column, two tasks done. Every change you saw is in that file, on disk. If I closed sqlite3, turned the computer off, and opened the file tomorrow, this is exactly what I’d see. That’s the whole point.

## Guided exercise 3 {: data-t="4930" }

### Guided exercise 3: projects, joins and an index

> Run `03_projects.sql`, write the three joins, test the foreign key, and add an index.
>
> Check: the inner join has 4 rows and the left join 5. The orphan insert fails only with `PRAGMA foreign_keys = ON`. SCAN becomes SEARCH.

Guided exercise three. Run `03_projects.sql` in your `taskflow.db`. Write the inner join, the left join, and the count of tasks per project, and check you get four rows, five rows, and three counts. Then try an orphan task, with and without `PRAGMA foreign_keys = ON`, and try deleting a project that has tasks. Finally, run `EXPLAIN QUERY PLAN` for the overdue question, create the index on `Due`, and run it again. You should see `SCAN` become `SEARCH`.

[Write the joins here and check them](practice.md#every-task){ .btn } [Add the index here](practice.md#due-index){ .btn }

### Recap: changing and linking data

- `INSERT`, `UPDATE … WHERE`, `DELETE … WHERE`; check with `changes()`
- `BEGIN`, check, `COMMIT` or `ROLLBACK`: all or nothing
- One table for each kind of thing; link them with foreign keys (`REFERENCES`)
- `INNER JOIN` (only matches), `LEFT JOIN` (keep every row on the left)
- SQLite: `PRAGMA foreign_keys = ON`
- Indexes speed up searches: check with `EXPLAIN QUERY PLAN`

And a recap of the second part. `INSERT`, `UPDATE`, and `DELETE` change data. Check with `changes()`. Transactions make several changes all or nothing. Each kind of thing gets its own table, linked by foreign keys. Inner join keeps matches; left join keeps every row on the left. SQLite needs the foreign keys `PRAGMA`. And indexes speed up searches, which `EXPLAIN QUERY PLAN` can confirm.
