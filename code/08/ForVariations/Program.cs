// ForVariations: counting in different ways.
Console.Write("Up by 1:    ");
for (int i = 0; i < 5; i++) { Console.Write($"{i} "); }
Console.WriteLine();

Console.Write("Up by 5:    ");
for (int i = 0; i <= 20; i += 5) { Console.Write($"{i} "); }
Console.WriteLine();

Console.Write("Down by 1:  ");
for (int i = 5; i >= 1; i--) { Console.Write($"{i} "); }
Console.WriteLine();

Console.Write("Never runs: ");
for (int i = 10; i < 5; i++) { Console.Write($"{i} "); }
Console.WriteLine("(nothing)");
