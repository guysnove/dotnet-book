---
chapter: 23
lesson: 5
---

# Saving changes

### Saving changes: Add, change, SaveChanges

> **Nothing reaches the database until SaveChanges**
>
> EF Core keeps a list of what you added, changed and removed. SaveChangesAsync turns that list into SQL, in one transaction.

Now writing data. The most important rule: nothing reaches the database until you call `SaveChanges`, or `SaveChangesAsync`. Until then, EF Core keeps a list, in the context, of everything you’ve added, changed, or removed. That’s called change tracking. `SaveChanges` turns the list into SQL statements, and runs them all in one transaction: all or nothing, as in the last chapter. Let’s see each step.

### Experiment: add

{{code 23/EfLab/Program.cs 67-73}}

Adding a flat white. Line 68: an ordinary C# object. Line 69: add it to the `MenuItems` set. Line 70: print its id. Line 71: save. Line 72: print the id again.

### The id comes from the database

```text
$ dotnet run -- add
Before SaveChanges: Id = 0
SQL> INSERT INTO "MenuItems" ("Category", "Name", "PriceCents")
     VALUES (@p0, @p1, @p2)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 5), @p1='?' (Size = 10), @p2='?' (DbType = Int32)]
After SaveChanges:  Id = 4
```

Before `SaveChanges`, the id is zero: nothing has happened yet, apart from EF Core noting that the object is to be added. Then the `INSERT`, with three parameters, and `RETURNING "Id"`. After `SaveChanges`, the id is 4, chosen by the database, and copied back into our object. In TaskFlow, that’s how `AddAsync` knows the id of “Book dentist”.

### Experiment: track

{{code 23/EfLab/Program.cs 67-80}}

Changing a row. Line 76: load tea, with `SingleAsync`. Line 77: change its price, an ordinary assignment. Line 78: print the change tracker’s debug view, which shows what EF Core knows. Line 79: save.

### EF Core noticed the change, and updated one column

```text
$ dotnet run -- track
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Tea'
     LIMIT 2
     parameters: []
MenuItem {Id: 1} Unchanged
    Id: 1 PK
    Category: 'Drink'
    Name: 'Tea'
    PriceCents: 190 Originally 180

SQL> UPDATE "MenuItems" SET "PriceCents" = @p0
     WHERE "Id" = @p1
     RETURNING 1;
     parameters: [@p1='?' (DbType = Int32), @p0='?' (DbType = Int32)]
```

First, the `SELECT` for tea, with `LIMIT 2`. Why two? `Single` means exactly one, so EF Core asks for two, to detect, and complain, if there were more. Then the debug view shows the `MenuItem` with id 1, and its `PriceCents`: 190, originally 180. When EF Core loads an object, it keeps a copy of the original values, and compares them when you save. And the `UPDATE`: `SET PriceCents = @p0 WHERE Id = @p1`. Only the column that changed. Not the name, not the category. You never wrote an `UPDATE` statement: you changed a property, and saved.

### Experiment: forgot-save

```text
$ dotnet run -- forgot-save
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Coffee'
     LIMIT 2
     parameters: []
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Coffee'
     LIMIT 2
     parameters: []
In this context: 999. In the database: 220.
```

And the most common EF Core mistake, on purpose. Load coffee, set its price to 999, and don’t call `SaveChanges`. Then a second context, like another request, loads coffee again. In the first context, the price is 999. In the database: 220. Only two `SELECT`s were sent, no `UPDATE`. No error, no warning. The change simply never left the program. If an edit page seems to work, but the change disappears after a refresh, look for a missing `SaveChanges` first.

### Experiment: no-tracking

{{code 23/EfLab/Program.cs 257-269}}

A related trap. Line 264: load tea with `AsNoTracking`. Line 265: change its price to 500. Line 266: save. `SaveChangesAsync` returns a number: how many rows it wrote.

### AsNotTracking: the change was ignored

```text
$ dotnet run -- no-tracking
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Name" = 'Tea'
     LIMIT 2
     parameters: []
Rows written: 0
```

One `SELECT`. No `UPDATE`. Rows written: zero. The object was never tracked, so its new price was invisible to EF Core. Like the forgotten save, there’s no error. That number, returned by `SaveChanges`, is a handy check while debugging: if you expected one row written, and got zero, something isn’t tracked.

### The life of a tracked object

| State | Means | At SaveChanges |
| --- | --- | --- |
| Added | new: `Add()` was called | INSERT |
| Unchanged | loaded, nothing changed | nothing |
| Modified | loaded, then a property changed | UPDATE (changed columns) |
| Deleted | `Remove()` was called | DELETE |
| Detached | not tracked (for example AsNoTracking) | nothing: changes are ignored |

