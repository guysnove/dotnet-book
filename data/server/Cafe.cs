using Microsoft.EntityFrameworkCore;

// Sunny Café's three classes, and its context, as in EfLab.
public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int PriceCents { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public string Customer { get; set; } = "";
    public DateOnly OrderedOn { get; set; }
    public List<OrderLine> Lines { get; set; } = new();
}

public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }
    public int Quantity { get; set; }
}

public class CafeContext : DbContext
{
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();

    // A database with 5 menu items, and 30 orders with 1 to 3 lines each.
    public static async Task<CafeContext> CreateAsync()
    {
        await using var db = new CafeContext();
        db.MenuItems.AddRange(
            new() { Name = "Tea", Category = "Drink", PriceCents = 180 },
            new() { Name = "Coffee", Category = "Drink", PriceCents = 220 },
            new() { Name = "Lemon tart", Category = "Cake", PriceCents = 375 },
            new() { Name = "Hot chocolate", Category = "Drink", PriceCents = 290 },
            new() { Name = "Tea cake", Category = "Cake", PriceCents = 150 });
        for (int i = 1; i <= 30; i++)
        {
            var order = new Order { Customer = i % 2 == 0 ? "Ana" : "Ben", OrderedOn = new(2026, 11, 1) };
            for (int line = 0; line <= i % 3; line++) order.Lines.Add(new() { MenuItemId = line + 1, Quantity = line + 1 });
            db.Orders.Add(order);
        }
        await db.SaveChangesAsync();
        Db.Sql.Clear();
        return new CafeContext();
    }
}
