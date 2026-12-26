// LinqChains: combining Where, OrderBy and Select.
List<(string Item, decimal Price)> menu = new List<(string Item, decimal Price)>
{
    ("coffee", 2.20m), ("cake", 3.75m), ("tea", 1.80m), ("juice", 2.90m), ("muffin", 2.50m)
};

List<string> cheapFirst = menu
    .Where(m => m.Price < 3.00m)
    .OrderBy(m => m.Price)
    .Select(m => $"{m.Item} ({m.Price:F2})")
    .ToList();

Console.WriteLine("Under 3 euros, cheapest first:");
foreach (string s in cheapFirst) Console.WriteLine($"  {s}");

Console.WriteLine($"Items starting with c: {menu.Count(m => m.Item.StartsWith("c"))}");
Console.WriteLine($"Most expensive: {menu.OrderByDescending(m => m.Price).First().Item}");
