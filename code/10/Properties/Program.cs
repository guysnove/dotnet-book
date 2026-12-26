// Properties: the C# way to expose data, with checks if needed.
MenuItem tea = new MenuItem { Name = "Tea", Price = 1.80m };
Console.WriteLine($"{tea.Name}: {tea.Price:F2}");

tea.Price = 1.95m;
Console.WriteLine($"New price: {tea.Price:F2}");

try
{
    tea.Price = -1m;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Refused: {ex.Message}");
}
Console.WriteLine($"Price is still {tea.Price:F2}");

class MenuItem
{
    private decimal price;

    public string Name { get; set; } = "";

    public decimal Price
    {
        get { return price; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("A price can't be negative.");
            }
            price = value;
        }
    }
}
