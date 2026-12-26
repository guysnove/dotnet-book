---
chapter: 22
lesson: 2
---

# Asking questions with SELECT

## Asking questions: SELECT {: data-t="1399" }

```sql
SELECT columns
FROM table
WHERE condition
ORDER BY column
LIMIT n;
```

> Only `SELECT` and `FROM` are required. The parts always come in this order.

Now, the most important statement in SQL: SELECT, which asks a question, and returns rows. Here’s its shape. Select which columns, from which table, where some condition is true, order by some column, and limit to a number of rows. Only select and from are required. The others are optional, but when you use them, they must come in this order. We’ll add them one at a time, with TaskFlow’s data.

### The order a SELECT is worked out in

{{picture 22-028-0 | Seven steps, in order: 1 FROM and JOIN, which rows exist. 2 WHERE, keep some rows. 3 GROUP BY, make groups. 4 HAVING, keep some groups. 5 SELECT, choose and calculate columns. 6 ORDER BY, sort. 7 LIMIT, keep the first ones.}}

One idea will make SQL much less mysterious. You write select first, but the database works out the answer in a different order. Here it is. First FROM, and any joins: which rows exist at all. Then WHERE: keep only the rows that match. Then GROUP BY makes groups, and HAVING keeps some of them. Only then SELECT: choose the columns, and calculate things like count. Then ORDER BY sorts, and LIMIT keeps the first few.

This explains several rules you’ll meet: why where can’t use count, because counting happens later, in having; and why order by can use a column alias from select, because sorting happens after select. When a query confuses you, read it in this order.

### Choosing columns

```text
sqlite> SELECT Title, Priority FROM Tasks;
+-----------------+----------+
|      Title      | Priority |
+-----------------+----------+
| Write report    | High     |
| Call supplier   | High     |
| Renew licence   | Medium   |
| Plan team lunch | Low      |
+-----------------+----------+
```

Instead of star, list the columns you want, separated by commas: select Title, Priority from Tasks. Only those two columns come back, in the order you listed. In real apps, listing the columns is better than star: you get only what you need, and your code doesn’t break if someone adds a column later.

### WHERE: only some rows

```text
sqlite> SELECT Id, Title FROM Tasks WHERE Priority = 'High';
+----+---------------+
| Id |     Title     |
+----+---------------+
| 1  | Write report  |
| 2  | Call supplier |
+----+---------------+
```

Where filters the rows. Select Id and Title from Tasks, where `Priority = 'High'`. Two rows: write report and call supplier. In SQL, equals is a single equals sign, not two, as in C#. And the text High is in single quotes.

### AND: both must be true

```text
sqlite> SELECT Id, Title, Due FROM Tasks WHERE Priority = 'High' AND Done = 0;
+----+---------------+------------+
| Id |     Title     |    Due     |
+----+---------------+------------+
| 1  | Write report  | 2026-11-05 |
| 2  | Call supplier | 2026-11-08 |
+----+---------------+------------+
```

And combines conditions: both must be true. `Priority = 'High'`, and `Done = 0`: the high-priority tasks still to do. Both are unfinished, so both appear.

### OR, and the shorter IN

```text
sqlite> SELECT Id, Title, Priority FROM Tasks WHERE Priority = 'High' OR Priority = 'Low';
+----+-----------------+----------+
| Id |      Title      | Priority |
+----+-----------------+----------+
| 1  | Write report    | High     |
| 2  | Call supplier   | High     |
| 4  | Plan team lunch | Low      |
+----+-----------------+----------+
```

Or means either condition is enough: priority High, or priority Low. Three rows: the two highs and the low.

```text
sqlite> SELECT Id, Title, Priority FROM Tasks WHERE Priority IN ('High', 'Low');
+----+-----------------+----------+
| Id |      Title      | Priority |
+----+-----------------+----------+
| 1  | Write report    | High     |
| 2  | Call supplier   | High     |
| 4  | Plan team lunch | Low      |
+----+-----------------+----------+
```

