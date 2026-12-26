// Inheritance: a Drink and a Food are both kinds of Product.
List<Product> menu = new List<Product>
{
    new Drink("Coffee", 2.20m, 250),
    new Food("Cake", 3.75m, true),
    new Drink("Tea", 1.80m, 300)
};

foreach (Product p in menu)
{
    Console.WriteLine(p.Describe());
}

class Product
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public virtual string Describe() => $"{Name}: EUR {Price:F2}";
}

class Drink : Product
{
    public int Millilitres { get; }

    public Drink(string name, decimal price, int ml) : base(name, price)
    {
        Millilitres = ml;
    }

    public override string Describe() => $"{base.Describe()} ({Millilitres} ml)";
}

class Food : Product
{
    public bool IsVegetarian { get; }

    public Food(string name, decimal price, bool vegetarian) : base(name, price)
    {
        IsVegetarian = vegetarian;
    }

    public override string Describe() => $"{base.Describe()}{(IsVegetarian ? " (V)" : "")}";
}
