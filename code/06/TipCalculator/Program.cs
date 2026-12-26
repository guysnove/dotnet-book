// TipCalculator: bill plus tip (Exercise 3).
Console.Write("Bill amount: ");
decimal bill = decimal.Parse(Console.ReadLine() ?? "0");

Console.Write("Tip percentage (for example 10): ");
decimal tipPercent = decimal.Parse(Console.ReadLine() ?? "0");

decimal tip = bill * tipPercent / 100;
decimal total = bill + tip;

Console.WriteLine($"Tip:   {tip:F2}");
Console.WriteLine($"Total: {total:F2}");