And the same question, shorter, with IN: priority in, then a list in brackets. Exactly the same three rows. When you’re comparing one column with several values, IN is easier to read.

### Comparison operators in SQL

| SQL | Means | In C# |
| --- | --- | --- |
| `=` | equal | `==` |
| `<>` (or `!=`) | not equal | `!=` |
| `<` `<=` `>` `>=` | less than, more than | the same |
| `BETWEEN a AND b` | from a to b, both included | `x >= a && x <= b` |
| `IN (…)` | equal to one in the list | `list.Contains(x)` |
| `LIKE '%text%'` | contains the text | `s.Contains(…)`, ignoring case |
| `IS NULL`, `IS NOT NULL` | has no value, has one | `x == null`, `x != null` |

Here are SQL’s comparison operators, next to their C# equivalents, which you already know. A single equals sign means equal. Not equal is less than, greater than, or the C# style exclamation mark equals, which SQLite also accepts. Less than and greater than work as you’d expect, for numbers, for text in alphabetical order, and for our dates. Between a and b includes both ends. In and like, you’ve seen. And is null, and is not null, for missing values, never equals.

### DISTINCT, BETWEEN and <>

```text
sqlite> SELECT DISTINCT Priority FROM Tasks;
+----------+
| Priority |
+----------+
| High     |
| Medium   |
| Low      |
+----------+
```

Three of them, for real. Select distinct Priority removes duplicate rows from the result: each priority once, even though High appears twice in the table.

```text
sqlite> SELECT Title, Priority FROM Tasks WHERE Priority <> 'High';
+-----------------+----------+
|      Title      | Priority |
+-----------------+----------+
| Renew licence   | Medium   |
| Plan team lunch | Low      |
+-----------------+----------+
```

Between the seventh and the tenth of November: call supplier, due on the eighth.

And priority not equal to High: the medium and low tasks. Notice that SQL’s not equal is written with less than and greater than, which can look odd at first.

### The NULL trap

```text
sqlite> SELECT Id, Title FROM Tasks WHERE Due = NULL;
(no rows)
sqlite> SELECT Id, Title FROM Tasks WHERE Due IS NULL;
+----+-----------------+
| Id |      Title      |
+----+-----------------+
| 4  | Plan team lunch |
+----+-----------------+
```

Now a trap that catches almost everyone. Which tasks have no due date? It seems natural to write: where `Due = NULL`. I ran it. No rows at all, and no error. Plan team lunch has no due date, so why didn’t it appear? Because NULL means unknown, and in SQL, comparing anything with unknown gives unknown, which isn’t true. Even `NULL = NULL` isn’t true. The correct test is a special phrase: IS NULL, or IS NOT NULL for the opposite. With where Due is null, plan team lunch appears. Remember: never `= NULL`, always `IS NULL`.

### NULL spreads, and how to replace it

```text
sqlite> SELECT 2 + NULL AS Sum, NULL = NULL AS Equal, NULL IS NULL AS IsItNull;
+-----+-------+----------+
| Sum | Equal | IsItNull |
+-----+-------+----------+
|     |       | 1        |
+-----+-------+----------+
```

Three more facts about NULL, from real queries. Two plus NULL is NULL: if a value is unknown, any sum with it is unknown. `NULL = NULL` is NULL too, which is why `= NULL` never finds anything. Only is null gives a real answer: one, meaning true.

```text
sqlite> SELECT Title, COALESCE(Due, 'no date') AS Due FROM Tasks;
+-----------------+------------+
|      Title      |    Due     |
+-----------------+------------+
| Write report    | 2026-11-05 |
| Call supplier   | 2026-11-08 |
| Renew licence   | 2026-11-12 |
| Plan team lunch | no date    |
+-----------------+------------+
```

Coalesce replaces NULL with something else: coalesce of Due, and the text no date. Plan team lunch now shows no date. Coalesce returns the first value in its list that isn’t NULL, which is handy for displays.

