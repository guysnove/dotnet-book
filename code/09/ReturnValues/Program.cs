// ReturnValues: methods that calculate and give back an answer.
decimal coffee = LineTotal(3, 2.20m);
decimal cake = LineTotal(2, 3.75m);
decimal subtotal = coffee + cake;

Console.WriteLine($"Coffee: {coffee:F2}");
Console.WriteLine($"Cake:   {cake:F2}");
Console.WriteLine($"VAT:    {Vat(subtotal):F2}");
Console.WriteLine($"Total:  {subtotal + Vat(subtotal):F2}");
Console.WriteLine($"2026 is a leap year? {IsLeapYear(2026)}");

static decimal LineTotal(int quantity, decimal price)
{
    return quantity * price;
}

static decimal Vat(decimal amount) => Math.Round(amount * 0.23m, 2);

static bool IsLeapYear(int year)
{
    if (year % 400 == 0) return true;
    if (year % 100 == 0) return false;
    return year % 4 == 0;
}
