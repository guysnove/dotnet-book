// RemoveWithLinq: build a new list instead of removing inside foreach.
List<int> quantities = new List<int> { 2, 0, 3, 0, 1 };
List<int> kept = quantities.Where(q => q != 0).ToList();
Console.WriteLine($"Before: {string.Join(", ", quantities)}");
Console.WriteLine($"After:  {string.Join(", ", kept)}");

quantities.RemoveAll(q => q == 0);
Console.WriteLine($"RemoveAll: {string.Join(", ", quantities)}");