```text
sqlite> SELECT COUNT(*) AS AllRows, COUNT(Due) AS WithDate,
   ...>        COUNT(ProjectId) AS InAProject
   ...> FROM Tasks;
+---------+----------+------------+
| AllRows | WithDate | InAProject |
+---------+----------+------------+
| 4       | 3        | 4          |
+---------+----------+------------+
```

And counting. `COUNT(*)` counts rows: four. But count of a column counts only the rows where that column isn’t NULL: three tasks have a date. And four have a project, in this copy. So `COUNT(*)` and count of a column can give different answers, and both are useful.

{{ask ch22-null}}

### LIKE: searching inside text

```text
sqlite> SELECT Id, Title FROM Tasks WHERE Title LIKE '%re%';
+----+---------------+
| Id |     Title     |
+----+---------------+
| 1  | Write report  |
| 3  | Renew licence |
+----+---------------+
```

Like compares text with a pattern. The percent sign means any number of characters, including none. So, title like, percent, re, percent, means: titles that contain re anywhere. Write report contains re twice, and renew licence starts with it, because in SQLite, like ignores the difference between capital and small letters, for English letters. A search box in TaskFlow could use exactly this.

### Calculating new columns

```text
sqlite> SELECT upper(Title) AS Loud, length(Title) AS Letters,
   ...>        Priority || ' priority' AS Label
   ...> FROM Tasks;
+-----------------+---------+-----------------+
|      Loud       | Letters |      Label      |
+-----------------+---------+-----------------+
| WRITE REPORT    | 12      | High priority   |
| CALL SUPPLIER   | 13      | High priority   |
| RENEW LICENCE   | 13      | Medium priority |
| PLAN TEAM LUNCH | 15      | Low priority    |
+-----------------+---------+-----------------+
```

A select can also calculate new columns. Upper of Title gives the title in capitals. Length counts its characters. And two vertical bars join texts together: Priority, joined with the word priority. In C#, you’d use plus, but in SQL, plus is only for numbers. Calculated columns don’t change the table. They only exist in the result. Usually, formatting like this belongs in your C# code or your views, but it’s useful in reports, and when exploring data.

### Comparing dates stored as text

```text
sqlite> SELECT Id, Title, Due FROM Tasks WHERE Due < '2026-11-07';
+----+--------------+------------+
| Id |    Title     |    Due     |
+----+--------------+------------+
| 1  | Write report | 2026-11-05 |
+----+--------------+------------+
```

Because the dates are stored as year, month, day, comparing the text compares the dates. Due less than 2026 11 07: only write report, due on the fifth. This works only because of that format. If dates were stored as day, month, year, the twelfth of January would sort before the fifth of November, which is why that format matters so much.

## Sorting and limiting {: data-t="1871" }

### ORDER BY

```text
sqlite> SELECT Title, Due FROM Tasks ORDER BY Due;
+-----------------+------------+
|      Title      |    Due     |
+-----------------+------------+
| Plan team lunch |            |
| Write report    | 2026-11-05 |
| Call supplier   | 2026-11-08 |
| Renew licence   | 2026-11-12 |
+-----------------+------------+
```

Without order by, a database may return rows in any order it likes. If the order matters, and on a web page it always does, say so. Order by Due: earliest first. But look at the first row: plan team lunch, with no date, comes first. In SQLite, NULL sorts before every value.

```text
sqlite> SELECT Title, Due FROM Tasks ORDER BY Due DESC;
+-----------------+------------+
|      Title      |    Due     |
+-----------------+------------+
| Renew licence   | 2026-11-12 |
| Call supplier   | 2026-11-08 |
| Write report    | 2026-11-05 |
| Plan team lunch |            |
+-----------------+------------+
```

Add DESC, for descending, and the order reverses: latest date first, and the NULL goes to the end. The opposite of DESC is ASC, ascending, which is the default, so you rarely write it.

### Dates first, ’no date’ last

```text
sqlite> SELECT Title, Due FROM Tasks ORDER BY Due IS NULL, Due;
+-----------------+------------+
|      Title      |    Due     |
+-----------------+------------+
| Write report    | 2026-11-05 |
| Call supplier   | 2026-11-08 |
| Renew licence   | 2026-11-12 |
| Plan team lunch |            |
+-----------------+------------+
```

