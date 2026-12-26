// StringTools: a few things every string can do.
Console.Write("Type a word: ");
string? word = Console.ReadLine();

Console.WriteLine($"Shouting:   {word?.ToUpper()}");
Console.WriteLine($"Whispering: {word?.ToLower()}");
Console.WriteLine($"Tidied:     [{word?.Trim()}]");
Console.WriteLine($"Length:     {word?.Length}");
