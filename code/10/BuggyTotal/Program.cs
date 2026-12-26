// BuggyTotal: the total should be 14.10, but it isn't. Let's debug it.
decimal[] lines = { 6.60m, 7.50m };
decimal total = OrderTotal(lines);
Console.WriteLine($"Total: {total:F2}");

static decimal OrderTotal(decimal[] amounts)
{
    decimal total = 0m;
    for (int i = 1; i < amounts.Length; i++)
    {
        total += amounts[i];
    }
    return total;
}