EF Core gives every object it knows about a state. Here are the five. `Added`: you called `Add`. `SaveChanges` sends an `INSERT`. `Unchanged`: loaded from the database, not changed. Nothing to send. `Modified`: loaded, then changed. An `UPDATE`, for just the changed columns. `Deleted`: you called `Remove`. A `DELETE`. You’ll use that in the next chapter. And `Detached`: not tracked at all. That’s what `AsNoTracking` gives you. Changing a detached object and calling `SaveChanges` does nothing, silently, which is why TaskFlow’s `UpdateAsync` loads the task first, tracked, before changing it.

### How an object moves between states

{{picture 23-111-0 | A diagram of the states. A new object becomes Added after Add(). After a save, it is Unchanged, like an object that was loaded. Changing a property makes it Modified. Remove() makes it Deleted. After its DELETE is saved, it is Detached.}}

Here’s how one object moves between those states, during its life. You create it: an ordinary object. EF Core doesn’t know about it yet. You call `Add`: it’s `Added`. You save: the `INSERT` is sent, the id is filled in, and it becomes `Unchanged`. It matches the database. Objects loaded with a query start here too. You change a property: `Modified`. The next save sends an `UPDATE`, and it becomes `Unchanged` again. You call `Remove`: `Deleted`.

And when that’s saved, the `DELETE` is sent, and EF Core stops tracking it: `Detached`. Let’s see some of these transitions for real.

{{ask ch23-state}}

### Experiment: remove

{{code 23/EfLab/Program.cs 178-185}}

Removing. Line 179: a new menu item, banana bread. Add it, and save: inserted. Line 182: remove it. That marks it `Deleted`, nothing more. Line 183: save, which sends the `DELETE`. Then count the menu items.

### Remove, then SaveChanges: the DELETE

```text
$ dotnet run -- remove
SQL> INSERT INTO "MenuItems" ("Category", "Name", "PriceCents")
     VALUES (@p0, @p1, @p2)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 4), @p1='?' (Size = 12), @p2='?' (DbType = Int32)]
SQL> DELETE FROM "MenuItems"
     WHERE "Id" = @p0
     RETURNING 1;
     parameters: [@p0='?' (DbType = Int32)]
SQL> SELECT COUNT(*)
     FROM "MenuItems" AS "m"
     parameters: []
Menu items now: 3
```

The `INSERT`, with `RETURNING "Id"`. Then `DELETE FROM MenuItems WHERE Id = @p0`: EF Core uses the primary key, so exactly one row is deleted. And the count: three items, as at the start. In the next chapter, TaskFlow gets a delete button, and this is the code behind it.

### Experiment: find-twice

{{code 23/EfLab/Program.cs 195-199}}

Change tracking has another effect. `FindAsync`, line 196, loads menu item two. Line 197 asks for menu item two again, with the same context. Then we check whether the two variables point at the same object.

### The second FindAsync didn’t ask the database

```text
$ dotnet run -- find-twice
SQL> SELECT "m"."Id", "m"."Category", "m"."Name", "m"."PriceCents"
     FROM "MenuItems" AS "m"
     WHERE "m"."Id" = @p
     LIMIT 1
     parameters: [@p='?' (DbType = Int32)]
Same object: True
```

Only one `SELECT` was sent. The second `FindAsync` looked in the context first, found item two already tracked, and returned it without asking the database. And yes, it’s the same object. Within one context, one row is always one object, so a change made through one variable is visible through the other. That’s specific to `FindAsync`. A query with `Where`, or `FirstOrDefaultAsync`, always asks the database. It’s one more reason each request gets its own context: a context that lived for hours would keep answering from its memory, with old values.

### Experiment: add-order

{{code 23/EfLab/Program.cs 236-242}}

Adding related objects together. A new order, for Dan. Line 238: add a line to its `Lines` list, for menu item two, quantity one, without any order id: the order doesn’t have an id yet. Line 239: add only the order. Then save, and print both ids.

### One Add saved the order and its line

```text
$ dotnet run -- add-order
SQL> INSERT INTO "Orders" ("Customer", "OrderedOn")
     VALUES (@p0, @p1)
     RETURNING "Id";
     parameters: [@p0='?' (Size = 3), @p1='?' (DbType = Date)]
SQL> INSERT INTO "OrderLines" ("MenuItemId", "OrderId", "Quantity")
     VALUES (@p2, @p3, @p4)
     RETURNING "Id";
     parameters: [@p2='?' (DbType = Int32), @p3='?' (DbType = Int32), @p4='?' (DbType =
       Int32)]
Order 31; its line's OrderId: 31
```

Two inserts. First the order, returning its id. Then the order line, with `OrderId` as a parameter. EF Core saw that the line belongs to the order, through the navigation property, inserted the order first, took its new id, 31, and put it into the line’s foreign key. Both ids are 31. In the last chapter, you’d have inserted the order, asked for `last_insert_rowid()`, and used it in the second insert, in the right order, inside a transaction. Here, one save did all of that.

