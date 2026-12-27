---
chapter: 22
lesson: 6
---

# SQL from C#

> Your app sends SQL to the database, and reads the rows that come back.
>
> You use SqliteConnection, then SqliteCommand, then SqliteDataReader. They come from the Microsoft.Data.Sqlite package.

So far, you typed SQL by hand. A web app sends the same SQL from its C# code. Let’s see how, with a small console app called `SqlFromCSharp`. In the next chapter, Entity Framework Core will write most of this code for you, but it’s important to see what it does underneath, and one security rule that applies whatever tool you use. Three objects do the work: a connection, which opens the database; a command, which holds one piece of SQL; and a data reader, which reads the result, one row at a time. They come from a NuGet package called `Microsoft.Data.Sqlite`, added with `dotnet add package`, which you’ve done before.

### Two ways for C# to talk to a database

- **By hand, with ADO.NET (this chapter):** you write the SQL, the parameters, and the code that turns rows into objects.
- **With an ORM, EF Core (next chapter):** you work with C# objects. EF Core writes the SQL, with parameters, and fills the objects.

There are two broad ways for C# code to work with a database. By hand, with the classes you’re about to see, known collectively as ADO.NET. You write every piece of SQL, add the parameters, and copy each column into your objects. Full control, but a lot of repetitive code. Or with an object-relational mapper, an ORM, like Entity Framework Core. You work with C# objects and LINQ, and it writes the SQL for you, uses parameters automatically, and fills your objects. Most ASP.NET Core apps use an ORM. But knowing the hand-written way helps you understand, and check, what the ORM does, which is why we start here.

### SqlFromCSharp/Program.cs: reading rows

{{code 22/SqlFromCSharp/Program.cs 1-16}}

Line 1: `using Microsoft.Data.Sqlite`. Lines 6 and 7 read two command-line arguments: a mode, and some text. Line 10 creates a connection, with a connection string: `Data Source=`, and the database file. I use a copy called `demo.db`, so the experiments coming up can’t damage the main file. `using var` means the connection is closed automatically when the program ends. Line 11 opens it.

{{code 22/SqlFromCSharp/Program.cs 11-26}}

Lines 15 to 17: create a command, set its SQL, and call `ExecuteReader`, which runs the `SELECT` and returns a reader. Line 18: `while (reader.Read())`. Each call moves to the next row, and returns `false` when there are no more. Lines 20 to 23 read the columns by position: `GetInt32` for column zero, the id, and `GetString` for the title and priority. And line 23: `IsDBNull` checks for NULL first, because `GetString` on a NULL would throw an exception. A dash is shown instead.

### It works

```text
$ dotnet run -- list
1  Write report     High    2026-11-05
2  Call supplier    High    2026-11-08
3  Renew licence    Medium  2026-11-12
4  Plan team lunch  Low     —
Tasks in the table now: 4
```

And the real output: the four sample tasks, read from the database file by C#, with the missing date of “Plan team lunch” shown as a dash. The last line comes from a count at the end of the program, which I added so we can watch the table during the next experiments: four tasks.

### Three ways to run a command

| Method | Use it for | Returns |
| --- | --- | --- |
| `ExecuteReader()` | `SELECT` with many rows | a reader: `while (reader.Read())` |
| `ExecuteScalar()` | `SELECT` with one value: `COUNT(*)`, `last_insert_rowid()` | that value (object) |
| `ExecuteNonQuery()` | `INSERT`, `UPDATE`, `DELETE`, `CREATE` | the number of rows changed |

A command can be run in three ways, depending on what you expect back. `ExecuteReader`, for a `SELECT` that returns rows, as in the list. `ExecuteScalar`, for a `SELECT` that returns just one value, like a count, or the new id. The program’s last line used it. And `ExecuteNonQuery`, for statements that change data. It returns the number of rows changed, the C# version of `changes()`. TaskFlow’s `Update` and `MarkDone` would use exactly this, to return `true` or `false`.

### Adding a row from C#, inside a transaction

{{code 22/SqlFromCSharp/Program.cs 55-70}}

