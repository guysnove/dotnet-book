// StaticClass: a class that only holds helpers, never objects.
Console.WriteLine($"Net 10.00 -> gross {Tax.AddVat(10.00m):F2}");
Console.WriteLine($"Gross 12.30 -> VAT part {Tax.VatPart(12.30m):F2}");
Console.WriteLine($"The rate is {Tax.Rate:P0}");

static class Tax
{
    public const decimal Rate = 0.23m;

    public static decimal AddVat(decimal net) => Math.Round(net * (1 + Rate), 2);

    public static decimal VatPart(decimal gross) => Math.Round(gross - gross / (1 + Rate), 2);
}
