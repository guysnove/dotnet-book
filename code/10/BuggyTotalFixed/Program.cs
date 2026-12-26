// BuggyTotalFixed: the loop now starts at index 0, so every line is counted.
decimal[] lines = { 6.60m, 7.50m };
decimal total = OrderTotal(lines);
Console.WriteLine($"Total: {total:F2}");

static decimal OrderTotal(decimal[] amounts)
{
    decimal total = 0m;
    for (int i = 0; i < amounts.Length; i++)
    {
        total += amounts[i];
    }
    return total;
}
