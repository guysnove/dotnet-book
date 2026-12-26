// Tuples: keeping related values together.
List<(string Item, int Quantity)> order = new List<(string Item, int Quantity)>
{
    ("coffee", 2),
    ("cake", 1),
    ("tea", 3)
};

foreach ((string item, int quantity) in order)
{
    Console.WriteLine($"{quantity} x {item}");
}

(int count, decimal total) = Summarise(new List<decimal> { 12.50m, 8.15m, 24.45m });
Console.WriteLine($"{count} orders, total {total:F2}");

static (int Count, decimal Total) Summarise(List<decimal> amounts)
{
    return (amounts.Count, amounts.Sum());
}
