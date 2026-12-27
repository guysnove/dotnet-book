---
chapter: 23
lesson: 4
---

# Querying with LINQ

## EF Lab {: data-t="3517" }

### EF Lab: Chapter 22’s café, through EF Core

> **Three classes, one context, and a dozen small experiments**
>
> Every run starts from a fresh database: 3 menu items and 30 orders with 2 lines each. The SQL EF Core sends is printed.

To understand EF Core properly, let’s leave TaskFlow for a while, and experiment in a small console app, `EfLab`. It uses the café database from the last chapter’s practice: menu items, orders, and order lines. Each experiment is one `dotnet run`, with its name after two dashes. Every run starts from a fresh database: three menu items, and 30 orders with two lines each. And every SQL command EF Core sends is printed, so we can see exactly what our C# became.

### EfLab/Data/Cafe.cs: three entity classes

{{code 23/EfLab/Data/Cafe.cs 3-18}}

The three entity classes. `MenuItem`, lines 4 to 10: an id, a name, a category, and a price in cents, like the last chapter’s table. `Order`, lines 12 to 18: an id, a customer, a date, and line 17, something new: a list of order lines, called `Lines`. It’s not a column. It’s a navigation property: a way to go from an order to its lines, in C#, like following a foreign key in SQL.

{{code 23/EfLab/Data/Cafe.cs 5-28}}

`OrderLine`, lines 20 to 28. `OrderId`, line 23, is the foreign key, a real column. Line 24, `Order`, is the navigation back to the order. And the same pair for the menu item. EF Core recognises these by their names: a property called `OrderId` next to one called `Order` is understood as a relationship, and becomes a foreign key with `REFERENCES`, automatically.

### EfLab/Data/CafeContext.cs

{{code 23/EfLab/Data/CafeContext.cs 2-17}}

The context, with three `DbSet`s: one per table, lines 8 to 10.

{{code 23/EfLab/Data/CafeContext.cs 32-47}}

This is a console app, with no dependency injection, so the context configures itself, in `OnConfiguring`, line 19. Line 21: `UseSqlite`, with the file `cafe.db`. Line 23: `LogTo`, with a function that receives every log message. It counts the commands EF Core executes, and prints their SQL. Line 22, and the constructor on line 17, are for one later experiment, which logs parameter values. The `Tidy` method, at the bottom, just trims the message for display.

### Program.cs: a fresh database for every run

{{code 23/EfLab/Program.cs 9-24}}

And `OnModelCreating`, from line 33: the menu item’s name is required and unique, and there are two `CHECK` constraints: a price above zero, and a quantity above zero. Remember those: you’ll see them refuse bad data.

{{code 23/EfLab/Program.cs 9-24}}

The start of `Program.cs`. Line 10: `EnsureDeletedAsync`: delete the database file, if it exists. Line 11: `EnsureCreatedAsync`: create the database, and its tables, straight from the model. `EnsureCreatedAsync` is handy for labs, tests, and prototypes. But it doesn’t create a migrations history, so it can’t be used together with migrations, and it can’t update an existing database later. For real apps, like TaskFlow, always use migrations.

{{code 23/EfLab/Program.cs 18-34}}

Then the sample data: three menu items, then 30 orders, each with two lines, created as ordinary C# objects, nested inside each other. One `SaveChangesAsync` saves orders and lines together, and fills in all the foreign keys. Then, from line 32, the experiment itself runs, with a new context.

### Guided exercise 4: predict, then run

| Step | Do this | Check |
| --- | --- | --- |
| 1 | `cd code/23/EfLab; dotnet build` | Build succeeded |
| 2 | Read the “query” case in Program.cs; write down the SQL you expect | on paper, before running |
| 3 | `dotnet run -- query` | compare: columns, WHERE, ORDER BY |
| 4 | Same for `query-variable`: constants or parameters? | @category, @maxPrice |
| 5 | Change 250 to 200 in “query”; predict the results; run | only one drink left |
| 6 | Run any experiment twice | identical output: a fresh database each time |

Guided exercise four, for the lab. The skill to build is predicting the SQL before you see it, then checking. Step one: go to the `EfLab` folder, and build it. Step two: read the query experiment in `Program.cs`, and write down, on paper, the SQL you expect: which columns, which `WHERE`, which `ORDER BY`. Step three: run it, and compare. Don’t worry about the quotes and the aliases, like `m`. Check the meaning. Step four: the same for query variable. Before running: will the values be constants, or parameters? Step five: change the code. 250 becomes 200. Predict the results, then run. Coffee costs 220, so only tea is left. Step six: run any experiment twice.

