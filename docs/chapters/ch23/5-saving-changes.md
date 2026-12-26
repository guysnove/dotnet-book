---
chapter: 23
lesson: 5
---

# Saving changes

### Saving changes: Add, change, SaveChanges

{{picture 23-102-0 | Saving changes: Add, change, SaveChanges. Nothing reaches the database until SaveChanges; EF Core keeps a list of what you added, changed and removed. SaveChangesAsync turns that list into SQL, in one transaction.}}

Now writing data. The most important rule: nothing reaches the database until you call `SaveChanges`, or `SaveChangesAsync`. Until then, EF Core keeps a list, in the context, of everything you’ve added, changed, or removed. That’s called change tracking. `SaveChanges` turns the list into SQL statements, and runs them all in one transaction: all or nothing, as in the last chapter. Let’s see each step.

### Experiment: add

{{code 23/EfLab/Program.cs 67-73}}

Adding a flat white. Line 68: an ordinary C# object. Line 69: add it to the `MenuItems` set. Line 70: print its id. Line 71: save. Line 72: print the id again.

### The id comes from the database

{{picture 23-104-0 | The id comes from the database. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - EfLab (a fresh cafe.db each run); ### dotnet run -- add; Before SaveChanges: Id = 0; SQL> INSERT INTO "MenuItems" ("Category", "Name", "PriceCents"); VALUES (@p0, @p1, @p2); RETURNING "Id"; parameters: [@p0='?' (Size = 5), @p1='?' (Size = 10), @p2='?' (DbType = Int32)]; After SaveChanges: Id = 4}}

Before `SaveChanges`, the id is zero: nothing has happened yet, apart from EF Core noting that the object is to be added. Then the insert, with three parameters, and returning Id. After `SaveChanges`, the id is four, chosen by the database, and copied back into our object. In TaskFlow, that’s how Add Async knows book dentist’s id.

### Experiment: track

{{code 23/EfLab/Program.cs 67-80}}

Changing a row. Line 76: load tea, with `SingleAsync`. Line 77: change its price, an ordinary assignment. Line 78: print the change tracker’s debug view, which shows what EF Core knows. Line 79: save.

### EF Core noticed the change, and updated one column

{{picture 23-106-0 | EF Core noticed the change, and updated one column. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 EfLab (a fresh cafe.db each run); ### dotnet run -- track; SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"; FROM "MenuItems" AS "m"; WHERE "m"."Name" = 'Tea'; LIMIT 2; parameters: []; MenuItem {Id: 1} Unchanged; Id: 1 PK; Category: 'Drink'; Name: 'Tea'; PriceCents: 190 Originally 180; SQL> UPDATE "MenuItems" SET "PriceCents" = @p0; WHERE "Id" = @p1; RETURNING 1; parameters: [@p1='?' (DbType = Int32), @p0='?' (DbType = Int32)]}}

First, the select for tea, with limit two. Why two? Single means exactly one, so EF Core asks for two, to detect, and complain, if there were more. Then the debug view: `MenuItem`, id one. Price cents, 190 originally 180. When EF Core loads an object, it keeps a copy of the original values, and compares them when you save. And the update: `SET PriceCents = @p0 WHERE Id = @p1`. Only the column that changed. Not the name, not the category. You never wrote an update statement: you changed a property, and saved.

### Experiment: forgot-save

{{picture 23-107-0 | Experiment: forgot-save. Real output .NET SDK 10.0.114 - EF Core 10.0.14 EfLab (a fresh cafe.db each run); ### dotnet run -- forgot-save; SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"; FROM "MenuItems" AS "m"; WHERE "m"."Name" = 'Coffee'; LIMIT 2; parameters: []; SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"; FROM "MenuItems" AS "m"; WHERE "m"."Name" = 'Coffee'; LIMIT 2; parameters: []; In this context: 999. In the database: 220.}}

And the most common EF Core mistake, on purpose. Load coffee, set its price to 999 and don’t call `SaveChanges`. Then a second context, like another request, loads coffee again. In the first context, the price is 999. In the database: 220. Only two selects were sent, no update. No error, no warning. The change simply never left the program. If an edit page seems to work, but the change disappears after a refresh, look for a missing `SaveChanges` first.

### Experiment: no-tracking

{{code 23/EfLab/Program.cs 257-269}}

A related trap, which the last checkpoint promised. Line 264: load tea with `AsNoTracking`. Line 265: change its price to 500. Line 266: save. `SaveChangesAsync` returns a number: how many rows it wrote.

### AsNotTracking: the change was ignored

{{picture 23-109-0 | AsNotTracking: the change was ignored. Real output .NET SDK 10.0.114 - EF Core 10.0.14 - EfLab (a fresh cafe.db each run); ### dotnet run -- no-tracking; SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"; FROM "MenuItems" AS "m"; WHERE "m"."Name" = 'Tea'; LIMIT 2; parameters: []; Rows written: 0}}

One select. No update. Rows written: zero. The object was never tracked, so its new price was invisible to EF Core. Like the forgotten save, there’s no error. That number, returned by `SaveChanges`, is a handy check while debugging: if you expected one row written, and got zero, something isn’t tracked.

### The life of a tracked object

{{picture 23-110-0 | The life of a tracked object. State Means At SaveChanges; Added new: Add() was called INSERT Unchanged loaded, nothing changed nothing Modified loaded, then a property changed UPDATE (changed columns) Deleted Remove() was called DELETE; Detached not tracked (e.g. ASNoTracking) nothing: changes are ignored}}

EF Core gives every object it knows about a state. Here are the five. Added: you called Add. `SaveChanges` sends an insert. Unchanged: loaded from the database, not changed. Nothing to send. Modified: loaded, then changed. An update, for just the changed columns. Deleted: you called Remove. A delete. You’ll use that in the next chapter. And detached: not tracked at all. That’s what `AsNoTracking` gives you. Changing a detached object and calling `SaveChanges` does nothing, silently, which is why TaskFlow’s Update Async loads the task with `FindAsync`, tracked, before changing it.

### How an object moves between states

{{picture 23-111-0 | How an object moves between states. new object Added Unchanged new MenuItem after Add() after SaveChanges, or loaded; change; Detached Deleted Modified after its DELETE is saved after Remove() after changing a property}}

Here’s how one object moves between those states, during its life. You create it: an ordinary object. EF Core doesn’t know about it yet. You call Add: it’s Added. You save: the insert is sent, the id is filled in, and it becomes Unchanged. It matches the database. Objects loaded with a query start here too. You change a property: Modified. The next save sends an update, and it becomes Unchanged again. You call Remove: Deleted.

And when that’s saved, the delete is sent, and EF Core stops tracking it: Detached. Let’s see some of these transitions for real.

### Experiment: remove

{{code 23/EfLab/Program.cs 178-185}}

Removing. Line 179: a new menu item, banana bread. Add it, and save: inserted. Line 182: remove it. That marks it Deleted, nothing more. Line 183: save, which sends the delete. Then count the menu items.

### Remove, then SaveChanges: the DELETE

{{picture 23-113-0 | Remove, then SaveChanges: the DELETE. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 EfLab (a fresh cafe.db each run); ### dotnet run -- remove; SQL> INSERT INTO "MenuItems" ("Category", "Name", "PriceCents"); VALUES (@p0, @p1, @p2); RETURNING "Id"; parameters: [@p0='?' (Size = 4), @p1='?' (Size = 12), @p2='?' (DbType = Int32)]; SQL> DELETE FROM "MenuItems"; WHERE "Id" = @p0; RETURNING 1; parameters: [@p0='?' (DbType = Int32)]; SQL> SELECT COUNT(*); FROM "MenuItems" AS "m"; parameters: []; Menu items now: 3}}

The insert, with returning Id. Then `DELETE FROM MenuItems WHERE Id = @p0`: EF Core uses the primary key, so exactly one row is deleted. And the count: three items, as at the start. In the next chapter, TaskFlow gets a delete button, and this is the code behind it.

### Experiment: find-twice

{{picture 23-114-0 | Experiment: find-twice. EfLab/Program.cs; case "find-twice": var first = await db.MenuItems.FindAsync(2); // asks the database; var second = await db.MenuItems.FindAsync(2); // already tracked: no SQL; Console.WriteLine($"Same object: {ReferenceEquals(first, second)}"); break}}

Change tracking has another effect. `FindAsync`, line 196, loads menu item two. Line 197 asks for menu item two again, with the same context. Then we check whether the two variables point at the same object.

### The second FindAsync didn’t ask the database

{{picture 23-115-0 | The second FindAsync didn’t ask the database. Real output .NET SDK 10.0.114 - EF Core 10.0.14 - EfLab (a fresh cafe.db each run); ### dotnet run -- find-twice; SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"; FROM "MenuItems" AS "m"; WHERE "m"."Id" = @p; LIMIT 1; parameters: [@p='?' (DbType = Int32)]; Same object: True}}

Only one select was sent. The second `FindAsync` looked in the context first, found item two already tracked, and returned it without asking the database. And same object: true. Within one context, one row is always one object, so a change made through one variable is visible through the other. That’s specific to `FindAsync`. A query with where, or `FirstOrDefault`, always asks the database. It’s one more reason each request gets its own context: a context that lived for hours would keep answering from its memory, with old values.

### Experiment: add-order

{{code 23/EfLab/Program.cs 236-242}}

Adding related objects together. A new order, for Dan. Line 238: add a line to its Lines list, for menu item two, quantity one, without any order id: the order doesn’t have an id yet. Line 239: add only the order. Then save, and print both ids.

### One Add saved the order and its line

{{picture 23-117-0 | One Add saved the order and its line. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - EfLab (a fresh cafe.db each run); ### dotnet run -- add-order; SQL> INSERT INTO "Orders" ("Customer", "OrderedOn"); VALUES (@p0, @p1); RETURNING "Id"; parameters: [@p0='?' (Size = 3), @p1='?' (DbType = Date)]; SQL> INSERT INTO "OrderLines" ("MenuItemId", "OrderId", "Quantity"); VALUES (@p2, @p3, @p4); RETURNING "Id"; parameters: [@p2='?' (DbType = Int32), @p3='?' (DbType = Int32), @p4='?' (DbType =; Int32)]; Order 31; its line's OrderId: 31}}

Two inserts. First the order, returning its id. Then the order line, with `OrderId` as a parameter. EF Core saw that the line belongs to the order, through the navigation property, inserted the order first, took its new id, 31 and put it into the line’s foreign key. Order 31 its line’s order id: 31. In the last chapter, you’d have inserted the order, asked for last insert row id, and used it in the second insert, in the right order, inside a transaction. Here, one save did all of that.

### Experiment: bulk

{{code 23/EfLab/Program.cs 187-193}}

Sometimes you want to change many rows at once, without loading them. `ExecuteUpdateAsync`, like Mark Done Async in TaskFlow. Here: every drink gets 20 cents more expensive. Set property `PriceCents`, to price cents plus 20.

### ExecuteUpdateAsync: one UPDATE, no loading

{{picture 23-119-0 | ExecuteUpdateAsync: one UPDATE, no loading. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 EfLab (a fresh cafe.db each run); ### dotnet run -- bulk; SQL> UPDATE "MenuItems" AS "m"; SET "PriceCents" = "m"."PriceCents" + 20; WHERE "m"."Category" = 'Drink'; parameters: []; 2 rows changed}}

One statement: `UPDATE MenuItems SET PriceCents = PriceCents + 20 WHERE Category = 'Drink'`. Two rows changed, and nothing was loaded into memory, and nothing was tracked. With 10,000 rows, it would still be one statement. One thing to know: execute update runs immediately. It doesn’t wait for `SaveChanges`, and it isn’t part of the change tracker. That’s what you want for a single action, like marking a task done. There’s an `ExecuteDeleteAsync` too, for deleting many rows the same way.

### Experiment: update-detached

{{code 23/EfLab/Program.cs 256-261}}

And a trap. Line 258: a menu item that EF Core didn’t load: we just built it, with id one, and a new price. Line 259: `db.MenuItems.Update`. This tells EF Core: treat this whole object as modified.

### Update() overwrote every column

{{picture 23-121-0 | Update() overwrote every column. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - EfLab (a fresh cafe.db each run); ### dotnet run -- update-detached; SQL> UPDATE "MenuItems" SET "Category" = @p0, "Name" = @p1, "PriceCents" = @p2; WHERE "Id" = @p3; RETURNING 1; parameters: [@p3='?' (DbType = Int32), @p0='?' (Size = 5), @p1='?' (Size = 3), @p2='?'; (DbType = Int32)]}}

The SQL: update `MenuItems`, set category, name, and price cents. All three columns, not just the price, because EF Core had no original values to compare with. Whatever the object held went into the row. If our object had left the name empty, the real name would have been overwritten with an empty one. That’s why TaskFlow’s Update Async doesn’t build a new object from the form, and call Update. It loads the task, tracked, copies the form’s values onto it, and saves, so only real changes are sent, and nothing else can be lost by accident.

### Experiment: bulk-delete

{{code 23/EfLab/Program.cs 305-310}}

And the delete version of execute update. `ExecuteDeleteAsync`: delete every order line belonging to an order placed by Ben. Notice the where uses the navigation property, l `.Order` dot Customer. The exclamation mark tells the compiler we know Order isn’t null here.

### ExecuteDeleteAsync: one DELETE, with a join

{{picture 23-123-0 | ExecuteDeleteAsync: one DELETE, with a join. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - EfLab (a fresh cafe.db each run); ### dotnet run -- bulk-delete; SQL> DELETE FROM "OrderLines" AS "o"; WHERE "o"."Id" IN (; FROM "OrderLines" AS "o0"; INNER JOIN "Orders" AS "o1" ON "o0"."OrderId" = "o1"."Id"; WHERE "o1"."Customer" = 'Ben'; parameters: []; 30 order lines deleted}}

One statement: delete from `OrderLines`, where id in a subquery, which joins order lines to orders, where customer is Ben. The navigation property became an inner join. 30 order lines deleted: Ben’s 15 orders, with two lines each. Powerful, and therefore dangerous. Like a delete in sqlite3, there’s no undo, and a mistake in the where clause deletes the wrong rows. Test it on sample data, and read the SQL first. In the next chapter, TaskFlow deletes one task at a time, with a confirmation page.

### Saving changes: what to remember

{{picture 23-124-0 | Saving changes: what to remember. Add, change a property, Remove... then SaveChangesAsync; Only tracked objects are saved (not AsNoTracking ones); UPDATE sends only the changed columns; Update(obj) on an object you built overwrites every column; ExecuteUpdate ExecuteDelete: one statement, immediately; SaveChanges is one transaction; BeginTransaction for several}}

Let’s collect what you’ve learned about saving. Add, change a property, or remove. Then `SaveChangesAsync`, which sends it all. Only tracked objects are saved. Objects from `AsNoTracking` are ignored. An update sends only the columns that changed. But calling Update on an object you built yourself overwrites every column. Execute update and execute delete change many rows in one statement, immediately, without tracking. And `SaveChanges` is one transaction. For several saves that belong together, begin your own.

{{sim tracker}}

