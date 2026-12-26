namespace EfLab.Data;

// Three entity classes: each becomes a table.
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
    public List<OrderLine> Lines { get; set; } = new();     // navigation: this order's lines
}

public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }                         // foreign key
    public Order? Order { get; set; }                        // navigation back to the order
    public int MenuItemId { get; set; }                      // foreign key
    public MenuItem? MenuItem { get; set; }
    public int Quantity { get; set; }
}
