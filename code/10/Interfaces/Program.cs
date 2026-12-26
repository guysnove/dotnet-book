// Interfaces: a promise that different classes can keep in their own way.
List<IDiscount> discounts = new List<IDiscount>
{
    new NoDiscount(),
    new PercentDiscount(10),
    new FixedDiscount(1.00m)
};

decimal subtotal = 24.45m;
foreach (IDiscount d in discounts)
{
    Console.WriteLine($"{d.Name,-15} {d.Apply(subtotal),7:F2}");
}

interface IDiscount
{
    string Name { get; }
    decimal Apply(decimal amount);
}

class NoDiscount : IDiscount
{
    public string Name => "No discount";
    public decimal Apply(decimal amount) => amount;
}

class PercentDiscount : IDiscount
{
    private readonly decimal percent;
    public PercentDiscount(decimal percent) { this.percent = percent; }
    public string Name => $"{percent}% off";
    public decimal Apply(decimal amount) => amount - Math.Round(amount * percent / 100, 2);
}

class FixedDiscount : IDiscount
{
    private readonly decimal off;
    public FixedDiscount(decimal off) { this.off = off; }
    public string Name => $"EUR {off:F2} off";
    public decimal Apply(decimal amount) => Math.Max(0, amount - off);
}