Here’s how TaskFlow’s `Add` method could look, written by hand. The program’s add mode. Line 55: `connection.BeginTransaction`, the C# version of `BEGIN`. Lines 56 to 62: an `INSERT` command, linked to the transaction, with three parameters. On line 61, `DBNull.Value` is how C# says NULL to a database: C#’s own `null` means the parameter has no value at all, which isn’t the same thing. Line 62: `ExecuteNonQuery`, which returns the number of rows changed. Lines 64 to 67: a second command, in the same transaction, asks for `last_insert_rowid()`, with `ExecuteScalar`.

Line 69: `Commit`. If anything had thrown an exception before this line, the `using` statement would dispose of the transaction without committing, which rolls it back. All or nothing, as in sqlite3.

### Adding, then listing

```text
$ dotnet run -- add "Book dentist"
Inserted 1 row; the database chose Id 5
Tasks in the table now: 5
$ dotnet run -- list
1  Write report     High    2026-11-05
2  Call supplier    High    2026-11-08
3  Renew licence    Medium  2026-11-12
4  Plan team lunch  Low     —
5  Book dentist     Low     —
Tasks in the table now: 5
```

The real output. Inserted one row, and the database chose id 5. And the list now has five tasks, with “Book dentist” at the end, with a dash for its due date. Run the program again tomorrow, and it will still be there: it’s in the file.

### From rows to C# objects

{{code 22/SqlFromCSharp/Program.cs 72-87}}

And the last step: turning rows into C# objects, which the rest of an app wants. At the bottom of the file, a record called `TaskRow`, with an id, a title, and a nullable due date. The objects mode reads each row, converts the due text into a `DateOnly` with `DateOnly.Parse`, or `null` for NULL, and adds a new `TaskRow` to a list. Then ordinary C# works on the list: a LINQ `Where`, for tasks due before the seventh. TaskFlow’s repository will do exactly this, returning `TaskItem` objects instead of `TaskRow` objects.

### Objects, from the database

```text
$ dotnet run -- objects
4 TaskRow objects; due before 2026-11-07:
  TaskRow { Id = 1, Title = Write report, Due = 11/05/2026 }
Tasks in the table now: 4
```

The output: four `TaskRow` objects, and one due before the seventh: “Write report”. Records print themselves with their property names, which is handy for checking. The date is printed in the default, American-style format, month first, because the program didn’t ask for any other. In a real app, the views decide the format, as TaskFlow’s do. This is the work an object-relational mapper, like Entity Framework Core, does for you: turning rows into objects and back, writing the SQL, and always using parameters. Now you know what’s happening underneath.

### When the database says no, in C#

{{code 22/SqlFromCSharp/Program.cs 91-106}}

What happens in C# when the database refuses something, like a `CHECK` rule? The add-bad mode tries to insert a task with the priority Urgent, inside a transaction, and catches the exception: a `SqliteException`.

### The same CHECK rule, from C#

```text
$ dotnet run -- add-bad "Fix bike"
Refused. SqliteErrorCode 19: SQLite Error 19: 'CHECK constraint failed: Priority IN ('High', 'Medium', 'Low')'.
Tasks in the table now: 5
```

The real output: refused, with a `SqliteErrorCode` of 19, the same constraint code sqlite3 showed, and the same message about the `CHECK` rule. `Commit` was never reached, so nothing was saved: still five tasks. In TaskFlow, the form validation from Chapter 19 stops a bad priority long before this. The database’s rule is the safety net, and if it ever catches something, it’s a bug in the app worth logging, with the logger from Chapter 21.

### Recap: SQL from C#

- `SqliteConnection` (`Data Source=file`), then `Open()`
- `CreateCommand()`, `CommandText`, `Parameters.AddWithValue("$name", value)`
- `ExecuteReader`, `ExecuteScalar`, `ExecuteNonQuery`
- `reader.Read()`, `GetInt32`, `GetString`; `IsDBNull` before reading a NULL
- `BeginTransaction` … `Commit` (no `Commit` means rolled back)

