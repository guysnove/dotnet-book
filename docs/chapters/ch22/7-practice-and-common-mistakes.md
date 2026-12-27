---
chapter: 22
lesson: 7
---

# Practice and common mistakes

## Independent practice {: data-t="6266" }

### Practice: Sunny Café’s database (cafe.sql)

{{code 22/Sql/cafe.sql 1-16}}

Now the independent practice: a database for Sunny Café, in the file `cafe.sql`. Three tables. Menu items, lines 3 to 8: a name that’s unique, a category from a list, and a price in cents, which must be more than zero. Why cents? Because whole numbers are exact. Decimal numbers stored as real are approximations, and adding many of them can give totals like 8.149999. Storing €2.20 as 220 cents avoids that completely.

{{code 22/Sql/cafe.sql 6-21}}

Orders, lines 10 to 14: who ordered, and when. And order lines, lines 16 to 21: one row per item in an order, with two foreign keys, to the order and to the menu item, and a quantity. `OrderLines` is the join table for a many-to-many relationship: an order has many items, and an item appears in many orders.

### Why prices are stored in cents

```text
sqlite> SELECT 0.1 + 0.2 = 0.3 AS IsEqual, (0.1 + 0.2) - 0.3 AS Difference;
+---------+----------------------+
| IsEqual |      Difference      |
+---------+----------------------+
| 0       | 5.55111512312578e-17 |
+---------+----------------------+
```

Here’s the reason for cents, proved. Is 0.1 plus 0.2 equal to 0.3? SQLite says zero: false. The difference is a tiny number, 5.5 times ten to the minus 17. That’s not a SQLite bug: it’s how computers store decimal numbers in binary, approximately. C#’s `double` does the same. For money, approximations are unacceptable, so we store whole cents, which are exact. In C#, you’d use the `decimal` type for money, as `UiLab`’s cake prices did in Chapter 20.

### Seven questions for the café (solutions in cafe_solutions.sql)

1. **Drinks** under 2.50, cheapest first
2. **How many items** there are in each category
3. **Everything Ana** has ordered
4. **The total** of each order
5. **The best seller** by quantity
6. **Items** that nobody has ordered yet
7. **Cakes go up by 10%,** rounded to whole cents: then check

Seven questions to answer in SQL. The solutions are in `cafe_solutions.sql`, and I ran every one. Try them yourself first. One and two: filtering and sorting, then grouping. Three and four: joins across all three tables, and a sum per order. Five and six: the best seller, and items never ordered, which needs a `LEFT JOIN`. And seven: an `UPDATE`, inside a transaction if you like, then a `SELECT` to check it.

