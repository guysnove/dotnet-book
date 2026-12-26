// InitOnly: properties that can only be set while the object is created.
Settings s = new Settings { ShopName = "Sunny Cafe", Tables = 12 };
Console.WriteLine($"{s.ShopName} has {s.Tables} tables, VAT {s.VatRate:P0}");

class Settings
{
    public required string ShopName { get; init; }
    public int Tables { get; init; } = 8;
    public decimal VatRate { get; init; } = 0.23m;
}
