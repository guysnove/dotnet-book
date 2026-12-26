// Dictionaries: look up a value by its key.
Dictionary<string, decimal> menu = new Dictionary<string, decimal>
{
    ["coffee"] = 2.20m,
    ["cake"] = 3.75m,
    ["tea"] = 1.80m
};

Console.WriteLine($"Tea costs {menu["tea"]:F2}");
menu["juice"] = 2.90m;
menu["coffee"] = 2.30m;
Console.WriteLine($"The menu has {menu.Count} items.");

foreach (KeyValuePair<string, decimal> entry in menu)
{
    Console.WriteLine($"  {entry.Key,-7} {entry.Value:F2}");
}

string wanted = "muffin";
if (menu.TryGetValue(wanted, out decimal price))
{
    Console.WriteLine($"{wanted}: {price:F2}");
}
else
{
    Console.WriteLine($"Sorry, we don't sell {wanted}.");
}

Console.WriteLine(menu["muffin"]);
