// StackTraces: reading where an exception came from.
Console.WriteLine("Printing the receipt...");
PrintReceipt(new List<string> { "coffee", "cake" });

static void PrintReceipt(List<string> items)
{
    foreach (string item in items)
    {
        Console.WriteLine($"  {item}: {PriceOf(item):F2}");
    }
}

static decimal PriceOf(string item)
{
    Dictionary<string, decimal> menu = new Dictionary<string, decimal> { ["coffee"] = 2.20m };
    return menu[item];
}