### Experiment: bulk

{{code 23/EfLab/Program.cs 187-193}}

Sometimes you want to change many rows at once, without loading them. `ExecuteUpdateAsync`, like `MarkDoneAsync` in TaskFlow. Here: every drink gets 20 cents more expensive. `SetProperty` sets `PriceCents` to `PriceCents + 20`.

### ExecuteUpdateAsync: one UPDATE, no loading

```text
$ dotnet run -- bulk
SQL> UPDATE "MenuItems" AS "m"
     SET "PriceCents" = "m"."PriceCents" + 20
     WHERE "m"."Category" = 'Drink'
     parameters: []
2 rows changed
```

One statement: `UPDATE MenuItems SET PriceCents = PriceCents + 20 WHERE Category = 'Drink'`. Two rows changed, and nothing was loaded into memory, and nothing was tracked. With 10,000 rows, it would still be one statement. One thing to know: `ExecuteUpdateAsync` runs immediately. It doesn’t wait for `SaveChanges`, and it isn’t part of the change tracker. That’s what you want for a single action, like marking a task done. There’s an `ExecuteDeleteAsync` too, for deleting many rows the same way.

### Experiment: update-detached

{{code 23/EfLab/Program.cs 256-261}}

And a trap. Line 258: a menu item that EF Core didn’t load: we just built it, with id one, and a new price. Line 259: `db.MenuItems.Update`. This tells EF Core: treat this whole object as modified.

### Update() overwrote every column

```text
$ dotnet run -- update-detached
SQL> UPDATE "MenuItems" SET "Category" = @p0, "Name" = @p1, "PriceCents" = @p2
     WHERE "Id" = @p3
     RETURNING 1;
     parameters: [@p3='?' (DbType = Int32), @p0='?' (Size = 5), @p1='?' (Size = 3), @p2='?'
       (DbType = Int32)]
```

The SQL: an `UPDATE` of `MenuItems` that sets `Category`, `Name`, and `PriceCents`. All three columns, not just the price, because EF Core had no original values to compare with. Whatever the object held went into the row. If our object had left the name empty, the real name would have been overwritten with an empty one. That’s why TaskFlow’s `UpdateAsync` doesn’t build a new object from the form, and call `Update`. It loads the task, tracked, copies the form’s values onto it, and saves, so only real changes are sent, and nothing else can be lost by accident.

### Experiment: bulk-delete

{{code 23/EfLab/Program.cs 305-310}}

And there’s a version for deleting. `ExecuteDeleteAsync`: delete every order line belonging to an order placed by Ben. Notice that the `Where` uses the navigation property, `l.Order!.Customer`. The exclamation mark tells the compiler we know `Order` isn’t null here.

### ExecuteDeleteAsync: one DELETE, with a join

```text
$ dotnet run -- bulk-delete
SQL> DELETE FROM "OrderLines" AS "o"
     WHERE "o"."Id" IN (
     SELECT "o0"."Id"
     FROM "OrderLines" AS "o0"
     INNER JOIN "Orders" AS "o1" ON "o0"."OrderId" = "o1"."Id"
     WHERE "o1"."Customer" = 'Ben'
     )
     parameters: []
30 order lines deleted
```

One statement: `DELETE FROM OrderLines`, where the id is in a subquery, which joins order lines to orders, where customer is Ben. The navigation property became an `INNER JOIN`. 30 order lines deleted: Ben’s 15 orders, with two lines each. Powerful, and therefore dangerous. Like a `DELETE` in sqlite3, there’s no undo, and a mistake in the `WHERE` clause deletes the wrong rows. Test it on sample data, and read the SQL first. In the next chapter, TaskFlow deletes one task at a time, with a confirmation page.

### Saving changes: what to remember

- Add, change a property, Remove… then SaveChangesAsync.
- Only tracked objects are saved (not AsNoTracking ones).
- UPDATE sends only the changed columns.
- `Update(obj)` on an object you built overwrites every column.
- ExecuteUpdate / ExecuteDelete: one statement, immediately.
- SaveChanges is one transaction; BeginTransaction for several.

Let’s collect what you’ve learned about saving. `Add`, change a property, or `Remove`. Then `SaveChangesAsync`, which sends it all. Only tracked objects are saved. Objects from `AsNoTracking` are ignored. An update sends only the columns that changed. But calling `Update` on an object you built yourself overwrites every column. `ExecuteUpdateAsync` and `ExecuteDeleteAsync` change many rows in one statement, immediately, without tracking. And `SaveChanges` is one transaction. For several saves that belong together, begin your own.

[Write it here and check it](practice.md#save-changes){ .btn }

{{sim tracker}}
