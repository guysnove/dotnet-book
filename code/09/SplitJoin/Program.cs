// SplitJoin: turning text into a list, and a list into text.
string line = "coffee,cake,tea,coffee";
string[] parts = line.Split(',');
Console.WriteLine($"{parts.Length} parts, the second is {parts[1]}");

List<string> unique = parts.Distinct().ToList();
Console.WriteLine($"Unique: {string.Join(" + ", unique)}");

string sentence = "  learning   C#   is   fun  ";
string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"{words.Length} words: [{string.Join("][", words)}]");
