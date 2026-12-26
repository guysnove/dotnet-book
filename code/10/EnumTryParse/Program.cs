// EnumTryParse: turning user text into an enum safely.
string[] typed = { "high", "LOW", "urgent", "2" };

foreach (string text in typed)
{
    if (Enum.TryParse(text, ignoreCase: true, out Priority p) && Enum.IsDefined(p))
    {
        Console.WriteLine($"{text,-7} -> {p}");
    }
    else
    {
        Console.WriteLine($"{text,-7} -> not a priority (try Low, Medium or High)");
    }
}

enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3
}
