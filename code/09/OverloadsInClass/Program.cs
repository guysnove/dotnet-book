// OverloadsInClass: overloading works for methods inside a class.
Prices.Print(2.2m);
Prices.Print(2.2m, "GBP");
Prices.Print(3, 2.2m);

static class Prices
{
    public static void Print(decimal amount)
    {
        Console.WriteLine($"EUR {amount:F2}");
    }

    public static void Print(decimal amount, string currency)
    {
        Console.WriteLine($"{currency} {amount:F2}");
    }

    public static void Print(int quantity, decimal unitPrice)
    {
        Console.WriteLine($"{quantity} x {unitPrice:F2} = EUR {quantity * unitPrice:F2}");
    }
}
