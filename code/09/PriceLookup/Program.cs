// PriceLookup: Exercise 4 - a price method backed by a dictionary.
Dictionary<string, decimal> menu = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
{
    ["coffee"] = 2.20m, ["cake"] = 3.75m, ["tea"] = 1.80m
};

Console.WriteLine(Describe(menu, "Coffee", 2));
Console.WriteLine(Describe(menu, "tea", 3));
Console.WriteLine(Describe(menu, "muffin", 1));

static string Describe(Dictionary<string, decimal> menu, string item, int quantity)
{
    if (!menu.TryGetValue(item, out decimal price))
    {
        return $"'{item}' is not on the menu";
    }
    return $"{quantity} x {item.ToLower()} = EUR {quantity * price:F2}";
}
