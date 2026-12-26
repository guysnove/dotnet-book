// Enums: a type with a fixed set of named values.
Priority p = Priority.High;
Console.WriteLine($"Priority: {p} (stored as {(int)p})");

foreach (Priority level in Enum.GetValues<Priority>())
{
    string colour = level switch
    {
        Priority.High => "red",
        Priority.Medium => "orange",
        _ => "grey"
    };
    Console.WriteLine($"  {level,-6} -> {colour}");
}

Console.WriteLine($"Parse \"medium\": {Enum.Parse<Priority>("medium", ignoreCase: true)}");

enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3
}
