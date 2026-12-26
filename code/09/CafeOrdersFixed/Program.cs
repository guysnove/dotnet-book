// CafeOrdersFixed: CafeOrders, with 'close' in the middle of an order fixed.
Dictionary<string, decimal> menu = new Dictionary<string, decimal>
{
    ["coffee"] = 2.20m,
    ["cake"] = 3.75m,
    ["tea"] = 1.80m
};
List<decimal> dayOrders = new List<decimal>();
bool closing = false;

Console.WriteLine("Sunny Cafe. Menu: " + string.Join(", ", menu.Keys));

while (true)
{
    Console.WriteLine($"Customer {dayOrders.Count + 1} (type 'done' to finish the order, 'close' to end the day)");
    List<(string Item, int Quantity)> order = new List<(string Item, int Quantity)>();

    string item = ReadItem(menu);
    if (item == "close") break;
    while (item != "done")
    {
        int quantity = ReadInt($"  how many {item}? ", 1, 20);
        order.Add((item, quantity));
        item = ReadItem(menu);
        if (item == "close") { closing = true; item = "done"; }
    }

    if (order.Count > 0)
    {
        decimal total = PrintReceipt(order, menu);
        dayOrders.Add(total);
    }
    if (closing) break;
}

PrintDayReport(dayOrders);

static string ReadItem(Dictionary<string, decimal> menu)
{
    while (true)
    {
        Console.Write("  item: ");
        string text = (Console.ReadLine() ?? "").Trim().ToLower();
        if (text == "done" || text == "close" || menu.ContainsKey(text)) return text;
        Console.WriteLine($"  Sorry, '{text}' isn't on the menu.");
    }
}

static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max) return value;
        Console.WriteLine($"  Please enter a whole number from {min} to {max}.");
    }
}

static decimal PrintReceipt(List<(string Item, int Quantity)> order, Dictionary<string, decimal> menu)
{
    decimal total = 0m;
    foreach ((string item, int quantity) in order)
    {
        decimal line = quantity * menu[item];
        Console.WriteLine($"    {quantity,2} x {item,-7} {line,7:F2}");
        total += line;
    }
    Console.WriteLine($"    Total:       {total,7:F2}");
    return total;
}

static void PrintDayReport(List<decimal> orders)
{
    Console.WriteLine("=== End of day ===");
    if (orders.Count == 0)
    {
        Console.WriteLine("No orders today.");
        return;
    }
    for (int i = 0; i < orders.Count; i++)
    {
        Console.WriteLine($"  Order {i + 1}: {orders[i],7:F2}");
    }
    Console.WriteLine($"  {orders.Count} orders, takings {orders.Sum():F2}, average {orders.Average():F2}, biggest {orders.Max():F2}");
}