[Write the seven answers here and check them](practice.md#cheap-drinks){ .btn }

### Exploring a database you didn’t create

```text
sqlite> .tables
MenuItems   OrderLines  Orders
sqlite> .schema OrderLines
CREATE TABLE OrderLines (
    Id          INTEGER PRIMARY KEY,
    OrderId     INTEGER NOT NULL REFERENCES Orders (Id),
    MenuItemId  INTEGER NOT NULL REFERENCES MenuItems (Id),
    Quantity    INTEGER NOT NULL CHECK (Quantity > 0)
);
```

When you open a database you didn’t design, like this one, start the way I showed at the beginning. `.tables` shows `MenuItems`, `OrderLines`, and `Orders`. Then `.schema` for each table. Order lines: an id, two references, one to orders and one to menu items, and a quantity that must be positive. From this alone, you can draw the diagram you’ll see in a moment, and know which joins make sense.

### Solution 1

```text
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

Solution one: drinks with a price under 250 cents, ordered by price. `printf`, with `%.2f`, formats the cents divided by a hundred as a price with two decimals: tea at 1.80, coffee at 2.20.

### Solution 2

```text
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

Solution two: group by category: two cakes, three drinks, one food.

### Solutions 3 and 4: joining three tables

```text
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

Solution three: orders, joined to order lines, joined to menu items, where the customer is Ana. Two joins in a row, each with its own `ON`. Ana ordered two coffees and a lemon tart on the sixth, and a coffee and two carrot cakes on the seventh.

```text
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

Solution four: the same joins, grouped by order, summing quantity times price. Ana’s first order: 8.15. Two coffees at 220 is 440, plus a lemon tart at 375: 8.15. Always check one result by hand, like this, to trust the rest.

### Solutions 5 and 6

```text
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

Solution five: sum the quantities per item, order by that sum, descending, and `LIMIT 1`. The best seller is coffee, with three sold.

```text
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

Solution six: items nobody has ordered. `LEFT JOIN` menu items to order lines, and keep the rows where the order line is NULL: the items with no match. The answer is the hot chocolate. This pattern, `LEFT JOIN` and `IS NULL`, is the standard way to find things that are missing.

### Solution 7: a careful price rise

```text
sqlite> UPDATE MenuItems
   ...> SET PriceCents = CAST(ROUND(PriceCents * 1.10) AS INTEGER)
   ...> WHERE Category = 'Cake';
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

Solution seven: an `UPDATE` that sets `PriceCents` to the price times 1.1, rounded, and turned back into an integer, where the category is cake. The `WHERE` clause matters: without it, every price would rise. The check: lemon tart from 375 to 413, because 412.5 cents rounds up, and carrot cake from 350 to 385.

### Insert or update: ON CONFLICT

```text
sqlite> INSERT INTO MenuItems (Name, Category, PriceCents) VALUES ('Tea', 'Drink', 190)
   ...> ON CONFLICT (Name) DO UPDATE SET PriceCents = excluded.PriceCents;
sqlite> SELECT Name, PriceCents FROM MenuItems WHERE Name = 'Tea';
+------+------------+
| Name | PriceCents |
+------+------------+
| Tea  | 190        |
+------+------------+
```

Two more tools for the café, beyond the exercises. First, insert or update, often called upsert. The café wants to set tea’s price to 190 whether or not tea is already on the menu. Insert tea, and `ON CONFLICT` on the name, which is unique, `DO UPDATE`: set the price to `excluded.PriceCents`, meaning the value we just tried to insert. Tea existed, so it was updated: 190. If it hadn’t existed, it would have been inserted.

One statement, instead of a `SELECT` followed by either an `INSERT` or an `UPDATE`. Not every database writes this the same way: it’s one of the dialect differences.

### Importing a spreadsheet: a real failure first

```text
sqlite> .import --csv --skip 1 menu_extra.csv MenuItems
menu_extra.csv:2: expected 4 columns but found 3 - filling the rest with NULL
menu_extra.csv:2: INSERT failed: datatype mismatch
menu_extra.csv:3: expected 4 columns but found 3 - filling the rest with NULL
menu_extra.csv:3: INSERT failed: datatype mismatch
menu_extra.csv:4: expected 4 columns but found 3 - filling the rest with NULL
menu_extra.csv:4: INSERT failed: datatype mismatch
```

Second: importing data from a CSV file, the format any spreadsheet can save. The café’s manager gave me `menu_extra.csv`: three new items, with a name, a category, and a price in cents. `.import`, with `--csv`, and `--skip 1` to skip the heading row, straight into `MenuItems`. It failed, for every row, because sqlite3 expected four columns but found three. The table has four columns, including the id, but the file has three. Sqlite3 filled the missing one with NULL, and NULL can’t go into the id. Nothing was imported. Reading the first error usually explains all the rest.

### Importing, the reliable way

```text
sqlite> .import --csv menu_extra.csv NewItems
```

The reliable way. First, import into a new table, `NewItems`. When the table doesn’t exist, `.import` creates it, using the heading row as column names.

```text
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

Then insert the three columns into `MenuItems`, from a `SELECT` over `NewItems`, converting the price to an integer, because CSV values arrive as text. Then drop the temporary table. And the check: flat white, banana bread, and soup of the day, with ids seven to nine, chosen by the database. Copying through a staging table like this is the standard way to bring outside data in, because you can check and fix it before it touches the real table.

### And exporting results to a file

```text
sqlite> .mode csv
sqlite> .headers on
sqlite> .output menu_export.csv
sqlite> SELECT Name, PriceCents FROM MenuItems ORDER BY Name;
sqlite> .output stdout
sqlite> .print Saved menu_export.csv
Saved menu_export.csv
```

And the other direction: `.mode csv`, `.output` and a file name, then a `SELECT`. The results go into the file instead of the screen. `.output stdout` sends output back to the screen.

```text
$ cat menu_export.csv
Name,PriceCents
"Banana bread",320
"Carrot cake",385
Coffee,220
"Flat white",260
"Hot chocolate",290
"Lemon tart",413
"Soup of the day",480
Tea,190
Toastie,550
```

Here’s the real file: a heading row, and one line per item, with quotes around names that contain spaces. Any spreadsheet can open it. Small tools like this are worth knowing: the people you work with often want data in a spreadsheet.

### Guided exercise 5: the café’s new menu

> Import `menu_extra.csv` through a staging table, raise one price with `ON CONFLICT`, and export the menu.
>
> Then check: 9 menu items, the new price, and a CSV file that opens in a spreadsheet.

One more guided exercise, putting the café tools together. In a copy of `cafe.db`, try the direct import first, and read the error. Then import through a staging table, as shown, and check that there are nine menu items. Then use `INSERT … ON CONFLICT … DO UPDATE` to change the price of the flat white. And export the whole menu, sorted by name, to a CSV file, and open it in a spreadsheet program. If the prices look wrong, remember they’re in cents.

[Change the price here and check it](practice.md#new-price){ .btn }

## Common mistakes {: data-t="6821" }

### Common mistakes, and how to spot them

| Mistake | What happens | Fix |
| --- | --- | --- |
| `WHERE Due = NULL` | no rows, no error | `WHERE Due IS NULL` |
| `UPDATE` or `DELETE` without `WHERE` | every row changes | `WHERE` first; `BEGIN … COMMIT` |
| Text without quotes: `= High` | “no such column: High” | `'High'` in single quotes |
| Pasting user text into SQL | SQL injection | parameters, always |
| Forgetting `PRAGMA foreign_keys = ON` | orphan rows are accepted (SQLite) | switch it on, for each connection |
| No `ORDER BY` | rows in no guaranteed order | `ORDER BY` whenever the order matters |
| Dates as `'DD/MM/YYYY'` | wrong sorting and comparing | `'YYYY-MM-DD'` |

Here are this chapter’s common mistakes. `= NULL`, which silently finds nothing. Use `IS NULL`. `UPDATE` or `DELETE` without `WHERE`: the case study. Text without quotes, which SQL reads as a column name. Pasting user text into SQL: injection. Use parameters. Forgetting that SQLite only checks foreign keys when you ask it to. Relying on the order of rows without `ORDER BY`. And storing dates in a format that doesn’t sort. Use year, month, day.

### Four myths about databases

| Myth | Reality |
| --- | --- |
| “The database will stop me from making mistakes” | only the rules you declare: `UPDATE` without `WHERE` is valid SQL |
| “Validating forms is enough” | the database should enforce rules too, because other code and tools write to it |
| “`SELECT *` is fine everywhere” | list the columns: less data, and code that survives new columns |
| “Escaping quotes prevents injection” | fragile; parameters are the reliable defence |

And four myths. “The database will stop me making mistakes.” Only the mistakes your rules describe. An `UPDATE` without `WHERE` is perfectly valid. “Validating forms is enough.” The database is shared by all your code, and by tools like sqlite3. Its own rules are the last line of defence. “`SELECT *` is fine everywhere.” In apps, list the columns you need. And “escaping quotes prevents injection.” Doubling quotes, or removing them, is easy to get wrong, and breaks real names. Parameters are the only reliable defence.

### Not in this chapter, but you’ll hear of them

- **Triggers:** SQL that runs automatically when rows change. Powerful, but it is easy to forget that they exist.
- **Stored procedures:** named SQL programs kept in the database (SQL Server and PostgreSQL, not SQLite).
- **Migrations:** versioned changes to a schema over time. That is Chapter 23, with EF Core.

Finally, three words you’ll meet, that this chapter deliberately left out. Triggers: SQL that runs automatically when rows change. Useful, but logic hidden in the database is easy to forget, so use them sparingly. Stored procedures: named programs written in SQL and kept in the database. Common with SQL Server and PostgreSQL. SQLite doesn’t have them. And migrations: a way to change a database’s design step by step as the app evolves, without losing data. That’s an important part of the next chapter.
