// Sorting: implementing a built-in interface, IComparable<T>.
List<MenuItem> menu = new List<MenuItem>
{
    new MenuItem("Cake", 3.75m),
    new MenuItem("Tea", 1.80m),
    new MenuItem("Coffee", 2.20m)
};

menu.Sort();
Console.WriteLine(string.Join(", ", menu));

class MenuItem : IComparable<MenuItem>
{
    public string Name { get; }
    public decimal Price { get; }
    public MenuItem(string name, decimal price) { Name = name; Price = price; }

    public int CompareTo(MenuItem? other) => other is null ? 1 : Price.CompareTo(other.Price);

    public override string ToString() => $"{Name} {Price:F2}";
}
