// PriceRise: changing every value in a dictionary.
Dictionary<string, decimal> menu = new Dictionary<string, decimal>
{
    ["coffee"] = 2.20m, ["cake"] = 3.75m, ["tea"] = 1.80m
};

foreach (string item in menu.Keys.ToList())
{
    menu[item] = Math.Round(menu[item] * 1.10m, 2);
}

foreach (var entry in menu)
{
    Console.WriteLine($"{entry.Key,-7} {entry.Value:F2}");
}