TaskFlow’s list wants earliest dates first, and tasks without a date at the end. Here’s one way: order by Due IS NULL, comma, Due. Due is null is zero for tasks with a date, and one for tasks without, so it sorts the dated tasks first. Then, among those, by the date itself. It’s the same idea as the repository’s C# code, which used `DateOnly.MaxValue` for missing dates.

### LIMIT: only the first few

```text
sqlite> SELECT Title, Due FROM Tasks ORDER BY Due IS NULL, Due LIMIT 2;
+---------------+------------+
|     Title     |    Due     |
+---------------+------------+
| Write report  | 2026-11-05 |
| Call supplier | 2026-11-08 |
+---------------+------------+
```

And limit two keeps only the first two rows of the result: the two tasks due soonest. Limit is almost always used with order by, because the first two of an unordered result could be any two. On a site with thousands of rows, limit is how you show one page at a time.

## Counting and grouping {: data-t="1966" }

### COUNT and SUM

```text
sqlite> SELECT COUNT(*) AS Tasks, SUM(Done) AS Finished FROM Tasks;
+-------+----------+
| Tasks | Finished |
+-------+----------+
| 4     | 0        |
+-------+----------+
```

SQL can also calculate. `COUNT(*)` counts the rows: four tasks. Sum of Done adds up the Done column: zero, because no task is finished yet. Since done is zero or one, its sum is the number of finished tasks, which is a neat trick. As gives a result column a name, called an alias. Without it, the column would be called count, opening bracket, star, close bracket. Other functions like these are AVG for the average, and MIN and MAX for the smallest and largest values. Functions like these, which turn many rows into one value, are called aggregate functions.

### MIN, MAX and AVG, on the café’s menu

```text
sqlite> SELECT Category, MIN(PriceCents) AS Cheapest,
   ...>        MAX(PriceCents) AS Dearest, AVG(PriceCents) AS Average
   ...> FROM MenuItems
   ...> GROUP BY Category;
+----------+----------+---------+---------+
| Category | Cheapest | Dearest | Average |
+----------+----------+---------+---------+
| Cake     | 350      | 375     | 362.5   |
| Drink    | 180      | 290     | 230.0   |
| Food     | 550      | 550     | 550.0   |
+----------+----------+---------+---------+
```

Here are the other aggregate functions, on the café’s menu from the practice exercises, with prices in cents. Per category: min, the cheapest; max, the dearest; and avg, the average. Cakes cost between 350 and 375 with an average of 362 and a half. Notice the average is a decimal number, even though the prices are whole numbers. That’s fine for an average. For storing money, whole cents are safer, as the practice explains.

### GROUP BY: one result per group

```text
sqlite> SELECT Priority, COUNT(*) AS Tasks FROM Tasks GROUP BY Priority;
+----------+-------+
| Priority | Tasks |
+----------+-------+
| High     | 2     |
| Low      | 1     |
| Medium   | 1     |
+----------+-------+
```

Group by splits the rows into groups, and calculates once per group. Select Priority, and `COUNT(*)`, from Tasks, group by Priority. One row per priority: two high, one low, one medium. It’s the SQL version of the count per priority you built in Chapter 20’s practice, and how a café would count sales per item.

```text
sqlite> SELECT Priority, COUNT(*) AS Tasks FROM Tasks GROUP BY Priority HAVING COUNT(*) > 1;
+----------+-------+
| Priority | Tasks |
+----------+-------+
| High     | 2     |
+----------+-------+
```

And having filters the groups, after they’re counted: having `COUNT(*)` greater than one keeps only the priorities with more than one task. Where filters rows before grouping. Having filters groups after. That’s the whole difference.

### CASE: sorting by priority, properly

