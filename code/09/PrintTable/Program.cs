// PrintTable: one method that prints any list of items and prices.
List<(string Item, decimal Price)> drinks =
    new List<(string Item, decimal Price)> { ("coffee", 2.20m), ("tea", 1.80m) };
List<(string Item, decimal Price)> food =
    new List<(string Item, decimal Price)> { ("cake", 3.75m), ("muffin", 2.50m), ("toast", 1.90m) };

PrintTable("DRINKS", drinks);
PrintTable("FOOD", food);

static void PrintTable(string heading, List<(string Item, decimal Price)> rows)
{
    Console.WriteLine($"--- {heading} ---");
    foreach ((string item, decimal price) in rows)
    {
        Console.WriteLine($"  {item,-8} {price,5:F2}");
    }
    Console.WriteLine($"  {rows.Count} items, average {rows.Average(r => r.Price):F2}");
}
