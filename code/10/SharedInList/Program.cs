// SharedInList: a list holds references, so one object can appear twice.
Cup cup = new Cup { Owner = "Ana" };
List<Cup> shelf = new List<Cup> { cup, cup, new Cup { Owner = "Ben" } };

shelf[0].Owner = "Carla";

foreach (Cup c in shelf)
{
    Console.WriteLine(c.Owner);
}
Console.WriteLine($"Same object? {ReferenceEquals(shelf[0], shelf[1])}");

class Cup
{
    public string Owner { get; set; } = "";
}