The output is identical, because each run deletes and recreates the database. So you can experiment freely: nothing you do in the lab lasts.

## Querying {: data-t="3837" }

### Experiment: query

{{code 23/EfLab/Program.cs 38-45}}

The first experiment: a query, in LINQ. Menu items, where the category is Drink and the price is under 250, ordered by price, and then `ToListAsync`. Nothing happens until line 43: `ToListAsync` is what actually runs the query. Before that, it’s just a description of a question.

### The SQL it became

```text
$ dotnet run -- query
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Drink' AND "m"."PriceCents" < 250
     ORDER BY "m"."PriceCents"
     parameters: []
Tea: 180
Coffee: 220
```

And the SQL. It selects the four columns, from `MenuItems`, with `WHERE Category = 'Drink' AND PriceCents < 250`, and `ORDER BY PriceCents`. It’s exactly the query you wrote by hand in the last chapter’s practice, solution one. Then the results: tea, coffee. But look closely: Drink and 250 appear directly in the SQL, not as parameters. Is that injection? No: they were constants, written in the C# code itself, so EF Core knows they can’t come from a user. Let’s see what happens with variables.

### Experiment: query-variable

{{code 23/EfLab/Program.cs 47-55}}

The same question, but the category and the price are in variables, lines 49 and 50. That’s how it is in a real app: the values come from the form or the address.

### Variables become parameters, automatically

```text
$ dotnet run -- query-variable
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = @category AND "m"."PriceCents" < @maxPrice
     parameters: [@category='?' (Size = 5), @maxPrice='?' (DbType = Int32)]
2 drinks
```

Now the `WHERE` clause says `@category`, and `@maxPrice`: parameters, named after the variables. EF Core decides automatically: anything that could vary is sent as a parameter. You don’t have to remember. That’s the protection from the last chapter, built in.

### Experiment: contains

{{code 23/EfLab/Program.cs 57-65}}

Next, a detail that surprised me while building this chapter’s practice. `Contains`, line 59: `MenuItems` whose name contains a small t. And line 61, the same, but with `ToLower` on the name first.

### Contains is case-sensitive in SQLite

```text
$ dotnet run -- contains
SQL> SELECT "m"."Name"
     FROM "MenuItems" AS "m"
     WHERE instr("m"."Name", 't') > 0
     parameters: []
SQL> SELECT "m"."Name"
     FROM "MenuItems" AS "m"
     WHERE instr(lower("m"."Name"), 't') > 0
     parameters: []
Contains("t"):           Lemon tart
ToLower().Contains("t"): Lemon tart, Tea
```

The SQL: not `LIKE`, as you might expect, but `instr`, a SQLite function that finds one text inside another, exactly, including capital letters. So the search for a small t found only the lemon tart. Tea, with a capital T, was missed. The second query used `lower`, on the name, and found both. This is why reading the SQL matters. In C#, `string.Contains` is case-sensitive too, so EF Core is being consistent. But visitors searching for “tea”, or “Tea”, expect the same results.

The practice exercise’s search uses `ToLower` on both sides for exactly this reason. Other databases can behave differently here, depending on their settings: always test searches with real data.

### Experiment: page

{{code 23/EfLab/Program.cs 207-216}}

A few more querying experiments. Almost every list on a website is shown in pages: the first 20 results, then the next 20. In LINQ, that’s `Skip` and `Take`. Line 209: page two, five per page. Order by id first: paging without an order makes no sense, because without `ORDER BY`, the database may return rows in any order. Then `Skip((pageNumber - 1) * pageSize)`: skip the first five. `Take` five. And select just the id.

### Skip and Take become OFFSET and LIMIT

```text
$ dotnet run -- page
SQL> SELECT "o"."Id"
     FROM "Orders" AS "o"
     ORDER BY "o"."Id"
     LIMIT @p OFFSET @p
     parameters: [@p='?' (DbType = Int32)]
Page 2: orders 6, 7, 8, 9, 10
```

