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

{{picture 22-167-0 | Why prices are stored in cents. Real output - sqlite3 3.45.1 $ # sqlite3 cafe2.db sqlite> SELECT 0.1 + 0.2 = 0.3 AS IsEqual, (0.1 + 0.2) - 0.3 AS Difference; i ers | IsEqual | Difference | $--- 2-2 $e et | 0 | 5.55111512312578e-17 I es}}

Here’s the reason for cents, proved. Is 0.1 plus 0.2 equal to 0.3? SQLite says zero: false. The difference is a tiny number, 5.5 times ten to the minus 17. That’s not a SQLite bug: it’s how computers store decimal numbers in binary, approximately. C#’s double does the same. For money, approximations are unacceptable, so we store whole cents, which are exact. In C#, you’d use the decimal type for money, as UI Lab’s cake prices did in Chapter 20.

### Seven questions for the café (solutions in cafe_solutions.sq})

{{picture 22-168-0 | Seven questions for the café (solutions in cafe_solutions.sq}). 1-2 3-4 Drinks under 2.50, cheapest first - how Everything Ana has ordered - the total of many items in each category each order 5-6 The best seller - items nobody has ordered Cakes go up by 10%, rounded to whole yet cents: then check}}

Seven questions to answer in SQL. The solutions are in `cafe_solutions.sql`, and I ran every one. Try them yourself first. One and two: filtering and sorting, then grouping. Three and four: joins across all three tables, and a sum per order. Five and six: the best seller, and items never ordered, which needs a left join. And seven: an update, inside a transaction if you like, then a select to check it.

### Exploring a database you didn’t create

{{picture 22-169-0 | Exploring a database you didn’t create. Real output - sqlite3 3.45.1 - cafe.db $ # sqlite3 cafe.db sqlite> .tables MenuItems OrderLines Orders $ # sqlite3 cafe.db sqlite> .schema OrderLines CREATE TABLE OrderLines ( Id INTEGER PRIMARY KEY, OrderId INTEGER NOT NULL REFERENCES Orders (Id), MenuItemId INTEGER NOT NULL REFERENCES MenuItems (Id), Quantity INTEGER NOT NULL CHECK (Quantity > 0) i}}

When you open a database you didn’t design, like this one, start the way I showed at the beginning. `.tables`: `MenuItems`, `OrderLines`, orders. Then `.schema` for each table. Order lines: an id, two references, one to orders and one to menu items, and a quantity that must be positive. From this alone, you can draw the diagram you’ll see in a moment, and know which joins make sense.

### Solutions land 2

{{picture 22-170-0 | Solutions land 2. Real output - sqlite3 3.45.1 - cafe.db $#1 sqlite> SELECT Name, printf('%.2f', PriceCents / 100.0) AS Price ...> FROM MenuItems ...> WHERE Category = 'Drink' AND PriceCents < 250 ...> ORDER BY PriceCents; Slit ttet Deletteatetat 2 | Name | Price I f liateitetat teleteteatatar 2 | Tea | 1.80 | | Coffee | 2.20 I b lteteettat telettetetar 2}}

Solution one: drinks with a price under 250 cents, ordered by price. Printf, with percent dot two f, formats the cents divided by a hundred as a price with two decimals: tea at 1.80 coffee at 220.

### Solutions 1 and 2

{{picture 22-171-0 | Solutions 1 and 2. Real output - sqlite3 3.45.1 - cafe.db $ #2 sqlite> SELECT Category, COUNT(*) AS Items ...> FROM MenuItems ...> GROUP BY Category ...> ORDER BY Category; to - 2 ee tee -t | Category | Items | Sn oe 2 | Cake | 2 | Drink | 3 | Food | 4 | Se eo}}

Solution two: group by category: two cakes, three drinks, one food.

### Solutions 3 and 4: joining three tables

{{picture 22-172-0 | Solutions 3 and 4: joining three tables. Real output - sqlite3 3.45.1 - cafe.db $ #3 sqlite> SELECT Orders.Ordered0n, MenuItems.Name, OrderLines.Quantity ...> FROM Orders ...> JOIN OrderLines ON OrderLines.OrderId = Orders.Id ...> JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId ...> WHERE Orders.Customer = ‘Ana’ ...> ORDER BY Orders.OrderedOn, MenuItems.Name; 999999999 98 9 95498995 595 S86 Sadhes ssa sass dp …}}

Solution three: orders, joined to order lines, joined to menu items, where the customer is Ana. Two joins in a row, each with its own on. Ana ordered two coffees and a lemon tart on the sixth, and a coffee and two carrot cakes on the seventh.

{{picture 22-173-0 | Solutions 3 and 4: joining three tables. Real output - sqlite3 3.45.1 - cafe.db $#G sqlite> SELECT Orders.Id, Orders.Customer, wee printf('%.2f', SUM(OrderLines.Quantity * MenuItems.PriceCents) / 100.0) AS Total ...> FROM Orders ...> JOIN OrderLines ON OrderLines.OrderId = Orders.Id ...> JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId ...> GROUP BY Orders.Id ...> ORDER BY Orders.Id; doossades ses ssssadpesaoss…}}

Solution four: the same joins, grouped by order, summing quantity times price. Ana’s first order: 8.15. Two coffees at 220 is 440, plus a lemon tart at 375: 8.15. Always check one result by hand, like this, to trust the rest.

### Solutions 5 and 6

{{picture 22-174-0 | Solutions 5 and 6. Real output - sqlite3 3.45.1 - cafe.db $ #5 sqlite> SELECT MenuItems.Name, SUM(OrderLines.Quantity) AS Sold ...> FROM OrderLines ...> JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId ...> GROUP BY MenuItems.Id ...> ORDER BY Sold DESC ...> LIMIT 1; tone nto nn t | Name | Sold tonne nnn tent | Coffee | 3 I tenn cn center t}}

Solution five: sum the quantities per item, order by that sum, descending, and limit one. The best seller is coffee, with three sold.

{{picture 22-175-0 | Solutions 5 and 6. Real output - sqlite3 3.45.1 - cafe.db $ #6 sqlite> SELECT MenuItems.Name ...> FROM MenuItems ...> LEFT JOIN OrderLines ON OrderLines.MenuItemId = MenuItems.Id ...> WHERE OrderLines.Id IS NULL; D leeieatiateatettatateatatetatateeteds 2 | Name | D lieatiateatettateatatatetatteetads 2 | Hot chocolate | D eleeientiateatattatateatetstetateetets 2}}

Solution six: items nobody has ordered. Left join menu items to order lines, and keep the rows where the order line is NULL: the items with no match. Hot chocolate. This pattern, left join and is null, is the standard way to find things that are missing.

### Solution 7: a careful price rise

{{picture 22-176-0 | Solution 7: a careful price rise. Real output - sqlite3 3.45.1 - cafe.db $HT7 sqlite> UPDATE MenuItems ...> SET PriceCents = CAST(ROUND(PriceCents * 1.10) AS INTEGER) ...> WHERE Category = 'Cake'; sqlite> SELECT Name, printf('%.2f', PriceCents / 100.0) AS Price ...> FROM MenuItems ...> WHERE Category = 'Cake'; fo-- 2-2-2 - $e -- 2-H -t | Name | Price | $-------- 25-2 -$-------4+ | Lemon tart | 4.13 | | Carrot cake | …}}

Solution seven: update menu items, set price cents to the price times 1.1, rounded, and cast back to an integer, where the category is cake. The where clause matters: without it, every price would rise. The check: lemon tart from 375 to 4.13 because 412.5 cents rounds up, and carrot cake from 350 to 385.

### Insert or update: ON CONFLICT

{{picture 22-177-0 | Insert or update: ON CONFLICT. Real output - sqlite3 3.45.1 - cafe.db $ # sqlite3 cafe.db sqlite> INSERT INTO MenuItems (Name, Category, PriceCents) VALUES ('Tea', 'Drink', 190) ...> ON CONFLICT (Name) DO UPDATE SET PriceCents = excluded.PriceCents; sqlite> SELECT Name, PriceCents FROM MenuItems WHERE Name = 'Tea'; +------4+------------+ | Name | PriceCents | +------4+------------+ | Tea | 190 | +------4+------------…}}

Two more tools for the café, beyond the exercises. First, insert or update, often called upsert. The café wants to set tea’s price to 190 whether or not tea is already on the menu. Insert tea, and on conflict on the name, which is unique, do update: set the price to `excluded.PriceCents`, meaning the value we just tried to insert. Tea existed, so it was updated: 190. If it hadn’t existed, it would have been inserted.

One statement, instead of a select followed by either an insert or an update. Not every database writes this the same way: it’s one of the dialect differences.

### Importing a spreadsheet: a real failure first

{{picture 22-178-0 | Importing a spreadsheet: a real failure first. Real output - sqlite3 3.45.1 - cafe.db, menu_extra.csv (3 new items) $ # sqlite3 cafe.db sqlite> .import --csv --skip 1 menu_extra.csv MenuItems menu_extra.csv:2: expected 4 columns but found 3 - filling the rest with NULL menu_extra.csv:2: INSERT failed: datatype mismatch menu_extra.csv:3: expected 4 columns but found 3 - filling the rest with NULL menu_extra.csv:3: INS…}}

Second: importing data from a CSV file, the format any spreadsheet can save. The café’s manager gave me menu extra dot csv: three new items, with a name, a category, and a price in cents. `.import`, with `--csv`, and skip one to skip the heading row, straight into menu items. It failed, for every row: expected four columns but found three, then insert failed, datatype mismatch. The table has four columns, including the id, but the file has three. Sqlite3 filled the missing one with NULL, and NULL can’t go into the id. Nothing was imported. Reading the first error usually explains all the rest.

### Importing, the reliable way

{{picture 22-179-0 | Importing, the reliable way. Real output - sqlite3 3.45.1 $ # sqlite3 cafe.db sqlite> .import --csv menu_extra.csv NewItems}}

The reliable way. First, import into a new table, `NewItems`. When the table doesn’t exist, `.import` creates it, using the heading row as column names.

{{picture 22-180-0 | Importing, the reliable way. Real output - sqlite3 3.45.1 $ # sqlite3 cafe.db sqlite> INSERT INTO MenuItems (Name, Category, PriceCents) 22> SELECT Name, Category, CAST(PriceCents AS INTEGER) FROM NewItems; sqlite> DROP TABLE NewItems; sqlite> SELECT Id, Name, Category, PriceCents FROM MenuItems WHERE Id > 6; St en Pn eee 7 | Id | Name | Category | PriceCents I en Pt eer 7 | 7 | Flat white | Drink | 260 | 8 | Banana …}}

Then insert into menu items, the three columns, from a select over new items, converting the price to an integer, because CSV values arrive as text. Then drop the temporary table. And the check: flat white, banana bread, and soup of the day, with ids seven to nine, chosen by the database. Copying through a staging table like this is the standard way to bring outside data in, because you can check and fix it before it touches the real table.

### And exporting results to a file

{{picture 22-181-0 | And exporting results to a file. Real output - sqlite3 3.45.1 - cafe.db > menu_export.csv $ # sqlite3 cafe.db sqlite> .mode csv sqlite> .headers on sqlite> .output menu_export.csv sqlite> SELECT Name, PriceCents FROM MenuItems ORDER BY Name; sqlite> .output stdout sqlite> .print Saved menu_export.csv Saved menu_export.csv}}

And the other direction: `.mode` csv, `.output` and a file name, then a select. The results go into the file instead of the screen. `.output` stdout sends output back to the screen.

{{picture 22-182-0 | And exporting results to a file. Real output - sqlite3 3.45.1 - cafe.db > menu_export.csv $ cat menu_export.csv Name ,PriceCents 'Banana bread' ,320 'Carrot cake', 385 Coffee, 220 'Flat white' ,260 'Hot chocolate', 290 'Lemon tart' ,413 'Soup of the day',480 Tea, 190 Toastie ,550}}

Here’s the real file: a heading row, and one line per item, with quotes around names that contain spaces. Any spreadsheet can open it. Small tools like this are worth knowing: the people you work with often want data in a spreadsheet.

### Guided exercise 5: the café’s new menu

{{picture 22-183-0 | Guided exercise 5: the café’s new menu. Import menu_extra.csv through a staging table, raise one price with ON CONFLICT, and export the menu Then check: 9 menu items, the new price, and a CSV file that opens in a spreadsheet.}}

One more guided exercise, putting the café tools together. In a copy of `cafe.db`, try the direct import first, and read the error. Then import through a staging table, as shown, and check that there are nine menu items. Then use insert, on conflict, do update, to change the price of the flat white. And export the whole menu, sorted by name, to a CSV file, and open it in a spreadsheet program. If the prices look wrong, remember they’re in cents.

## Common mistakes {: data-t="6821" }

### Common mistakes, and how to spot them

{{picture 22-184-0 | Common mistakes, and how to spot them. Mistake What happens Fix WHERE Due = NULL no rows, no error WHERE Due IS NULL UPDATE / DELETE without WHERE every row changes WHERE first; BEGIN ... COMMIT Text without quotes: = High ‘no such column: High' ‘High’ in single quotes Pasting user text into SQL SQL injection parameters, always Forgetting PRAGMA foreign_keys = ON orphan rows accepted (SQLite) switch it on, per connec…}}

Here are this chapter’s common mistakes. Equals NULL, which silently finds nothing. Use is null. Update or delete without where: the case study. Text without quotes, which SQL reads as a column name. Pasting user text into SQL: injection. Use parameters. Forgetting that SQLite only checks foreign keys when you ask it to. Relying on the order of rows without order by. And storing dates in a format that doesn’t sort. Use year, month, day.

### Four myths about databases

{{picture 22-185-0 | Four myths about databases. 'The database will stop me from making only the rules you declare: UPDATE without WHERE mistakes' is valid SQL ‘Validating forms is enough' the database should enforce rules too; other code and tools write to it list columns: less data, and code that survives new 'SELECT * is fine everywhere' columns ‘Escaping quotes prevents injection' fragile; parameters are the only reliable defence}}

And four myths. The database will stop me making mistakes. Only the mistakes your rules describe. An update without where is perfectly valid. Validating forms is enough. The database is shared by all your code, and by tools like sqlite3. Its own rules are the last line of defence. `SELECT *` is fine everywhere. In apps, list the columns you need. And escaping quotes prevents injection. Doubling quotes, or removing them, is easy to get wrong, and breaks real names. Parameters are the only reliable defence.

### Not in this chapter, but you’ll hear of them

{{picture 22-186-0 | Not in this chapter, but you’ll hear of them. Triggers Stored procedures Migrations SQL that runs named SQL programs Kept versioned changes to a automatically when rows in the database (SQL schema over time. Chapter change. Powerful, but easy Server, PostgreSQL; not 23, with EF Core. to forget they exist. SQLite).}}

Finally, three words you’ll meet, that this chapter deliberately left out. Triggers: SQL that runs automatically when rows change. Useful, but logic hidden in the database is easy to forget, so use them sparingly. Stored procedures: named programs written in SQL and kept in the database. Common with SQL Server and PostgreSQL. SQLite doesn’t have them. And migrations: a way to change a database’s design step by step as the app evolves, without losing data. That’s an important part of the next chapter.
