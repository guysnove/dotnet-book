// ArrayMethods: a few useful helpers that work on arrays.
int[] scores = { 72, 95, 45, 88, 67 };

Array.Sort(scores);
Console.WriteLine($"Sorted:  {string.Join(", ", scores)}");

Array.Reverse(scores);
Console.WriteLine($"Reversed: {string.Join(", ", scores)}");

Console.WriteLine($"Index of 88: {Array.IndexOf(scores, 88)}");
Console.WriteLine($"Contains 50? {scores.Contains(50)}");

List<int> asList = scores.ToList();
asList.Add(100);
Console.WriteLine($"As a list, with 100 added: {string.Join(", ", asList)}");