The SQL selects the id from the orders, in order of id, with `LIMIT` and `OFFSET`, both sent as parameters. `LIMIT` and `OFFSET` are SQLite’s words for `Take` and `Skip`. And the result: page two holds orders six to ten. Exactly what we asked for.

### Experiment: aggregates

{{code 23/EfLab/Program.cs 218-223}}

Next, the questions that return a single value. `CountAsync`, with a condition: how many orders did Ana place? `AnyAsync`: is there at least one cake on the menu? And `SumAsync`: how many items were sold, across all order lines?

### Count, Any and Sum: computed by the database

```text
$ dotnet run -- aggregates
SQL> SELECT COUNT(*)
     FROM "Orders" AS "o"
     WHERE "o"."Customer" = 'Ana'
     parameters: []
SQL> SELECT EXISTS (
     SELECT 1
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Cake')
     parameters: []
SQL> SELECT COALESCE(SUM("o"."Quantity"), 0)
     FROM "OrderLines" AS "o"
     parameters: []
Ana's orders: 15. Any cake: True. Items sold: 90.
```

Three queries. A `SELECT COUNT(*)`, where the customer is Ana. A `SELECT EXISTS`, where the category is Cake: `EXISTS` stops at the first match, which is cheaper than counting. And a `SELECT` with `COALESCE(SUM(…), 0)`. `COALESCE` is there in case there are no rows: the sum of nothing is NULL in SQL, and EF Core turns that into zero. The answers: Ana has 15 orders, there is a cake, and 90 items were sold. Only three small numbers travelled from the database to the program. Compare that with loading every order line into memory, and adding them up in C#: same answer, far more work.

### Experiment: untranslatable

{{code 23/EfLab/Program.cs 225-234}}

Now, a limit of EF Core. Line 228: `MenuItems`, with `Where(m => Rules.IsCheap(m))`. `IsCheap` is an ordinary C# method, at the bottom of the file, that checks the price is under 250. It compiles fine. What does EF Core do with it?

### EF Core can’t translate your own methods

```text
$ dotnet run -- untranslatable
The LINQ expression 'DbSet<MenuItem>()
    .Where(m => Rules.IsCheap(m))' could not be translated. Either rewrite the query in a
      form that can be translated, or switch to client evaluation explicitly by inserting a
      call to 'AsEnumerable', 'AsAsyncEnumerable', 'ToList', or 'ToListAsync'. See
      https://go.microsoft.com/fwlink/?linkid=2101038 for more information.
```

It refuses, with an exception, when the query runs. The message says that the LINQ expression with `Rules.IsCheap` could not be translated. EF Core can translate properties, comparisons, and many known methods, like `Contains` and `ToLower`, but it can’t look inside your own method, so it can’t turn it into SQL. The message offers two ways out. Rewrite the query, here simply `m.PriceCents < 250`, which translates perfectly. Or switch to client evaluation: load all the rows, with `ToListAsync`, and then filter in C#. That works, but loads the whole table. Prefer the rewrite, almost always.

### LINQ, and the SQL it becomes

| LINQ | SQL |
| --- | --- |
| `Where(m => m.Category == c)` | `WHERE "Category" = @c` |
| `OrderBy(…).ThenBy(…)` | `ORDER BY …, …` |
| `Select(m => m.Name)` | `SELECT "Name"` |
| `Skip(5).Take(5)` | `LIMIT @p OFFSET @p` |
| `CountAsync` / `AnyAsync` / `SumAsync` | `COUNT(*)` / `EXISTS` / `SUM` |
| `Contains("t")` | `instr(…) > 0` (case-sensitive) |
| `GroupBy(t => t.Priority)` | `GROUP BY "Priority"` |
| `Include(o => o.Lines)` | `LEFT JOIN "OrderLines"` |

Here’s a summary of the translations you’ve seen in this chapter. Keep it nearby while you practise. `Where` becomes `WHERE`, with parameters for variables. `OrderBy` and `ThenBy` become `ORDER BY`, with commas. `Select`, a projection, chooses columns. `Skip` and `Take` become `OFFSET` and `LIMIT`. `Count`, `Any` and `Sum` become `COUNT`, `EXISTS` and `SUM`. `Contains` becomes `instr`, which is case-sensitive in SQLite. `GroupBy` becomes `GROUP BY`. You’ll use it in the practice. And `Include` becomes a `LEFT JOIN`, which you’ll meet in the case study.

