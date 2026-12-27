---
chapter: 23
lesson: 6
---

# Case study: the page that ran 31 queries

> **A list of 30 orders, with the number of lines in each. It works. It’s slow.**
>
> The famous N+1 problem: one query for the list, then one more for every item in it.

This chapter’s case study is about the most common performance problem with ORMs. A café manager wants a page listing every order, with the number of items in each. A developer writes the obvious code. It works, and the numbers are right. But on the real database, with thousands of orders, the page takes seconds. It’s called the `N+1` problem: one query for the list, and then one more for every item in the list. Let’s reproduce it, measure it, and fix it.

### Step 1: the obvious code

{{code 23/EfLab/Program.cs 93-104}}

Step one: the obvious code. Line 95: load all the orders. Then a `foreach` loop, and inside it, line 100: count the order lines for this order, with `CountAsync`. It reads naturally: for each order, count its lines. And in C#, with a list in memory, it would be fine. But each `CountAsync` inside the loop is a separate trip to the database. The log counts every command, so we can see the cost.

### Step 2: measure it

```text
$ dotnet run -- n-plus-one
SQL> SELECT "o"."Id", "o"."Customer", "o"."OrderedOn"
     FROM "Orders" AS "o"
     parameters: []
30 orders, 60 lines, 31 SQL commands
```

Step two: measure. The first query selects the orders. Then I switched off the SQL printing, because the next 30 would fill the page. The summary: 30 orders, 60 lines, 31 SQL commands. One for the list, plus one per order: 30 plus one. With SQLite, in a file on the same computer, each query is quick. But with a database server across a network, each trip might take a few milliseconds. With a thousand orders, that’s 1,001 trips, and a page that takes seconds. The number of queries grows with the data, which is the real problem.

### Step 3: why it happens

{{picture 23-128-0 | A diagram. One query selects the 30 orders. Then order 1 needs a query to count its lines, order 2 needs one too, and so on, until order 30. The total is 1 + 30 = 31 round trips.}}

Step three: understand it. One query gets the orders. Then the loop asks the database again, for each one. And again, 30 times in all. 31 round trips, where the database could have answered everything at once. The code hides it, because each `await` looks as cheap as reading a property. The SQL log is what reveals it.

### Experiment: no-include

{{code 23/EfLab/Program.cs 201-205}}

Before the fix, one more experiment, to understand the alternatives. What if we load an order, and just look at its `Lines` property, without counting them with a query? Line 203: the first order. Line 204: print how many lines it has.

### Without Include, the lines simply aren’t loaded

```text
$ dotnet run -- no-include
SQL> SELECT "o"."Id", "o"."Customer", "o"."OrderedOn"
     FROM "Orders" AS "o"
     LIMIT 1
     parameters: []
Order 1 has 0 lines loaded
```

One query, on `Orders`, with `LIMIT 1`. And the answer: order one has zero lines loaded. But every order has two lines, in the database. EF Core only loads what you ask for. `Lines` is an empty list, not a lie, but easy to misread. So the developer faced a choice: count with a separate query per order, which is correct but slow, or ask EF Core to load the lines with the orders, which is the fix you’re about to see.

### Step 4: the fix, Include

{{code 23/EfLab/Program.cs 106-112}}

Step four: the fix. Line 108: `Orders`, with `Include` for the lines, and `ToListAsync`. `Include` tells EF Core: when you load the orders, load each order’s lines too, in the same query. Then line 109 counts the lines in C#, from memory, with no more queries.

### Step 5: measure again

```text
$ dotnet run -- include
SQL> SELECT "o"."Id", "o"."Customer", "o"."OrderedOn", "o0"."Id", "o0"."MenuItemId",
  "o0"."OrderId", "o0"."Quantity"
     FROM "Orders" AS "o"
     LEFT JOIN "OrderLines" AS "o0" ON "o"."Id" = "o0"."OrderId"
     ORDER BY "o"."Id"
     parameters: []
30 orders, 60 lines, 1 SQL command(s)
```

