// LinqPreview: loops you'll write less often later in the course.
decimal[] orders = { 12.50m, 8.15m, 24.45m };

decimal total = 0m;
foreach (decimal o in orders) { total += o; }
Console.WriteLine($"With a loop: {total}");

Console.WriteLine($"With LINQ:   {orders.Sum()}  (count {orders.Count()}, max {orders.Max()})");
