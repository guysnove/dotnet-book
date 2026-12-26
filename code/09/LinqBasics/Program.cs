// LinqBasics: asking questions about a collection.
List<decimal> orders = new List<decimal> { 12.50m, 8.15m, 24.45m, 3.75m, 17.40m };

Console.WriteLine($"Count: {orders.Count()}  Sum: {orders.Sum()}  Average: {orders.Average():F2}");
Console.WriteLine($"Biggest: {orders.Max()}  Smallest: {orders.Min()}");

List<decimal> big = orders.Where(o => o > 10).ToList();
Console.WriteLine($"Orders over 10: {string.Join(", ", big)}");

List<decimal> sorted = orders.OrderByDescending(o => o).ToList();
Console.WriteLine($"Biggest first: {string.Join(", ", sorted)}");

Console.WriteLine($"Any over 20? {orders.Any(o => o > 20)}");
Console.WriteLine($"First over 15: {orders.First(o => o > 15)}");

List<string> labels = orders.Select(o => $"EUR {o:F2}").ToList();
Console.WriteLine(string.Join(" | ", labels));