A recap of the C# side. A connection, with a connection string naming the file, opened once. A command, with SQL text, and parameters for every value. Three ways to execute it, depending on what you expect back. A reader, read row by row, checking for NULL first. And transactions, committed only when everything worked.

## SQL injection {: data-t="5538" }

### The most important rule: never paste text into SQL

```text
"… WHERE Title = '" + text + "';"
```

> If the text comes from a user, they can change your SQL. This is called **SQL injection**.

Now the most important rule in this chapter. Imagine a search box: type a title, and see the matching task. The obvious way to build the SQL is to paste the user’s text into it, with plus signs, between quotes. That’s called building SQL by concatenation, and it’s dangerous. If the text contains a quote, it can end your string early, and whatever follows becomes part of your SQL. A visitor can change what your query does.

This attack is called SQL injection, and it has been one of the most common ways websites get broken into for over 20 years. Let’s prove it, on the copy.

### The unsafe search

{{code 22/SqlFromCSharp/Program.cs 27-35}}

Here’s the unsafe version, labelled wrong in its comment. Line 31: the SQL is built by joining strings: the start of a `SELECT`, up to an opening quote, then the visitor’s text, then a closing quote and a semicolon. Line 32 prints the SQL it’s about to send, so we can see exactly what the database receives.

### Test 1: normal text, and a name with an apostrophe

```text
$ dotnet run -- search-unsafe "Write report"
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = 'Write report';
  found: 1 Write report
Tasks in the table now: 4
$ dotnet run -- search-unsafe "O'Brien"
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = 'O'Brien';
Unhandled exception. Microsoft.Data.Sqlite.SqliteException (0x80004005): SQLite Error 1: 'near "Brien": syntax error'.
```

With normal text, “Write report”, it works. The SQL looks exactly as intended, and finds task one. This is why the bug survives: every ordinary test passes. Now a perfectly innocent search: `O'Brien`, a common Irish surname. The program crashed, with a syntax error near “Brien”. The apostrophe ended the string early, and the rest, `Brien';`, isn’t valid SQL. A real customer would just see an error page. That’s the harmless version of the problem.

### Test 2: text written to change the query

```text
$ dotnet run -- search-unsafe "x' OR '1'='1"
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = 'x' OR '1'='1';
  found: 1 Write report
  found: 2 Call supplier
  found: 3 Renew licence
  found: 4 Plan team lunch
Tasks in the table now: 4
```

Now someone types this on purpose: `x' OR '1'='1`. Look at the SQL that was sent: `WHERE Title = 'x' OR '1'='1'`. The visitor’s text has added a condition, and `'1'='1'` is always true. So every row came back: all four tasks. In TaskFlow, after Chapter 25, that could be every user’s tasks. On a shop, every customer’s orders. The program didn’t crash, so nobody might notice.

### Test 3: text that deletes everything

```text
$ dotnet run -- search-unsafe "x'; DELETE FROM Tasks; --"
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = 'x'; DELETE FROM Tasks; --';
Tasks in the table now: 0
```

And the worst case: `x'; DELETE FROM Tasks; --`. The SQL sent: a `SELECT`, then a second statement, `DELETE FROM Tasks`, and then two dashes, which turn the leftover quote into a comment, so there’s no syntax error. The last line: tasks in the table now: zero. One search, typed into a search box, emptied the table. This really happened, on the copy, `demo.db`. Some database libraries refuse to run two statements in one command, which would block this particular trick, but not the previous one. The only reliable defence is to never paste text into SQL.

### The safe search: a parameter

{{code 22/SqlFromCSharp/Program.cs 36-51}}

Here’s the safe version. Line 40: the SQL contains a parameter, `$title`, a placeholder. The user’s text is not in the SQL at all. Line 41: `command.Parameters.AddWithValue("$title", …)`, with the text. The value travels to the database separately from the SQL. The database first understands the SQL, with a hole in it, and only then fills the hole with the value, as data. Whatever the value contains, quotes, semicolons, the word `DELETE`, it can only ever be compared with titles. It can never become SQL.

