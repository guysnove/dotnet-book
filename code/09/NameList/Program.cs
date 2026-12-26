// NameList: Exercise 2 - add, remove and sort names in a List.
List<string> names = new List<string>();

while (true)
{
    Console.Write("Name to add (Enter to finish): ");
    string name = (Console.ReadLine() ?? "").Trim();
    if (name == "") break;
    if (names.Contains(name))
    {
        Console.WriteLine($"  {name} is already on the list.");
        continue;
    }
    names.Add(name);
}

Console.Write("Name to remove (Enter to skip): ");
string toRemove = (Console.ReadLine() ?? "").Trim();
if (toRemove != "" && !names.Remove(toRemove))
{
    Console.WriteLine($"  {toRemove} wasn't on the list.");
}

names.Sort();
Console.WriteLine($"{names.Count} name(s):");
for (int i = 0; i < names.Count; i++)
{
    Console.WriteLine($"  {i + 1}. {names[i]}");
}