And the measurement. One query, which selects the orders’ columns and the lines’ columns, from `Orders`, with a `LEFT JOIN` to `OrderLines`, on the order’s id. A left join, like the one you wrote by hand, so orders without lines would still appear. Ordered by the order’s id, so EF Core can group the rows back into orders. The result: 30 orders, 60 lines, 1 SQL command. Same answer, one round trip instead of 31. However many orders there are, it stays one.

### Step 6: even better, ask only for what you need

{{code 23/EfLab/Program.cs 114-127}}

Step five: `Include` loads every column of every line, which is more than a count needs. When a page only needs a few values, ask only for those, with `Select`. This is called a projection. Here: Ana’s orders, and for each, its id and its total: the sum of quantity times price, across its lines, and their menu items. Take three.

### One query, and the database does the arithmetic

```text
$ dotnet run -- project
SQL> SELECT "o"."Id", (
     SELECT COALESCE(SUM("o0"."Quantity" * "m"."PriceCents"), 0)
     FROM "OrderLines" AS "o0"
     INNER JOIN "MenuItems" AS "m" ON "o0"."MenuItemId" = "m"."Id"
     WHERE "o"."Id" = "o0"."OrderId") AS "Total"
     FROM "Orders" AS "o"
     WHERE "o"."Customer" = 'Ana'
     ORDER BY "o"."Id"
     LIMIT @p
     parameters: [@p='?' (DbType = Int32)]
Order 2: 13.05
Order 4: 9.30
Order 6: 5.55
```

One query again. The total became a subquery with `SUM` and an `INNER JOIN`, calculated inside the database. Only the ids and totals came back, not every row. And the `LIMIT` is there for taking three. Order two: 13.05. Order four: 9.30. Order six: 5.55. Let’s check one by hand, as the last chapter taught. Order two: one tea, at 1.80, plus three lemon tarts, because `2 % 3 + 1` is 3, at 3.75 each: 11.25. Total: 13.05. Correct.

### The three versions, side by side

| Version | Queries | What comes back | Use when |
| --- | --- | --- | --- |
| Count in a loop | 31 (1 + N) | orders, then 30 counts | never, for a list |
| Include | 1 | every column of orders and lines | you need the related objects |
| Select (projection) | 1 | only the values asked for | you need a few values |

Let’s put the three versions side by side. Counting inside the loop: 31 queries, one plus N, growing with the data. Don’t do this for a list. `Include`: one query, bringing back every column of the orders and their lines. The right choice when the page needs the related objects themselves, for example to show each line. And `Select`, a projection: one query, bringing back only the values you asked for, with the arithmetic done by the database.

The right choice when a page shows a few values. All three give the same numbers. Only the measurement shows the difference, which is why the case study started by measuring.

{{ask ch23-n1}}

### The lessons

- **No queries inside loops:** an `await` inside a `foreach` over database results is a warning sign.
- **Include or Select:** Include for whole related objects; Select for just the values a page needs.
- **Read the log:** in Development, count the SQL commands per page. The number should not grow with the data.

Three lessons. First: a database query inside a loop over database results is a warning sign. Ask yourself whether one query could answer everything. Second: use `Include` when you need the related objects themselves, and `Select` when you only need a few values. And third: read the SQL log while you develop. Count the commands for each page. If the number grows with the amount of data, you’ve found an `N+1` problem. This is exactly how the two list queries in TaskFlow were spotted earlier.

