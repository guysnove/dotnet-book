// Encapsulation: an Order controls its own lines and total.
Order order = new Order(42);
order.AddLine("Coffee", 2, 2.20m);
order.AddLine("Cake", 1, 3.75m);
order.AddLine("Coffee", 1, 2.20m);

Console.WriteLine($"Order {order.Number}: {order.LineCount} lines, total {order.Total:F2}");

try
{
    order.AddLine("Tea", 0, 1.80m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Refused: {ex.Message}");
}

class Order
{
    private readonly List<(string Item, int Quantity, decimal UnitPrice)> lines = new();

    public int Number { get; }
    public int LineCount => lines.Count;
    public decimal Total => lines.Sum(l => l.Quantity * l.UnitPrice);

    public Order(int number)
    {
        Number = number;
    }

    public void AddLine(string item, int quantity, decimal unitPrice)
    {
        if (quantity < 1) throw new ArgumentException("Quantity must be at least 1.");
        lines.Add((item, quantity, unitPrice));
    }
}
