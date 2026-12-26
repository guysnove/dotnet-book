// Questions: asks three questions (Exercise 3, one possible answer).
Console.Write("What's your name? ");
string? name = Console.ReadLine();

Console.Write("What's your favourite food? ");
string? food = Console.ReadLine();

Console.Write("Where would you like to visit? ");
string? place = Console.ReadLine();

Console.WriteLine();
Console.WriteLine($"{name}, I hope you eat {food} in {place} one day.");
Console.WriteLine($"Travel tip: say \"hello\" to the locals in {place}!");
