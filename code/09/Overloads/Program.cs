// Overloads: several methods with the same name and different parameters.
PrintPrice(2.2m);
PrintPrice(2.2m, "GBP");
PrintPrice(3, 2.2m);

static void PrintPrice(decimal amount)
{
    Console.WriteLine($"EUR {amount:F2}");
}

static void PrintPrice(decimal amount, string currency)
{
    Console.WriteLine($"{currency} {amount:F2}");
}

static void PrintPrice(int quantity, decimal unitPrice)
{
    Console.WriteLine($"{quantity} x {unitPrice:F2} = EUR {quantity * unitPrice:F2}");
}
