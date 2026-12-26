// PhoneBook: Exercise 3 - a Dictionary from names to phone numbers.
Dictionary<string, string> phones = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    ["Ana"] = "+351 912 000 001",
    ["Ben"] = "+351 912 000 002",
    ["Carla"] = "+351 912 000 003"
};

while (true)
{
    Console.Write("Look up a name (Enter to quit): ");
    string name = (Console.ReadLine() ?? "").Trim();
    if (name == "") break;

    if (phones.TryGetValue(name, out string? number))
    {
        Console.WriteLine($"  {name}: {number}");
    }
    else
    {
        Console.Write($"  {name} isn't in the book. Their number (Enter to skip): ");
        string newNumber = (Console.ReadLine() ?? "").Trim();
        if (newNumber != "")
        {
            phones[name] = newNumber;
            Console.WriteLine($"  Saved. The book now has {phones.Count} entries.");
        }
    }
}