```text
sqlite> SELECT Title, Priority FROM Tasks
   ...> ORDER BY CASE Priority WHEN 'High' THEN 0 WHEN 'Medium' THEN 1 ELSE 2 END, Title;
+-----------------+----------+
|      Title      | Priority |
+-----------------+----------+
| Call supplier   | High     |
| Write report    | High     |
| Renew licence   | Medium   |
| Plan team lunch | Low      |
+-----------------+----------+
```

A problem you met in TaskFlow’s controller: sorting by priority alphabetically gives High, Low, Medium, which is wrong. In C#, we used a method called priority rank. SQL has CASE, which works like a switch expression: when High then zero, when Medium then one, else two. So the order is high, then medium, then low, and within each priority, by title, because of the second sort column after the comma. The database can do the same work as our C#, which matters when there are thousands of tasks, and you only want the first page.

### A view: a saved question

```text
sqlite> CREATE VIEW OpenTasks AS
   ...>     SELECT Id, Title, Priority, Due FROM Tasks WHERE Done = 0;
sqlite> SELECT * FROM OpenTasks ORDER BY Due IS NULL, Due;
+----+-----------------+----------+------------+
| Id |      Title      | Priority |    Due     |
+----+-----------------+----------+------------+
| 1  | Write report    | High     | 2026-11-05 |
| 2  | Call supplier   | High     | 2026-11-08 |
| 3  | Renew licence   | Medium   | 2026-11-12 |
| 4  | Plan team lunch | Low      |            |
+----+-----------------+----------+------------+
```

If you ask the same question often, you can save it as a view. Create view `OpenTasks`, as, and a select: the tasks not done yet. A view stores the question, not the answer. Then you use it like a table: `SELECT *` from `OpenTasks`, ordered by date. Every time, it runs the saved question against the current data, so it’s always up to date. Views are handy for reports. In TaskFlow, the repository plays a similar role, in C#.

### A question inside a question: subqueries

```text
sqlite> SELECT Title FROM Tasks
   ...> WHERE ProjectId IN (SELECT Id FROM Projects WHERE Name LIKE '%report%');
+--------------+
|    Title     |
+--------------+
| Write report |
+--------------+
```

A select can contain another select, in brackets, called a subquery. Here: the titles of the tasks whose ProjectId is in the list of ids of projects whose name contains report. The inner select runs first, and finds the quarterly report’s id. The outer one uses it. The same answer could come from a join. Many questions can be asked in more than one way in SQL. Choose the one that’s easiest to read. The database is usually clever enough to run either efficiently.

### TaskFlow’s overdue rule, in SQL

```text
sqlite> SELECT Id, Title, Due FROM Tasks WHERE Done = 0 AND Due < '2026-11-07';
+----+--------------+------------+
| Id |    Title     |    Due     |
+----+--------------+------------+
| 1  | Write report | 2026-11-05 |
+----+--------------+------------+
```

And here’s TaskFlow’s overdue rule, from the is overdue method, written in SQL: not done, so `Done = 0`, and due before today. In real code, today’s date would be a parameter, provided by the time provider from Chapter 21. Write report is overdue, as the badge has said all along. Notice what isn’t needed: a separate check that Due is not null. A NULL due date compared with any date gives unknown, which isn’t true, so tasks without a date are left out automatically. The NULL rule that trapped us earlier is helping us here.

## Questions from the team {: data-t="2272" }

> Four real questions about TaskFlow’s data, answered in SQL.
>
> On a fresh copy (`questions.db`), with Write report marked done.

Let’s practise the way you’ll use SQL at work: someone asks a question about the data, and you turn it into a query. Here are four questions a team might ask about TaskFlow. I ran them on a fresh copy of the database, with projects, after marking write report as done. Try to write each query yourself before I show it.

### 1. What’s due in the next seven days?

```text
sqlite> SELECT Title, Due FROM Tasks
   ...> WHERE Done = 0 AND Due BETWEEN '2026-11-07' AND date('2026-11-07', '+7 days')
   ...> ORDER BY Due;
+---------------+------------+
|     Title     |    Due     |
+---------------+------------+
| Call supplier | 2026-11-08 |
| Renew licence | 2026-11-12 |
+---------------+------------+
```

