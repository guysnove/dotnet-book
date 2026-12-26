namespace CafeDiscounts.Models;

public interface IDiscount
{
    string Name { get; }
    decimal AmountOff(decimal subtotal);
}

public class NoDiscount : IDiscount
{
    public string Name => "No discount";
    public decimal AmountOff(decimal subtotal) => 0m;
}

public class PercentDiscount : IDiscount
{
    private readonly decimal percent;

    public PercentDiscount(string name, decimal percent)
    {
        if (percent is <= 0 or > 100) throw new ArgumentOutOfRangeException(nameof(percent));
        Name = name;
        this.percent = percent;
    }

    public string Name { get; }
    public decimal AmountOff(decimal subtotal) => Math.Round(subtotal * percent / 100, 2, MidpointRounding.AwayFromZero);
}
