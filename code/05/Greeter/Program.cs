// Greeter: asks two questions and replies.
Console.Write("What is your name? ");
string? name = Console.ReadLine();

Console.Write("Which city do you live in? ");
string? city = Console.ReadLine();

Console.WriteLine("Hello, " + name + "!");
Console.WriteLine($"So you live in {city}, {name}. Nice!");
Console.WriteLine($"Your name has {name?.Length} letters.");
