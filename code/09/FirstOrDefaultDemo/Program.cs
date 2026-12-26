// FirstOrDefaultDemo: what happens when nothing matches?
List<decimal> orders = new List<decimal> { 12.50m, 8.15m, 24.45m };

decimal maybe = orders.FirstOrDefault(o => o > 100);
Console.WriteLine($"FirstOrDefault(o > 100) = {maybe}");

List<string> names = new List<string> { "Ana", "Ben" };
string? who = names.FirstOrDefault(n => n.StartsWith("Z"));
Console.WriteLine($"FirstOrDefault(starts with Z) is null? {who is null}");

Console.WriteLine($"All under 30? {orders.All(o => o < 30)}");
decimal big = orders.First(o => o > 100);
