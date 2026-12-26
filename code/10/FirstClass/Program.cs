// FirstClass: designing your own type with a class.
MenuItem coffee = new MenuItem();
coffee.Name = "Coffee";
coffee.Price = 2.20m;

MenuItem cake = new MenuItem();
cake.Name = "Cake";
cake.Price = 3.75m;

Console.WriteLine($"{coffee.Name} costs {coffee.Price:F2}");
Console.WriteLine($"{cake.Name} costs {cake.Price:F2}");

class MenuItem
{
    public string Name = "";
    public decimal Price;
}