If you can’t predict the SQL for a query, print it, with the log or `ToQueryString`. After a few weeks, you’ll predict it most of the time.

[Write it here and check it](practice.md#cafe-queries){ .btn }

### Filter in the database, or in C#?

| In the database: Where before ToListAsync | In C#, after loading: ToListAsync before Where |
| --- | --- |
| `db.MenuItems` | `(await db.MenuItems.ToListAsync())` |
| `.Where(m => m.PriceCents < 250)` | `.Where(m => Rules.IsCheap(m))` |
| `.ToListAsync()` | `.ToList()` |
| only matching rows travel | every row travels first |

Both give the same answer. The order of `ToListAsync` and `Where` decides where the work happens.

The untranslatable experiment raises an important question: where does the filtering happen? It depends on one thing: whether `Where` comes before, or after, `ToListAsync`. On the left, `Where` comes first. EF Core translates it, the database filters, and only the matching rows travel to your program. On the right, `ToListAsync` comes first. Every row is loaded into memory, and then ordinary LINQ filters the list, in C#. Now your own method works, because it’s just C#.

But on a table of a million rows, you’ve loaded a million rows to keep a few. Same answer, very different cost. So: filter, sort, count and page before `ToListAsync`, in the database, whenever you can. Do in C# only what the database can’t.

{{ask ch23-where}}

### Seeing the SQL without running it: ToQueryString

```text
$ dotnet run -- to-query-string
.param set @p 5

SELECT "o"."Id", "o"."Customer", "o"."OrderedOn"
FROM "Orders" AS "o"
WHERE "o"."Customer" = 'Ana'
ORDER BY "o"."OrderedOn" DESC
LIMIT @p
```

You can also ask EF Core for the SQL without running the query, with `ToQueryString`. Here: Ana’s orders, newest first, take five. The result starts with a line for sqlite3, `.param set`, which sets the parameter to 5, followed by the `SELECT` with a `LIMIT`. So you can paste it into sqlite3, and run it yourself, which is a great way to check a slow or surprising query.

### Experiment: sensitive

{{code 23/EfLab/Program.cs 244-254}}

You’ve noticed that the logs show parameters as question marks. Sometimes, while debugging, you want the values. This experiment creates a second context, with `sensitiveLogging` set to true, which, in the context class, calls `EnableSensitiveDataLogging`. Then a query with a variable, `limit`, set to 300: the names of the menu items costing more than that.

### Sensitive data logging shows the values

```text
$ dotnet run -- sensitive
SQL> SELECT "m"."Name"
     FROM "MenuItems" AS "m"
     WHERE "m"."PriceCents" > @limit
     parameters: [@limit='300']
Lemon tart
```

Now the parameter line says `@limit='300'`: the real value, instead of a question mark. And the result: lemon tart, the only item above 300 cents. That’s useful on your own computer. But think about what TaskFlow’s log would contain with it switched on: every title, every note, and later, in Chapter 25, users’ email addresses. Logs are often kept for weeks, and read by more people than the database. That’s why it’s off by default. If you use it, only in Development, and never commit it switched on for production.

### Experiment: single

{{code 23/EfLab/Program.cs 271-285}}

One more querying detail: the methods that return one object. There are several, and they behave differently when there are no matches, or several. Line 273: `FirstAsync`: the first drink. Line 277: `SingleAsync`: the only drink, though there are two. And line 283: `FirstOrDefaultAsync`, for soup, which doesn’t exist.

### First, Single, FirstOrDefault: what each one asks

```text
$ dotnet run -- single   # 1. FirstAsync
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Drink'
     LIMIT 1
     parameters: []
First drink: Tea
```

`FirstAsync` sent `LIMIT 1`. The first drink is tea.

`SingleAsync` sent `LIMIT 2`, because it has to check there isn’t a second one. There is, so it threw an exception.

```text
# 3. FirstOrDefaultAsync
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Category" = 'Soup'
     LIMIT 1
     parameters: []
FirstOrDefault for Soup: null
```

And `FirstOrDefaultAsync`, for soup: `LIMIT 1`, no row, so `null`, without an exception. So which should you use? `FirstOrDefault`, or `FindAsync`, when the thing might not exist, like a task id from the address: then you check for `null`, and return 404. `Single`, when more than one would mean your data is broken, and you’d want to know loudly. And plain `First`, only when you’re sure there’s at least one.