### The same attack, against the safe version

```text
$ dotnet run -- search-safe "Write report"
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = $title;   ($title = Write report)
  found: 1 Write report
Tasks in the table now: 4
$ dotnet run -- search-safe "x' OR '1'='1"
SQL sent: SELECT Id, Title FROM Tasks WHERE Title = $title;   ($title = x' OR '1'='1)
  no task has exactly that title
Tasks in the table now: 4
```

With the safe version, a normal search for “Write report” works as before: it found task 1. And the attack text: no task has exactly that title. The database looked for a task whose title is literally `x' OR '1'…` and found none. Four tasks still in the table. The attack became a harmless, unusual search. So the rule, for this book and for your whole career: never build SQL by joining strings with values. Always use parameters. Entity Framework Core, in the next chapter, uses parameters automatically, which is one of its biggest benefits. Chapter 27 returns to injection, among other attacks.

{{ask ch22-inject}}

## TaskFlow’s SQL {: data-t="5842" }

### Where the database will fit in TaskFlow

{{picture 22-154-0 | TasksController asks for ITaskRepository. A database repository implements it, and sends SQL with parameters to taskflow.db, on disk.}}

Before writing TaskFlow’s SQL, let’s see where it will live. Remember the architecture from Chapter 21. The tasks controller asks for an `ITaskRepository`. It doesn’t know where tasks are stored. In the next chapter, a new class implements that interface by talking to a database. And the database keeps the tasks in a file, on disk. The views won’t change, and the controller and the view component won’t need to know any SQL. That’s the payoff of the interface. They do get a few small edits, because we’ll also make the interface asynchronous. So the SQL we write now is the database end of that chain.

### TaskFlow: Data/queries.sql

{{code 22/TaskFlow/Data/queries.sql 1-16}}

Now TaskFlow’s part of this chapter. It doesn’t use the database yet: that’s the next chapter’s job. But we can design it now. TaskFlow’s project gets a `Data` folder with three files: `schema.sql` and `seed.sql`, which you’ve already run, and `queries.sql`, the SQL each repository method needs, using parameters. `GetAll`, lines 6 to 8: every column we need, listed, ordered by `Done`, then tasks with dates before tasks without, then by date. The same order as the in-memory repository.

{{code 22/TaskFlow/Data/queries.sql 7-22}}

`Find`, lines 11 to 13: the same columns, `WHERE Id = $id`. `Add`, lines 16 to 18: an `INSERT` with four parameters, then `last_insert_rowid()`.

{{code 22/TaskFlow/Data/queries.sql 13-28}}

`Update` and `MarkDone`: each an `UPDATE` with `WHERE Id = $id`, followed by `changes()`, so the method can return `false` when no row matched. Every value is a parameter. There isn’t a single place where text could be pasted in.

### A real mistake while testing the queries

```text
sqlite> .param set $due 2026-11-09
sqlite> .param set $due2 "'2026-11-09'"
sqlite> SELECT $due, typeof($due), $due2, typeof($due2);
+------+--------------+------------+---------------+
| $due | typeof($due) |   $due2    | typeof($due2) |
+------+--------------+------------+---------------+
| 2006 | integer      | 2026-11-09 | text          |
+------+--------------+------------+---------------+
```

To test these queries in sqlite3, you set the parameters by hand, with `.param set`. And testing them, I made a real mistake. My first version said `.param set $due 2026-11-09`, without quotes. The task was saved with a due date of 2006. Here’s why, reproduced: sqlite3 treated the value as a sum: 2026 minus 11 minus nine, which is 2006, an integer. With quotes, inside the parameter, it’s text: the date we meant. Without testing, I’d never have noticed.

In C#, parameters don’t have this problem, because a value’s type comes from C#, not from parsing text. But it’s a good reminder: check the result, not just the absence of errors.

### Every repository query, run with parameters

```text
.param set $id 2
.param set $title "Call supplier about the van"
.param set $priority High
.param set $due "'2026-11-09'"
.param set $notes "Ask for the large van"
```

