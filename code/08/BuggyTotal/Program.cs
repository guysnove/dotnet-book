// BuggyTotal: the total is wrong. Printing each step shows why.
decimal[] orders = { 12.50m, 8.15m, 24.45m };

foreach (decimal order in orders)
{
    decimal total = 0m;
    total += order;
    Console.WriteLine($"  after {order,6:F2}: total = {total:F2}");
}
