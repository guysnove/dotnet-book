namespace CafeClassesBug.Models;

public class Menu
{
    private readonly Dictionary<string, MenuItem> items = new(StringComparer.OrdinalIgnoreCase);

    public void Add(MenuItem item) => items[item.Name] = item;

    public bool TryFind(string name, out MenuItem? item) => items.TryGetValue(name.Trim(), out item);

    public IEnumerable<string> Names => items.Keys;
}
