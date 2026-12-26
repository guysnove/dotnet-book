// Money: why prices use decimal, not double.
double d = 0.1 + 0.2;
decimal m = 0.1m + 0.2m;
Console.WriteLine($"double:  0.1 + 0.2 = {d}");
Console.WriteLine($"decimal: 0.1 + 0.2 = {m}");
Console.WriteLine($"Is the double exactly 0.3? {d == 0.3}");
Console.WriteLine($"Is the decimal exactly 0.3? {m == 0.3m}");

int big = int.MaxValue;
big = big + 1;
Console.WriteLine($"int.MaxValue + 1 = {big}");
