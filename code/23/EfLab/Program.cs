using EfLab.Data;
using Microsoft.EntityFrameworkCore;

// Usage: dotnet run -- <experiment>
string experiment = args.Length > 0 ? args[0] : "create";

// Every experiment starts from a fresh database with the same sample data.
await using (var setup = new CafeContext())
{
    await setup.Database.EnsureDeletedAsync();
    await setup.Database.EnsureCreatedAsync();          // creates the tables from the model
    setup.MenuItems.AddRange(
        new MenuItem { Name = "Tea", Category = "Drink", PriceCents = 180 },
        new MenuItem { Name = "Coffee", Category = "Drink", PriceCents = 220 },
        new MenuItem { Name = "Lemon tart", Category = "Cake", PriceCents = 375 });
    await setup.SaveChangesAsync();
    for (int i = 1; i <= 30; i++)                        // 30 orders, 2 lines each
    {
        setup.Orders.Add(new Order
        {
            Customer = i % 2 == 0 ? "Ana" : "Ben",
            OrderedOn = new DateOnly(2026, 11, 1).AddDays(i % 7),
            Lines =
            {
                new OrderLine { MenuItemId = 1, Quantity = 1 },
                new OrderLine { MenuItemId = 3, Quantity = i % 3 + 1 },
            },
        });
    }
    await setup.SaveChangesAsync();
}
CafeContext.CommandCount = 0;
CafeContext.ShowSql = true;
await using var db = new CafeContext();

