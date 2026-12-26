// StaticVsInstance: what static really means.
MenuItem a = new MenuItem("Coffee", 2.20m);
MenuItem b = new MenuItem("Tea", 1.80m);

Console.WriteLine($"Instance property: {a.Name}, {b.Name}");
Console.WriteLine($"Static property:   {MenuItem.Created} items created");
Console.WriteLine($"Static method:     {MenuItem.FormatEuro(2.5m)}");

class MenuItem
{
    public static int Created { get; private set; }

    public string Name { get; }
    public decimal Price { get; }

    public MenuItem(string name, decimal price)
    {
        Name = name;
        Price = price;
        Created++;
    }

    public static string FormatEuro(decimal amount) => $"EUR {amount:F2}";
}