Question one: what’s due in the next seven days, that isn’t done? `Done = 0`, and due between today and today plus seven days. The date function adds the days for us. The answer: call supplier, tomorrow, and renew licence, on the twelfth. In the app, today would be a parameter from the time provider, instead of a fixed date. Fixed dates are fine for checking a query by hand.

### 2. What percentage of tasks is done?

```text
sqlite> SELECT ROUND(100.0 * SUM(Done) / COUNT(*), 1) AS PercentDone FROM Tasks;
+-------------+
| PercentDone |
+-------------+
| 25.0        |
+-------------+
```

Question two: what percentage of tasks is done? A hundred point zero, times the sum of done, divided by the count, rounded to one decimal place. One task out of four: 25%.

```text
sqlite> SELECT 1 / 3 AS WholeNumbers, 1.0 / 3 AS WithDecimals;
+--------------+-------------------+
| WholeNumbers |   WithDecimals    |
+--------------+-------------------+
| 0            | 0.333333333333333 |
+--------------+-------------------+
```

Why 100 point zero, and not 100? Because of a trap you met in C# in Chapter 6: dividing whole numbers gives a whole number. One divided by three, in SQLite: zero. 1.0 divided by three: zero point 333. Writing one value with a decimal point makes the whole calculation decimal.

### 3. Which unfinished task is the oldest?

```text
sqlite> SELECT Title, Due FROM Tasks
   ...> WHERE Done = 0 AND Due IS NOT NULL
   ...> ORDER BY Due
   ...> LIMIT 1;
+---------------+------------+
|     Title     |    Due     |
+---------------+------------+
| Call supplier | 2026-11-08 |
+---------------+------------+
```

Question three: which unfinished task has the earliest due date? Not done, has a due date, ordered by due, limit one. Call supplier. Without is not null, would plan team lunch, with no date, have come first? Yes: you saw earlier that NULL sorts first in SQLite. Each part of the query has a reason.

### 4. Which projects are finished?

```text
sqlite> SELECT p.Name AS Project
   ...> FROM Projects AS p
   ...> LEFT JOIN Tasks AS t ON t.ProjectId = p.Id
   ...> GROUP BY p.Id
   ...> HAVING SUM(CASE WHEN t.Done = 0 THEN 1 ELSE 0 END) = 0;
+------------------+
|     Project      |
+------------------+
| Quarterly report |
+------------------+
```

Question four, the hardest: which projects have no unfinished tasks? Projects, left join tasks, grouped by project. Then having: the number of unfinished tasks in the group must be zero. Sum of case, when done is zero then one, else zero, counts the unfinished ones. The answer: the quarterly report, whose only task, write report, is done. Reading a query like this from the inside out, as the flow from earlier showed, makes it manageable: first the rows, then the groups, then the condition on each group.

## Mistakes and their messages {: data-t="2445" }

### Three real error messages, and what they mean

| You typed | sqlite3 said |
| --- | --- |
| `SELECT Tittle FROM Tasks;` | Parse error near line 1: no such column: Tittle |
| `SELECT * FROM Task;` | Parse error near line 1: no such table: Task |
| `… WHERE Priority = High;` | Parse error near line 1: no such column: High |

Before you practise, three real mistakes, and their messages, so you’ll recognise them. A typo in a column name: no such column, Tittle. In the real output, sqlite3 even draws an arrow under the mistake. A typo in the table name, Task without an s: no such table. And a surprising one. Forgetting the quotes around High gives: no such column, High. Without quotes, SQL thinks High is the name of a column. So when you see no such column, and the name is actually a value you meant, you’ve forgotten the quotes.

### Spot the problem

Three quick puzzles, using what you’ve seen.

{{ask ch22-spot}}

