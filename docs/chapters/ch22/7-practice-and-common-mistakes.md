---
chapter: 22
lesson: 7
---

# Practice and common mistakes

## Independent practice {: data-t="6266" }

### Practice: Sunny Café’s database (cafe.sql)

{{code 22/Sql/cafe.sql 1-16}}

Now the independent practice: a database for Sunny Café, in the file `cafe.sql`. Three tables. Menu items, lines 3 to 8: a name that’s unique, a category from a list, and a price in cents, which must be more than zero. Why cents? Because whole numbers are exact. Decimal numbers stored as real are approximations, and adding many of them can give totals like eight point 149999. Storing two euros 20 as 220 cents avoids that completely.

{{code 22/Sql/cafe.sql 6-21}}

Orders, lines 10 to 14: who ordered, and when. And order lines, lines 16 to 21: one row per item in an order, with two foreign keys, to the order and to the menu item, and a quantity. `OrderLines` is the join table for a many-to-many relationship: an order has many items, and an item appears in many orders.

### Why prices are stored in cents

{{picture 22-167-0 | Why prices are stored in cents. Real output sqlite3 3.45.1; $ # sqlite3 cafe2.db; sqlite> SELECT 0.1 + 0.2 = 0.3 AS IsEqual, (0.1 + 0.2) - 0.3 AS Difference; +------------+-------------+----------+; IsEqual Difference; +------------+-------------+----------+; 0 5.55111512312578e-17; +------------+-------------+----------+}}

Here’s the reason for cents, proved. Is 0.1 plus 0.2 equal to 0.3? SQLite says zero: false. The difference is a tiny number, 5.5 times ten to the minus 17. That’s not a SQLite bug: it’s how computers store decimal numbers in binary, approximately. C#’s double does the same. For money, approximations are unacceptable, so we store whole cents, which are exact. In C#, you’d use the decimal type for money, as UI Lab’s cake prices did in Chapter 20.

### Seven questions for the café (solutions in cafe_solutions.sq})

{{picture 22-168-0 | Seven questions for the café (solutions in cafe_solutions.sq}). 1-2; Drinks under 2.50, cheapest first - how many items in each category; The best seller - items nobody has ordered yet; 3-4; Everything Ana has ordered - the total of each order; Cakes go up by 10%, rounded to whole cents: then check}}

Seven questions to answer in SQL. The solutions are in `cafe_solutions.sql`, and I ran every one. Try them yourself first. One and two: filtering and sorting, then grouping. Three and four: joins across all three tables, and a sum per order. Five and six: the best seller, and items never ordered, which needs a left join. And seven: an update, inside a transaction if you like, then a select to check it.

### Exploring a database you didn’t create

{{picture 22-169-0 | Exploring a database you didn’t create. Real output - sqlite3 cafe.db; $ # sqlite3 cafe.db; sqlite> .tables; MenuItems OrderLines Orders; $ # sqlite3 cafe.db; sqlite> .schema OrderLines; CREATE TABLE OrderLines (; Id INTEGER PRIMARY KEY, OrderId INTEGER NOT NULL REFERENCES Orders (Id), MenuItemId INTEGER NOT NULL REFERENCES MenuItems (Id), Quantity INTEGER NOT NULL CHECK (Quantity > 0)}}

When you open a database you didn’t design, like this one, start the way I showed at the beginning. `.tables`: `MenuItems`, `OrderLines`, orders. Then `.schema` for each table. Order lines: an id, two references, one to orders and one to menu items, and a quantity that must be positive. From this alone, you can draw the diagram you’ll see in a moment, and know which joins make sense.

### Solutions land 2

{{picture 22-170-0 | Solutions land 2. Text in a terminal window. The text of the lesson describes it.}}

Solution one: drinks with a price under 250 cents, ordered by price. Printf, with percent dot two f, formats the cents divided by a hundred as a price with two decimals: tea at 1.80 coffee at 220.

### Solutions 1 and 2

{{picture 22-171-0 | Solutions 1 and 2. Text in a terminal window. The text of the lesson describes it.}}

Solution two: group by category: two cakes, three drinks, one food.

### Solutions 3 and 4: joining three tables

{{picture 22-172-0 | Solutions 3 and 4: joining three tables. Text in a terminal window. The text of the lesson describes it.}}

Solution three: orders, joined to order lines, joined to menu items, where the customer is Ana. Two joins in a row, each with its own on. Ana ordered two coffees and a lemon tart on the sixth, and a coffee and two carrot cakes on the seventh.

{{picture 22-173-0 | Solutions 3 and 4: joining three tables. Text in a terminal window. The text of the lesson describes it.}}

Solution four: the same joins, grouped by order, summing quantity times price. Ana’s first order: 8.15. Two coffees at 220 is 440, plus a lemon tart at 375: 8.15. Always check one result by hand, like this, to trust the rest.

### Solutions 5 and 6

{{picture 22-174-0 | Solutions 5 and 6. Text in a terminal window. The text of the lesson describes it.}}

Solution five: sum the quantities per item, order by that sum, descending, and limit one. The best seller is coffee, with three sold.

{{picture 22-175-0 | Solutions 5 and 6. Text in a terminal window. The text of the lesson describes it.}}

Solution six: items nobody has ordered. Left join menu items to order lines, and keep the rows where the order line is NULL: the items with no match. Hot chocolate. This pattern, left join and is null, is the standard way to find things that are missing.

### Solution 7: a careful price rise

{{picture 22-176-0 | Solution 7: a careful price rise. Real output - sqlite3 3.45.1- cafe.db; $ #7; sqlite> UPDATE MenuItems; ...> SET PriceCents = CAST(ROUND(PriceCents * 1.10) AS INTEGER); ...> WHERE Category = 'Cake'; sqlite> SELECT Name, printf('%.2f', PriceCents / 100.0) AS Price; ...> FROM MenuItems; ...> WHERE Category = 'Cake'; +-------------+-------+; Name Price; +-------------+-------+; Lemon tart 4.13; Carrot cake 3.85; +-------------+-------+}}

Solution seven: update menu items, set price cents to the price times 1.1, rounded, and cast back to an integer, where the category is cake. The where clause matters: without it, every price would rise. The check: lemon tart from 375 to 4.13 because 412.5 cents rounds up, and carrot cake from 350 to 385.

### Insert or update: ON CONFLICT

{{picture 22-177-0 | Insert or update: ON CONFLICT. Real output - sqlite3 cafe.db; $ # sqlite3 cafe.db; sqlite> INSERT INTO MenuItems (Name, Category, PriceCents) VALUES ('Tea', 'Drink', 190); ...> ON CONFLICT (Name) DO UPDATE SET PriceCents = excluded.PriceCents; sqlite> SELECT Name, PriceCents FROM MenuItems WHERE Name = 'Tea'; +------+------------+; Name PriceCents; +------+------------+; Tea 190; +------+------------+}}

Two more tools for the café, beyond the exercises. First, insert or update, often called upsert. The café wants to set tea’s price to 190 whether or not tea is already on the menu. Insert tea, and on conflict on the name, which is unique, do update: set the price to `excluded.PriceCents`, meaning the value we just tried to insert. Tea existed, so it was updated: 190. If it hadn’t existed, it would have been inserted.

One statement, instead of a select followed by either an insert or an update. Not every database writes this the same way: it’s one of the dialect differences.

### Importing a spreadsheet: a real failure first

{{picture 22-178-0 | Importing a spreadsheet: a real failure first. Real output - sqlite3 3.45.1 - cafe.db, menu_extra.csv (3 new items); $ # sqlite3 cafe.db; Sqlite> .import --csv --skip 1 menu_extra.csv MenuItems; menu_extra.csv:2: expected 4 columns but found 3 - filling the rest with NULL; menu_extra.csv:2: INSERT failed: datatype mismatch; menu_extra.csv:3: expected 4 columns but found 3 - filling the rest with NULL; menu_extra.csv:3: INSERT failed: datatype mismatch; menu_extra.csv:4: expected 4 columns but found 3 - filling the rest with NULL … The picture shows more.}}

Second: importing data from a CSV file, the format any spreadsheet can save. The café’s manager gave me menu extra dot csv: three new items, with a name, a category, and a price in cents. `.import`, with `--csv`, and skip one to skip the heading row, straight into menu items. It failed, for every row: expected four columns but found three, then insert failed, datatype mismatch. The table has four columns, including the id, but the file has three. Sqlite3 filled the missing one with NULL, and NULL can’t go into the id. Nothing was imported. Reading the first error usually explains all the rest.

### Importing, the reliable way

{{picture 22-179-0 | Importing, the reliable way. Real output sqlite3 3.45.1; $ # sqlite3 cafe.db; sqlite> .import --csv menu_extra.csv NewItems}}

The reliable way. First, import into a new table, `NewItems`. When the table doesn’t exist, `.import` creates it, using the heading row as column names.

{{picture 22-180-0 | Importing, the reliable way. Text in a terminal window. The text of the lesson describes it.}}

Then insert into menu items, the three columns, from a select over new items, converting the price to an integer, because CSV values arrive as text. Then drop the temporary table. And the check: flat white, banana bread, and soup of the day, with ids seven to nine, chosen by the database. Copying through a staging table like this is the standard way to bring outside data in, because you can check and fix it before it touches the real table.

### And exporting results to a file

{{picture 22-181-0 | And exporting results to a file. Real output - sqlite3 3.45.1 - cafe.db > menu_export.csv; $ # sqlite3 cafe.db; sqlite> .mode csv; sqlite> .headers on; sqlite> .output menu_export.csv; sqlite> SELECT Name, PriceCents FROM MenuItems WHERE Name = 'Tea'; sqlite> .output stdout; sqlite> .print Saved menu_export.csv; Saved menu_export.csv}}

And the other direction: `.mode` csv, `.output` and a file name, then a select. The results go into the file instead of the screen. `.output` stdout sends output back to the screen.

{{picture 22-182-0 | And exporting results to a file. Real output - sqlite3 3.45.1 - cafe.db > menu_export.csv; $ cat menu_export.csv; Name PriceCents; "Banana bread"; "Carrot cake",385; Coffee, 220; "Flat white"; "Hot chocolate", 290; "Lemon tart" ,413; "Soup of the day",480; Tea, Toastie, 550}}

Here’s the real file: a heading row, and one line per item, with quotes around names that contain spaces. Any spreadsheet can open it. Small tools like this are worth knowing: the people you work with often want data in a spreadsheet.

### Guided exercise 5: the café’s new menu

{{picture 22-183-0 | Guided exercise 5: the café’s new menu. Import menu_extra.csv through a staging table, raise one price with ON CONFLICT, and export the menu; Then check: 9 menu items, the new price, and a CSV file that opens in a spreadsheet.}}

One more guided exercise, putting the café tools together. In a copy of `cafe.db`, try the direct import first, and read the error. Then import through a staging table, as shown, and check that there are nine menu items. Then use insert, on conflict, do update, to change the price of the flat white. And export the whole menu, sorted by name, to a CSV file, and open it in a spreadsheet program. If the prices look wrong, remember they’re in cents.

## Common mistakes {: data-t="6821" }

### Common mistakes, and how to spot them

{{picture 22-184-0 | Common mistakes, and how to spot them. Mistake; WHERE Due = NULL; UPDATE DELETE without WHERE Text without quotes: = High Pasting user text into SQL Forgetting PRAGMA foreign_keys = ON No ORDER BY; Dates as 'DD/MM/YYYY'; What happens; no rows, no error; every row changes; such column: High'; SQL injection; orphan rows accepted (SQLite) rows in no guaranteed order; wrong sorting and comparing; Fix; WHERE Due IS NULL WHERE first; BEGIN COMMIT 'High' in single quotes parameters, always; switch it on, per connection; ORDER BY whenever order matters}}

Here are this chapter’s common mistakes. Equals NULL, which silently finds nothing. Use is null. Update or delete without where: the case study. Text without quotes, which SQL reads as a column name. Pasting user text into SQL: injection. Use parameters. Forgetting that SQLite only checks foreign keys when you ask it to. Relying on the order of rows without order by. And storing dates in a format that doesn’t sort. Use year, month, day.

### Four myths about databases

{{picture 22-185-0 | Four myths about databases. Myth Reality; database will stop me from making only the rules you declare: UPDATE without WHERE mistakes' is valid SQL; the database should enforce rules too; other code; Validating forms is enough and tools write to it; list columns: less data, and code that survives new; 'SELECT is fine everywhere' columns; 'Escaping quotes prevents injection' fragile; parameters are the only reliable defence}}

And four myths. The database will stop me making mistakes. Only the mistakes your rules describe. An update without where is perfectly valid. Validating forms is enough. The database is shared by all your code, and by tools like sqlite3. Its own rules are the last line of defence. `SELECT *` is fine everywhere. In apps, list the columns you need. And escaping quotes prevents injection. Doubling quotes, or removing them, is easy to get wrong, and breaks real names. Parameters are the only reliable defence.

### Not in this chapter, but you’ll hear of them

{{picture 22-186-0 | Not in this chapter, but you’ll hear of them. Triggers; SQL that runs automatically when rows change. Powerful, but easy to forget they exist. Stored procedures Migrations; named SQL programs kept in the database (SQL Server, PostgreSQL; not SQLite). versioned changes to a schema over time. Chapter 23, with EF Core.}}

Finally, three words you’ll meet, that this chapter deliberately left out. Triggers: SQL that runs automatically when rows change. Useful, but logic hidden in the database is easy to forget, so use them sparingly. Stored procedures: named programs written in SQL and kept in the database. Common with SQL Server and PostgreSQL. SQLite doesn’t have them. And migrations: a way to change a database’s design step by step as the app evolves, without losing data. That’s an important part of the next chapter.
