// Nesting: methods calling other methods.
decimal total = OrderTotal(3, 2);
Console.WriteLine($"Order total with VAT: {total:F2}");

static decimal OrderTotal(int coffees, int cakes)
{
    decimal subtotal = LineTotal(coffees, 2.20m) + LineTotal(cakes, 3.75m);
    return subtotal + Vat(subtotal);
}

static decimal LineTotal(int quantity, decimal price) => quantity * price;

static decimal Vat(decimal amount) => Math.Round(amount * 0.23m, 2);