switch (experiment)
{
    case "query":
        // LINQ in C#; EF turns it into SQL.
        var cheapDrinks = await db.MenuItems
            .Where(m => m.Category == "Drink" && m.PriceCents < 250)
            .OrderBy(m => m.PriceCents)
            .ToListAsync();
        foreach (var m in cheapDrinks) Console.WriteLine($"{m.Name}: {m.PriceCents}");
        break;

    case "query-variable":
        // The same query, with the values in variables: now they travel as parameters.
        string category = "Drink";
        int maxPrice = 250;
        var drinks = await db.MenuItems
            .Where(m => m.Category == category && m.PriceCents < maxPrice)
            .ToListAsync();
        Console.WriteLine($"{drinks.Count} drinks");
        break;

    case "contains":
        // Contains: case-sensitive in SQLite. ToLower on both sides: not.
        var exact = await db.MenuItems.Where(m => m.Name.Contains("t"))
                                      .Select(m => m.Name).ToListAsync();
        var anyCase = await db.MenuItems.Where(m => m.Name.ToLower().Contains("t"))
                                        .Select(m => m.Name).ToListAsync();
        Console.WriteLine($"Contains(\"t\"):           {string.Join(", ", exact)}");
        Console.WriteLine($"ToLower().Contains(\"t\"): {string.Join(", ", anyCase)}");
        break;

    case "add":
        var flatWhite = new MenuItem { Name = "Flat white", Category = "Drink", PriceCents = 260 };
        db.MenuItems.Add(flatWhite);
        Console.WriteLine($"Before SaveChanges: Id = {flatWhite.Id}");
        await db.SaveChangesAsync();
        Console.WriteLine($"After SaveChanges:  Id = {flatWhite.Id}");
        break;

    case "track":
        var tea = await db.MenuItems.SingleAsync(m => m.Name == "Tea");
        tea.PriceCents = 190;                            // just a C# change...
        Console.WriteLine(db.ChangeTracker.DebugView.LongView);
        await db.SaveChangesAsync();                     // ...until SaveChanges
        break;

    case "forgot-save":
        var coffee = await db.MenuItems.SingleAsync(m => m.Name == "Coffee");
        coffee.PriceCents = 999;                         // changed, but never saved
        await using (var other = new CafeContext())
        {
            var again = await other.MenuItems.SingleAsync(m => m.Name == "Coffee");
            Console.WriteLine($"In this context: {coffee.PriceCents}. "
                              + $"In the database: {again.PriceCents}.");
        }
        break;

    case "n-plus-one":
        // The slow way: one query for the orders, then one more for each order's lines.
        var orders = await db.Orders.ToListAsync();
        CafeContext.ShowSql = false;
        int lines = 0;
        foreach (var order in orders)
        {
            lines += await db.OrderLines.CountAsync(l => l.OrderId == order.Id);
        }
        Console.WriteLine($"{orders.Count} orders, {lines} lines, "
                          + $"{CafeContext.CommandCount} SQL commands");
        break;

    case "include":
        // The fast way: Include loads the lines together with the orders.
        var withLines = await db.Orders.Include(o => o.Lines).ToListAsync();
        int lineCount = withLines.Sum(o => o.Lines.Count);
        Console.WriteLine($"{withLines.Count} orders, {lineCount} lines, "
                          + $"{CafeContext.CommandCount} SQL command(s)");
        break;

    case "project":
        // Only what the page needs: a projection with Select.
        var totals = await db.Orders
            .Where(o => o.Customer == "Ana")
            .OrderBy(o => o.Id)
            .Select(o => new
            {
                o.Id,
                Total = o.Lines.Sum(l => l.Quantity * l.MenuItem!.PriceCents),
            })
            .Take(3)
            .ToListAsync();
        foreach (var t in totals) Console.WriteLine($"Order {t.Id}: {t.Total / 100.0:0.00}");
        break;

    case "foreign-key":
        db.OrderLines.Add(new OrderLine { OrderId = 999, MenuItemId = 1, Quantity = 1 });
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Refused: {ex.InnerException?.Message}");
        }
        break;

    case "all-or-nothing":
        db.Orders.Add(new Order
        {
            Customer = "Cleo",
            OrderedOn = new DateOnly(2026, 11, 7),
            Lines =
            {
                new OrderLine { MenuItemId = 1, Quantity = 2 },
                new OrderLine { MenuItemId = 2, Quantity = 0 },     // not allowed
            },
        });
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Refused: {ex.InnerException?.Message}");
        }
        await using (var check = new CafeContext())
        {
            CafeContext.ShowSql = false;
            int cleo = await check.Orders.CountAsync(o => o.Customer == "Cleo");
            Console.WriteLine($"Orders for Cleo: {cleo}");
        }
        break;

    case "raw-sql":
        string search = "x' OR '1'='1";
        var found = await db.MenuItems
            .FromSql($"SELECT * FROM MenuItems WHERE Name = {search}")
            .ToListAsync();
        Console.WriteLine($"Found {found.Count} items");
        break;

    case "to-query-string":
        CafeContext.ShowSql = false;
        var query = db.Orders.Where(o => o.Customer == "Ana")
                             .OrderByDescending(o => o.OrderedOn)
                             .Take(5);
        Console.WriteLine(query.ToQueryString());
        break;

    case "remove":
        var cake = new MenuItem { Name = "Banana bread", Category = "Cake", PriceCents = 320 };
        db.MenuItems.Add(cake);
        await db.SaveChangesAsync();
        db.MenuItems.Remove(cake);                       // marked Deleted...
        await db.SaveChangesAsync();                     // ...DELETE sent here
        Console.WriteLine($"Menu items now: {await db.MenuItems.CountAsync()}");
        break;

    case "bulk":
        // One UPDATE for many rows, without loading them first.
        int changed = await db.MenuItems
            .Where(m => m.Category == "Drink")
            .ExecuteUpdateAsync(set => set.SetProperty(m => m.PriceCents, m => m.PriceCents + 20));
        Console.WriteLine($"{changed} rows changed");
        break;

    case "find-twice":
        var first = await db.MenuItems.FindAsync(2);     // asks the database
        var second = await db.MenuItems.FindAsync(2);    // already tracked: no SQL
        Console.WriteLine($"Same object: {ReferenceEquals(first, second)}");
        break;

    case "no-include":
        // Without Include, the navigation property is simply empty.
        var firstOrder = await db.Orders.FirstAsync();
        Console.WriteLine($"Order {firstOrder.Id} has {firstOrder.Lines.Count} lines loaded");
        break;

    case "page":
        // Page 2 of the orders, 5 per page.
        int pageNumber = 2, pageSize = 5;
        var page = await db.Orders.OrderBy(o => o.Id)
                                  .Skip((pageNumber - 1) * pageSize)
                                  .Take(pageSize)
                                  .Select(o => o.Id)
                                  .ToListAsync();
        Console.WriteLine($"Page {pageNumber}: orders {string.Join(", ", page)}");
        break;

    case "aggregates":
        int count = await db.Orders.CountAsync(o => o.Customer == "Ana");
        bool anyCake = await db.MenuItems.AnyAsync(m => m.Category == "Cake");
        int sold = await db.OrderLines.SumAsync(l => l.Quantity);
        Console.WriteLine($"Ana's orders: {count}. Any cake: {anyCake}. Items sold: {sold}.");
        break;

    case "untranslatable":
        try
        {
            var odd = await db.MenuItems.Where(m => Rules.IsCheap(m)).ToListAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
        break;

    case "add-order":
        var newOrder = new Order { Customer = "Dan", OrderedOn = new DateOnly(2026, 11, 8) };
        newOrder.Lines.Add(new OrderLine { MenuItemId = 2, Quantity = 1 });
        db.Orders.Add(newOrder);                         // the line is added with it
        await db.SaveChangesAsync();
        Console.WriteLine($"Order {newOrder.Id}; its line's OrderId: {newOrder.Lines[0].OrderId}");
        break;

    case "sensitive":
        // A context that also logs parameter VALUES (never in production).
        await using (var loud = new CafeContext(sensitiveLogging: true))
        {
            int limit = 300;
            var expensive = await loud.MenuItems.Where(m => m.PriceCents > limit)
                                              .Select(m => m.Name)
                                              .ToListAsync();
            Console.WriteLine(string.Join(", ", expensive));
        }
        break;

    case "update-detached":
        // An object EF Core didn't load: Update marks EVERY property as changed.
        var detached = new MenuItem { Id = 1, Name = "Tea", Category = "Drink", PriceCents = 200 };
        db.MenuItems.Update(detached);
        await db.SaveChangesAsync();
        break;

    case "no-tracking":
        // AsNoTracking: read-only objects. Changing one does nothing.
        var readOnly = await db.MenuItems.AsNoTracking().SingleAsync(m => m.Name == "Tea");
        readOnly.PriceCents = 500;
        int saved = await db.SaveChangesAsync();         // returns how many rows it wrote
        Console.WriteLine($"Rows written: {saved}");
        break;

    case "single":
        // Single: exactly one, or an exception. First: the first one, or an exception if none.
        var firstDrink = await db.MenuItems.Where(m => m.Category == "Drink").FirstAsync();
        Console.WriteLine($"First drink: {firstDrink.Name}");
        try
        {
            var onlyDrink = await db.MenuItems.SingleAsync(m => m.Category == "Drink");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Single: {ex.Message}");
        }
        var none = await db.MenuItems.FirstOrDefaultAsync(m => m.Category == "Soup");
        Console.WriteLine($"FirstOrDefault for Soup: {(none == null ? "null" : none.Name)}");
        break;

    case "transaction":
        // Two SaveChanges in one transaction of our own: both, or neither.
        await using (var transaction = await db.Database.BeginTransactionAsync())
        {
            db.MenuItems.Add(new MenuItem { Name = "Scone", Category = "Cake", PriceCents = 280 });
            await db.SaveChangesAsync();
            db.Orders.Add(new Order { Customer = "Eve", OrderedOn = new DateOnly(2026, 11, 8) });
            await db.SaveChangesAsync();
            await transaction.RollbackAsync();           // changed our mind: undo both
        }
        await using (var check = new CafeContext())
        {
            bool scone = await check.MenuItems.AnyAsync(m => m.Name == "Scone");
            bool eve = await check.Orders.AnyAsync(o => o.Customer == "Eve");
            Console.WriteLine($"Scone saved: {scone}. Eve's order saved: {eve}.");
        }
        break;

    case "bulk-delete":
        // ExecuteDeleteAsync: one DELETE for many rows. Here: Ben's orders' lines.
        int deleted = await db.OrderLines
            .Where(l => l.Order!.Customer == "Ben")
            .ExecuteDeleteAsync();
        Console.WriteLine($"{deleted} order lines deleted");
        break;
}

// Used by "untranslatable": ordinary C#, which EF Core can't turn into SQL.
static class Rules
{
    public static bool IsCheap(MenuItem item) => item.PriceCents < 250;
}