[Write it here and check it](practice.md#one-query){ .btn }

### Your turn: count TaskFlow’s queries

| Page | Queries you should see | Why |
| --- | --- | --- |
| GET /tasks | 2 | the list, and the overdue menu’s component |
| GET /tasks/1 | 2 | FindAsync, and the menu’s component |
| POST /tasks/1/done | 1 (+ the next page’s) | one ExecuteUpdate, then a redirect |

Now use the lesson on TaskFlow itself. Run it, and count the SQL commands in the console for each page. The list page: two. The list, and the overdue menu’s view component, which asks for its own data, as you saw earlier. A details page: two. `FindAsync`, and the menu’s component. Marking a task done: one `UPDATE`, then the redirect loads another page, with its own queries. None of these numbers grow with the number of tasks, so TaskFlow has no `N+1` problem today. Keep counting as it grows: projects arrive in the next chapter, and with them, the temptation to load each task’s project inside a loop.

## Rules and safety {: data-t="5799" }

### The database’s rules still apply

> **Foreign keys, CHECK constraints, transactions: EF Core works with them, not around them**
>
> Three more experiments: an order line for an order that doesn’t exist, a bad quantity, and raw SQL.

Does EF Core respect the rules you learned in the last chapter? Foreign keys, `CHECK` constraints, transactions? Let’s test each one, rather than assume. Three more experiments: an order line for an order that doesn’t exist; an order with a bad quantity; and writing SQL yourself, through EF Core.

### Foreign keys are checked

```text
$ dotnet run -- foreign-key
Refused: SQLite Error 19: 'FOREIGN KEY constraint failed'.
```

An order line for order 999, which doesn’t exist. Refused, with SQLite error 19, because the foreign key constraint failed. Remember the trap from the last chapter: SQLite only checks foreign keys when the `PRAGMA` is on. EF Core’s SQLite provider switches it on for every connection, so the check works without you doing anything. The error arrives as a `DbUpdateException`, with SQLite’s message inside.

### Experiment: all-or-nothing

{{code 23/EfLab/Program.cs 139-156}}

Next: an order for Cleo with two lines, the second with a quantity of zero, which the `CHECK` constraint forbids. One `SaveChangesAsync` for everything. Then a separate context counts Cleo’s orders.

### SaveChanges is one transaction

```text
$ dotnet run -- all-or-nothing
SQL> INSERT INTO "Orders" ("Customer", "OrderedOn")
     VALUES (@p0, @p1)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 4), @p1='?' (DbType = Date)]
SQL> INSERT INTO "OrderLines" ("MenuItemId", "OrderId", "Quantity")
     VALUES (@p2, @p3, @p4)
     RETURNING "Id";
     parameters: [@p2='?' (DbType = Int32), @p3='?' (DbType = Int32), @p4='?' (DbType =
       Int32)]
Refused: SQLite Error 19: 'CHECK constraint failed: CK_OrderLines_Quantity'.
Orders for Cleo: 0
```

EF Core sent the `INSERT` for the order, then the first line, and then the second line was refused, by the `CHECK` constraint on the quantity. And then the count: zero orders for Cleo. The order, and its valid first line, were rolled back too. `SaveChanges` wraps all its statements in a transaction, automatically. It’s the café order from the last chapter’s lesson on transactions, with no `BEGIN` or `ROLLBACK` written by you.

### Experiment: transaction

{{code 23/EfLab/Program.cs 287-303}}

`SaveChanges` is one transaction. But what if your work needs two `SaveChanges`, and you want both, or neither? You can start a transaction yourself. Line 289: `BeginTransactionAsync`. Then add a scone, and save. Add an order for Eve, and save. Line 295: roll back, as if something had gone wrong. Then a fresh context checks whether either was kept.

### Two SaveChanges, rolled back together

```text
$ dotnet run -- transaction
SQL> INSERT INTO "MenuItems" ("Category", "Name", "PriceCents")
     VALUES (@p0, @p1, @p2)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 4), @p1='?' (Size = 5), @p2='?' (DbType = Int32)]
SQL> INSERT INTO "Orders" ("Customer", "OrderedOn")
     VALUES (@p0, @p1)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 3), @p1='?' (DbType = Date)]
SQL> SELECT EXISTS (
     SELECT 1
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Scone')
     parameters: []
SQL> SELECT EXISTS (
     SELECT 1
     FROM "Orders" AS "o"
     WHERE "o"."Customer" = 'Eve')
     parameters: []
Scone saved: False. Eve's order saved: False.
```

Both inserts were sent: the scone, and Eve’s order. Each `SaveChanges` really ran its SQL. But they were inside our transaction, and it was rolled back. Neither the scone nor Eve’s order was saved. `BEGIN` and `ROLLBACK` aren’t shown, because this log only prints commands that run SQL statements, but the result proves what happened. If everything had gone well, you’d call `CommitAsync` instead. And if you forget both, and the transaction is disposed at the end of its `using` block, it’s rolled back. Most of the time, one `SaveChanges` is enough, and you don’t need any of this. Use it when one action really needs several saves.

### Writing SQL yourself: FromSql

{{code 23/EfLab/Program.cs 162-168}}

Sometimes you want to write the SQL yourself. EF Core allows it, with `FromSql`. Line 165: a `SELECT`, written as an interpolated string, with the `$` sign, and the search text inside curly brackets. And the search text is the attack from the last chapter: `x' OR 1=1`. This looks exactly like the dangerous string joining from the last chapter. Is it safe? Let’s see.

### FromSql turns the holes into parameters

```text
$ dotnet run -- raw-sql
SQL> SELECT * FROM MenuItems WHERE Name = @p0
     parameters: [p0='?' (Size = 12)]
Found 0 items
```

The SQL sent: `WHERE Name = @p0`. EF Core’s `FromSql` takes the interpolated string apart: the fixed text becomes the SQL, and each value in curly brackets becomes a parameter. Found zero items: the attack was just an odd search. But be careful with names. There’s also a method called `FromSqlRaw`, which takes an ordinary string. If you build that string with plus, or with interpolation before passing it in, you’re back to pasting text into SQL. The rule doesn’t change: values always travel as parameters.

### LINQ or SQL? A practical rule

- **LINQ, almost always:** lists, details, searches, counts, saving. Typed, checked by the compiler, parameters automatic.
- **FromSql, sometimes:** a query LINQ can’t express well, or one you tuned by hand. Still with parameters.
- **Never:** FromSqlRaw or ExecuteSqlRaw with values joined into the text.

So when should you use LINQ, and when SQL? Here’s a practical rule. LINQ, almost always: for lists, details, searches, counts, and all saving. The compiler checks your property names, and parameters are automatic. If you rename a property, every query that uses it is updated or flagged. `FromSql`, sometimes: for a query that LINQ can’t express well, or one you’ve measured and tuned by hand. It’s still safe, as long as values go in the curly brackets.

And never: the `Raw` methods with values joined into the text. That’s the injection from the last chapter, again, however modern the library around it.

## Independent practice {: data-t="6130" }

### Independent practice (on the [practice page](practice.md))

- **A: Search.** `GET /tasks/search?q=…`: tasks whose title contains the text, ignoring capitals, sorted by title.
- **B: Statistics.** `GET /tasks/stats`: per priority, the number of tasks and how many are done, with one GROUP BY query.

Two independent exercises, both adding a method to `ITaskRepository`, and both answered by one query. The solution is the `TaskFlowPractice` project. Practice A: a search page. `/tasks/search`, with `q` in the query string: the tasks whose title contains the text, ignoring capital letters, sorted by title. Practice B: a statistics page. `/tasks/stats`: for each priority, the number of tasks, and how many are done, computed by the database, with `GROUP BY`.

### Hints, before you look at the solution

| Exercise | Hint |
| --- | --- |
| A | Add `SearchAsync(string text)` to the interface first; the compiler then lists what’s missing |
| A | Lower-case the text in C#, and use `t.Title.ToLower().Contains(text)` in the Where |
| A | Empty search text? Return an empty list without asking the database |
| B | `GroupBy(t => t.Priority)`, then Select a small record: key, `Count()`, `Count(t => t.Done)` |
| B | Check the SQL in the console: one GROUP BY, whatever the number of tasks |
| Both | InMemoryTaskRepository must implement the new methods too: LINQ on its list works |

Some hints, before you look at the solution. Try each exercise for at least 20 minutes first: getting stuck, and getting unstuck, is where the learning happens. Exercise A: start by adding the method to the interface. The compiler then tells you every class that doesn’t implement it yet, which is a useful checklist. To ignore capital letters, lower the search text in C#, and use `t.Title.ToLower().Contains(…)` in the `Where`. And decide what an empty search means.

The solution returns an empty list, without asking the database. Exercise B: `GroupBy` priority, then select a small record, with the key, the count, and the count of done tasks. Check the SQL in the console: there should be one `GROUP BY` query, however many tasks there are. And for both: the in-memory repository implements the same interface, so it needs the new methods too. The same LINQ works on its list, in memory, which is a nice demonstration that LINQ is one language for both.

[Write it here and check it](practice.md#search-stats){ .btn }

### The two new repository methods

{{code 23/Solutions/TaskFlowPractice/Services/EfTaskRepository.cs 76-91}}

The solution’s two methods. `SearchAsync`: lower the search text in C#, then keep the tasks whose lower-case title contains it. As you saw in `EfLab`, that’s what makes it ignore capitals in SQLite. `StatsAsync`: `GroupBy` priority, then select a small record, `PriorityStats`, with the group’s key, its count, and the count of done tasks. You met SQL’s `GROUP BY` in Chapter 22, and its translation in [lesson 4](4-querying-with-linq.md).

### The SQL for both

```text
# GET /tasks/search?q=re
SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."Title"
     FROM "Tasks" AS "t"
     WHERE instr(lower("t"."Title"), @lower) > 0
     ORDER BY "t"."Title"
     parameters: @lower='?' (Size = 2)
# GET /tasks/stats
SQL> SELECT "t"."Priority", COUNT(*), COUNT(CASE
         WHEN "t"."Done" THEN 1
     END)
     FROM "Tasks" AS "t"
     GROUP BY "t"."Priority"
```

The search’s SQL uses `instr` on `lower(Title)`, and keeps the rows where the result is greater than zero. The search text is a parameter. I also searched for the injection text from the last chapter: zero tasks found, as it should be. And the statistics: a `SELECT` of the priority, `COUNT(*)`, and a `COUNT` with a `CASE` that counts only the done tasks, with `GROUP BY` on the priority. One query, whatever the number of tasks. The database did the counting.

### Practice A, running

{{picture 23-151-0 | Screenshot of “Search tasks”: the text “re” was typed, and the page says “2 tasks found for "re".”: Renew licence and Write report.}}

And the pages, in Chromium. A search for “re”: two tasks, “Renew licence”, with a capital R, and “Write report”. With plain `Contains`, “Renew licence” would have been missed.

### Practice B, running

{{picture 23-152-0 | Screenshot of “Tasks by priority”: High 2 tasks, Low 1, Medium 1. None of them is done.}}

And the statistics: high, two tasks, none done; low, one; medium, one. The order is the database’s grouping order, alphabetical here. If you’d like high, medium, low, sort the results in C#, with a method that ranks the priorities, like the task list does.

### Chapter 22 by hand, Chapter 23 with EF Core

| Task | Chapter 22 (by hand) | Chapter 23 (EF Core) |
| --- | --- | --- |
| Create the table | CREATE TABLE in a .sql file | a migration from the class |
| Change the table | ALTER TABLE, by hand | a new migration |
| Read rows | SELECT + `reader.GetString(…)` | LINQ + `ToListAsync()` |
| Save a row | INSERT + 6 parameters | Add + `SaveChangesAsync()` |
| Avoid injection | your discipline | automatic (and FromSql) |
| See the SQL | you wrote it | the log, ToQueryString, migrations script |

Before the common mistakes, let’s put the last two chapters side by side. Creating the table: by hand, a `CREATE TABLE` statement. With EF Core, a migration, generated from the class. Changing it: `ALTER TABLE`, by hand, or a new migration. Reading rows: a `SELECT`, and copying each column out of a reader, or LINQ and `ToListAsync`. Saving: an `INSERT` with six parameters, or `Add` and `SaveChangesAsync`. Avoiding injection: your own discipline, or automatic.

And seeing the SQL: by hand, you wrote it. With EF Core, you read it, in the log, with `ToQueryString`, or with `migrations script`. The SQL is still there, and still matters. You just write much less of it.

## Common mistakes {: data-t="6419" }

### Common mistakes, and how to spot them

| Mistake | Symptom | Fix |
| --- | --- | --- |
| Forgetting SaveChangesAsync | the change vanishes on refresh; no error | `await SaveChangesAsync()` |
| Changing an AsNoTracking object | nothing is saved | load it tracked (FindAsync) |
| A query inside a loop | the number of queries grows with the data | Include or Select |
| Missing await | warning CS4014; odd, random errors | await every …Async call |
| A singleton using the DbContext | “Cannot consume scoped service…” | AddScoped for repositories |
| Model changed, no migration | “no such column” at run time | `dotnet ef migrations add …` |
| Assuming Contains ignores case | searches miss capitalised words | ToLower on both sides; test |

Here are this chapter’s common mistakes, with the symptom you’d notice. Forgetting `SaveChangesAsync`: the change disappears, with no error. You saw it. Changing an object loaded with `AsNoTracking`: nothing is saved. A query inside a loop: the case study. A missing `await`: the compiler warns you, and the program may behave strangely, because the work runs without anyone waiting for it. Never ignore that warning. A singleton that uses the context: Chapter 21’s captive dependency message. Changing an entity class without adding a migration: the database doesn’t have the new column, and queries fail when they run. And assuming `Contains` ignores capital letters.

### Error messages you’ll meet, and what they mean

| Message (start) | Usually means |
| --- | --- |
| SQLite Error 1: 'no such table: Tasks' | migrations not applied to this database file |
| SQLite Error 19: 'FOREIGN KEY constraint failed' | a reference to a row that doesn’t exist |
| SQLite Error 19: 'CHECK constraint failed' | a value breaks a rule in the table |
| The LINQ expression … could not be translated | a method EF Core can’t turn into SQL |
| Unable to create a 'DbContext' of type … | dotnet ef can’t build or start the app |
| Your target project … doesn't match your migrations assembly | running dotnet ef in the wrong folder |

And here are error messages you’re likely to meet, with what they usually mean. The exact wording can vary between versions, but the start is recognisable. “No such table”: the database file exists, but the migrations haven’t been applied to it. Often, the app is looking at a different file than you think: check the connection string, and the folder the app runs in. “FOREIGN KEY constraint failed”: you saw it in the lab. A reference to a row that doesn’t exist. “CHECK constraint failed”: a value breaks one of the table’s rules. “Could not be translated”: a method EF Core can’t turn into SQL, also from the lab. “Unable to create a DbContext”: the `dotnet ef` tool builds and starts your app to find the context.

If the build fails, or `Program.cs` throws at startup, this is what you see. Run `dotnet build` first, and fix any errors. And a message about the target project, or the migrations assembly: you’re probably in the wrong folder. Go to the folder with the project file, and try again.

### This chapter’s words, in one place

| Word | Meaning |
| --- | --- |
| ORM | a library that maps classes to tables, and writes SQL |
| DbContext / DbSet | the session with the database / one table |
| migration | a recorded change to the database’s design |
| change tracking | EF Core noting what you added, changed, removed |
| AsNoTracking | read-only results: faster, never saved |
| navigation property | Order.Lines: from one object to its related ones |
| Include / projection | load related rows / ask only for the values you need |
| N+1 | one query for a list, plus one per item |

And this chapter’s vocabulary, in one place, to finish this section. An ORM: a library that maps classes to tables, and writes the SQL. A `DbContext` is the session with the database, and a `DbSet` is one table. A migration is a recorded change to the database’s design. Change tracking is EF Core noting what you added, changed and removed, until you save. `AsNoTracking` gives read-only results: a little faster, and never saved. A navigation property goes from one object to its related ones, like an order’s lines. `Include` loads related rows.

A projection, with `Select`, asks only for the values you need. And `N+1`: one query for a list, plus one more for each item in it.

### When something’s wrong with the data: a routine

1. **Describe the symptom:** what you expected, what you saw.
2. **Read the console:** which SQL ran? Any error?
3. **No SQL at all?** Missing SaveChanges, or not tracked.
4. **Run the SQL yourself:** ToQueryString, then sqlite3.
5. **Check the data:** sqlite3: what’s really in the table?
6. **Fix, then test again:** the same steps that showed the problem.

When something’s wrong with the data, here’s a routine that finds most problems quickly. One: describe the symptom precisely. What did you expect, and what did you see? The change disappeared after a refresh. The list is missing a task. Two: read the console. Which SQL ran, for that request? Was there an error? Three: if no `UPDATE` or `INSERT` ran at all, the change never left your program: a missing `SaveChanges`, or an object that wasn’t tracked. Four: if the SQL ran, but the results are surprising, run it yourself: `ToQueryString`, then sqlite3. Five: look at the data itself, with sqlite3. Maybe the query is right, and the data isn’t what you thought, like a title with a capital letter.

And six: fix it, then repeat the exact steps that showed the problem, to prove it’s gone. You’ve used every one of these tools in this chapter.
