// NullWarnings: the compiler warns before the crash happens.
MenuItem? special = FindSpecial("monday");
Console.WriteLine(special.Name);

static MenuItem? FindSpecial(string day) => day == "friday" ? new MenuItem { Name = "Fish cake" } : null;

class MenuItem
{
    public string Name { get; set; } = "";
}
