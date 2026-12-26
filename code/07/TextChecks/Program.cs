// TextChecks: decisions about text that people type.
Console.Write("Your name: ");
string? name = Console.ReadLine();

if (string.IsNullOrWhiteSpace(name))
{
    Console.WriteLine("You didn't type a name.");
    return;
}

name = name.Trim();

if (name.Length > 20)
{
    Console.WriteLine("That name is too long for the receipt.");
}
else if (name.Equals("admin", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("That name is reserved.");
}
else if (name.StartsWith("Dr", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine($"Welcome, {name}. Nice to see a doctor here!");
}
else
{
    Console.WriteLine($"Welcome, {name}!");
}