[Repair the second one here and check it](practice.md#repair-queries){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s the first: the three most urgent unfinished tasks. It runs without an error. But the first row is a task with no due date. Why? Because NULL sorts first in SQLite. The fix: order by Due is null, then Due, or add where Due is not null, depending on whether undated tasks should appear at all.

Second: the priorities with more than one task, written with where `COUNT(*)` greater than one. What’s wrong? Remember the order: where runs before group by, so there’s nothing to count yet. Conditions on groups go in having, after group by. When I ran it, SQLite refused, with: misuse of aggregate, COUNT.

And third: double quotes around the text. What’s the problem? In standard SQL, double quotes are for names, like column names, and single quotes are for text. SQLite is forgiving here: I tried it, and sqlite3 3.45.1 accepted it, and found write report, because when no column has that name, it treats the double-quoted text as a value, for compatibility with old code. Other databases, and some SQLite settings, give an error instead. Use single quotes for text, always, and your SQL works everywhere.

</details>

## Guided exercise 1 {: data-t="2609" }

### Guided exercise 1: TaskFlow’s table, and your first questions

- High-priority tasks
- Tasks with no due date
- Titles containing “en”
- The two tasks due soonest
- The number of tasks per priority
- The overdue tasks

Guided exercise one. In the Sql folder, start sqlite3 `taskflow.db`, type `.headers` on, and `.mode` table, then `.read` `01_schema.sql`, and `.read` `02_seed.sql`. Check with `.tables`, and `SELECT *`. Then write a query for each question: the high-priority tasks; the tasks with no due date, using is null; titles that contain en; the two tasks due soonest, with dates first; the number of tasks per priority; and the overdue tasks, using today’s date. Compare your results with the ones in this chapter. If you get a different number of rows, read your where clause aloud: it usually reveals the mistake.

[Write the six queries here and check them](practice.md#high-tasks){ .btn }

### Recap: tables and questions

- `CREATE TABLE`: columns, types, `NOT NULL`, `DEFAULT`, `CHECK`; `INTEGER PRIMARY KEY` numbers the rows
- `SELECT columns FROM table WHERE … ORDER BY … LIMIT …`
- Text in single quotes; dates as `'YYYY-MM-DD'`
- `IS NULL`, never `= NULL`; `COALESCE` for a replacement
- `COUNT`, `SUM`, `MIN`, `MAX`, `AVG`; `GROUP BY` and `HAVING`; `CASE`

A quick recap of the first half. Create table describes the columns and their rules, and an integer primary key numbers the rows for you. Select asks questions, in a fixed order of parts. Text goes in single quotes, and dates as year, month, day. NULL needs is null. And aggregates, grouping, and case let the database do calculations for you.

### Guided exercise 1, checked: titles containing ’en’

```text
sqlite> SELECT Id, Title FROM Tasks WHERE Title LIKE '%en%';
+----+---------------+
| Id |     Title     |
+----+---------------+
| 3  | Renew licence |
+----+---------------+
```

Let’s check one exercise answer together, the one people most often get wrong. Titles containing en: like, percent, en, percent. One task: renew licence, which contains en twice, in renew and in licence. If you got more rows, check for a missing percent sign or a typo. And the others are scenes you’ve already seen: high priority, two rows; no due date, one row, with is null; the soonest two, with dates first; the count per priority; and the overdue task, write report. If yours match, you’re ready for the next part.

### Writing SQL that others can read

| Habit | Example |
| --- | --- |
| keywords in capitals, names as designed | `SELECT Title FROM Tasks` |
| one clause per line in longer queries | `SELECT …`, then `FROM …`, `WHERE …` and `ORDER BY …` |
| list the columns you need | `SELECT Id, Title, Due` (not `*`) |
| meaningful aliases | `FROM Tasks AS t JOIN Projects AS p` |
| a comment for anything clever | `-- NULL dates last` |

SQL is read far more often than it’s written, so a few habits make a big difference. Keywords in capitals, and names written exactly as in the schema. In longer queries, one clause per line, as in the café solutions. List the columns you need. Use short but meaningful aliases. And add a comment, with two dashes, for anything clever, like the trick that puts NULL dates last. Your future self will thank you.

## Try your own questions

This is a real SQLite database with TaskFlow’s tasks. Change the query and run it.

{{sqlbox}}
