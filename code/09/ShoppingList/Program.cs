// ShoppingList: the chapter challenge - a menu-driven list with methods.
List<string> items = new List<string>();

while (true)
{
    int choice = ReadInt("1) Add  2) Remove  3) Show  0) Quit: ", 0, 3);
    if (choice == 0) break;

    switch (choice)
    {
        case 1:
            string item = ReadText("Item to add: ");
            items.Add(item);
            break;
        case 2:
            Show(items);
            if (items.Count > 0)
            {
                int n = ReadInt("Number to remove: ", 1, items.Count);
                Console.WriteLine($"  Removed {items[n - 1]}");
                items.RemoveAt(n - 1);
            }
            break;
        case 3:
            Show(items);
            break;
    }
}
Console.WriteLine($"Goodbye! {items.Count} item(s) on your list.");

static void Show(List<string> list)
{
    if (list.Count == 0)
    {
        Console.WriteLine("  (the list is empty)");
        return;
    }
    for (int i = 0; i < list.Count; i++)
    {
        Console.WriteLine($"  {i + 1}. {list[i]}");
    }
}

static string ReadText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string text = (Console.ReadLine() ?? "").Trim();
        if (text != "") return text;
        Console.WriteLine("  Please type something.");
    }
}

static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
        {
            return value;
        }
        Console.WriteLine($"  Please enter a whole number from {min} to {max}.");
    }
}
