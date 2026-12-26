// Constructors: making sure every object starts in a valid state.
MenuItem coffee = new MenuItem("Coffee", 2.20m);
MenuItem water = new MenuItem("Water");

Console.WriteLine($"{coffee.Name}: {coffee.Price:F2}");
Console.WriteLine($"{water.Name}: {water.Price:F2}");

class MenuItem
{
    public string Name { get; }
    public decimal Price { get; }

    public MenuItem(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A name is required.");
        if (price < 0) throw new ArgumentException("A price can't be negative.");
        Name = name;
        Price = price;
    }

    public MenuItem(string name) : this(name, 0m)
    {
    }
}
