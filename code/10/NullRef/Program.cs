// NullRef: a variable that refers to no object at all.
MenuItem? special = FindSpecial("monday");
Console.WriteLine($"Found a special? {special is not null}");
Console.WriteLine($"Safe: {special?.Name ?? "no special today"}");
Console.WriteLine($"Unsafe: {special!.Name}");

static MenuItem? FindSpecial(string day) => day == "friday" ? new MenuItem { Name = "Fish cake" } : null;

class MenuItem
{
    public string Name { get; set; } = "";
}
