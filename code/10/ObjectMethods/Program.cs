// ObjectMethods: objects that do things with their own data.
MenuItem cake = new MenuItem("Cake", 3.75m);

Console.WriteLine(cake.Describe());
Console.WriteLine($"With VAT: {cake.PriceWithVat():F2}");
Console.WriteLine($"Cheaper than 3? {cake.IsCheaperThan(3m)}");
Console.WriteLine(cake);

class MenuItem
{
    public string Name { get; }
    public decimal Price { get; }

    public MenuItem(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public string Describe() => $"{Name} costs EUR {Price:F2}";

    public decimal PriceWithVat() => Math.Round(Price * 1.23m, 2);

    public bool IsCheaperThan(decimal limit) => Price < limit;

    public override string ToString() => $"{Name} ({Price:F2})";
}