With the parameters set correctly: id 2, a new title, “Call supplier about the van”, priority High, due the ninth, quoted, and a note.

```text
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

After running every query in the file, on a fresh copy, here’s the table. The `Add` query created task 5, with these values. The `Update` query changed task 2’s title, date, and notes. And `MarkDone` set task 2 to done. Every query does its job. In the next chapter, this SQL becomes TaskFlow’s real storage, and tasks will finally survive a restart.

### Looking ahead: TaskFlow’s future tables

| Table | Columns (sketch) | Chapter |
| --- | --- | --- |
| Tasks | Id, Title, Priority, Due, Done, Notes | 23 |
| Users | Id, Email (`UNIQUE`), PasswordHash, … | 25 |
| Tasks.UserId | a foreign key: whose task is it? | 25 |

And a look ahead, using the design steps from the start of the chapter. In Chapter 23, the `Tasks` table you designed becomes real, behind TaskFlow. In Chapter 25, TaskFlow gets users. A `Users` table, with a unique email address, and not a password, but a password hash, which you’ll learn about there. Never store passwords themselves. And each task gets a `UserId`, a foreign key, so every query can ask: whose task is this? Exactly the per-visitor question from Chapter 21’s case study, answered by the database.

### ITaskRepository, method by method

| Method | SQL | Returns |
| --- | --- | --- |
| `GetAll()` | `SELECT … ORDER BY Done, Due IS NULL, Due` | every row, as TaskItems |
| `Find(id)` | `SELECT … WHERE Id = $id` | one TaskItem, or null |
| `Add(input)` | `INSERT …;` then `last_insert_rowid()` | the new TaskItem, with its Id |
| `Update(id, input)` | `UPDATE … WHERE Id = $id;` then `changes()` | true if 1 row changed |
| `MarkDone(id)` | `UPDATE … SET Done = 1 WHERE Id = $id` | true if 1 row changed |

Here’s the plan for the next chapter, as a table: each method of the interface from Chapter 21, its SQL, and what it returns. `GetAll`: a `SELECT` with the right order, turned into a list of `TaskItem` objects. `Find`: a `SELECT` by id, returning a `TaskItem`, or `null` when no row matches. `Add`: an `INSERT`, then the new id. `Update` and `MarkDone`: an `UPDATE` by id, returning `true` if exactly one row changed.

You could write this class by hand, with the code you just saw, and some teams do. The next chapter shows a tool that writes most of it for you.

### Side by side: today’s C#, tomorrow’s SQL

{{code 22/TaskFlow/Services/InMemoryTaskRepository.cs 23-32}}

To see that the SQL really matches, compare it with the C# it will replace. Here’s the in-memory repository’s `GetAll`, from Chapter 21. Order by `Done`: unfinished first. Then by `Due`, with `DateOnly.MaxValue` standing in for no date, so those go last. And the SQL: `ORDER BY Done, Due IS NULL, Due`. The same three ideas, in the same order. When the database version arrives, the list should look exactly the same. That’s how you know a replacement is correct: same inputs, same outputs. Chapter 28 will turn that comparison into automated tests.

## Guided exercise 4 {: data-t="6212" }

### Guided exercise 4: SQL from C#, and the injection test

> Run SqlFromCSharp: list, the unsafe search with three inputs, and then the safe search.
>
> Make `demo.db` again afterwards: in the Sql folder, run `sqlite3 demo.db`, then `.read 01_schema.sql` and `.read 02_seed.sql`.

Guided exercise four. In the Sql folder, create `demo.db` from the schema and seed files. Then in the `SqlFromCSharp` folder, run `dotnet run -- list`. Then use the unsafe search with “Write report”, with `O'Brien`, and with the always-true text. Read the SQL each one sends. Only then try the delete text, and list again, to see the empty table. Recreate `demo.db`, and repeat every input with the safe search. Finally, in sqlite3, set the parameters by hand, and run TaskFlow’s `queries.sql` on a copy of `taskflow.db`. Check every date you set: does it have quotes?
