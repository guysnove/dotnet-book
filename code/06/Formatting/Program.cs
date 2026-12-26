// Formatting: controlling how numbers are printed.
decimal price = 3.5m;
double ratio = 2.0 / 3.0;
int visitors = 1234567;

Console.WriteLine($"{price}");
Console.WriteLine($"{price:F2}");
Console.WriteLine($"{ratio}");
Console.WriteLine($"{ratio:F3}");
Console.WriteLine($"{visitors:N0}");
Console.WriteLine($"{0.237:P1}");
Console.WriteLine($"[{"Tea",-8}][{price,8:F2}]");
Console.WriteLine($"Max: {Math.Max(4, 9)}, Sqrt: {Math.Sqrt(16)}, Pow: {Math.Pow(2, 10)}");
