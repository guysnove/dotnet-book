---
chapter: 22
---

# Quiz and summary for chapter 22

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- A database keeps data on disk, with rules, for many users at once
- Tables, rows, columns; a primary key for each row; NULL means no value
- `CREATE TABLE` with types, `NOT NULL`, `DEFAULT`, `CHECK`, `UNIQUE`
- `SELECT … WHERE … ORDER BY … LIMIT`; `COUNT`, `SUM`, `GROUP BY`, `HAVING`, `CASE`
- `INSERT`, `UPDATE`, `DELETE`; `WHERE` first; `BEGIN`, `COMMIT`, `ROLLBACK`
- Foreign keys and `JOIN` (inner, left); indexes and query plans
- From C#: connection, command, reader; parameters, never pasted text

Let’s sum up. A database keeps data on disk, enforces rules, and serves many users at once. It stores rows in tables, each row identified by a primary key, and NULL means no value. `CREATE TABLE` defines columns, types, and rules. `SELECT` asks questions: filter, sort, limit, count, and group. `INSERT`, `UPDATE`, and `DELETE` change data, safely with `WHERE` and transactions. Foreign keys link tables, joins combine them, and indexes make searches fast. And C# talks to a database with a connection, a command, and a reader, always with parameters.

### Words from this chapter

| Word | Meaning |
| --- | --- |
| table, row, column | where data lives; one thing; one fact about every thing |
| primary key | a column that identifies each row (Id) |
| foreign key | a column that holds another table’s key (ProjectId) |
| NULL | no value; tested with `IS NULL` |
| constraint | a rule: `NOT NULL`, `CHECK`, `UNIQUE`, `REFERENCES` |
| transaction | changes that succeed or fail together (`BEGIN`, `COMMIT`, `ROLLBACK`) |
| index | a sorted lookup that makes searches fast |
| parameter | a value sent separately from the SQL (`$title`) |

Here are this chapter’s words in one place, to keep. Table, row, column. Primary key and foreign key. NULL, and constraints, the rules a database enforces. Transactions, indexes, and parameters. If you can explain each of these to someone else in one sentence, you’ve understood this chapter.

### Your SQL cheat sheet

```sql
-- read
SELECT Id, Title FROM Tasks WHERE Done = 0 AND Due IS NOT NULL ORDER BY Due LIMIT 10;
SELECT Priority, COUNT(*) FROM Tasks GROUP BY Priority HAVING COUNT(*) > 1;
SELECT t.Title, p.Name FROM Tasks AS t LEFT JOIN Projects AS p ON p.Id = t.ProjectId;
-- change (WHERE first!)
BEGIN;
INSERT INTO Tasks (Title, Priority) VALUES ('Book dentist', 'Low');
UPDATE Tasks SET Done = 1 WHERE Id = 3;
DELETE FROM Tasks WHERE Id = 5;
COMMIT;            -- or ROLLBACK;
-- design
CREATE TABLE Projects (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL UNIQUE);
CREATE INDEX IX_Tasks_Due ON Tasks (Due);
PRAGMA foreign_keys = ON;   -- SQLite only
```

That is a one-page cheat sheet, with the shapes of everything you’ve used. Reading: `SELECT` with `WHERE`, `ORDER BY` and `LIMIT`; grouping; and a `LEFT JOIN`. Changing, inside a transaction: `INSERT`, `UPDATE`, `DELETE`, the last two with `WHERE`, and `COMMIT`, or `ROLLBACK`. And design: `CREATE TABLE`, `CREATE INDEX`, and SQLite’s foreign key `PRAGMA`. Keep it next to you while you practise. After a few days, you won’t need it.
