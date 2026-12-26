List<int> n = new List<int> { 5, 12, 3, 8, 12 };
Console.WriteLine(n.Where(x => x > 4).Count());
Console.WriteLine(string.Join(",", n.OrderBy(x => x)));
Console.WriteLine(string.Join(",", n.Distinct()));
Console.WriteLine(n.Select(x => x * 10).Max());
Console.WriteLine(n.Any(x => x == 7));
