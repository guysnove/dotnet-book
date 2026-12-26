// CafeBillMethods: Chapter 6's CafeBill, reorganised into methods.
const decimal CoffeePrice = 2.20m;
const decimal CakePrice = 3.75m;

int coffees = ReadInt("How many coffees? ");
int cakes = ReadInt("How many cakes? ");

decimal subtotal = coffees * CoffeePrice + cakes * CakePrice;
PrintLine("Coffee", coffees, CoffeePrice);
PrintLine("Cake", cakes, CakePrice);
PrintTotals(subtotal);

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 0) return n;
        Console.WriteLine("  Please enter a whole number of 0 or more.");
    }
}

static void PrintLine(string item, int quantity, decimal price)
{
    Console.WriteLine($"{item,-10}{quantity,4} x {price,6:F2} = {quantity * price,8:F2}");
}

static void PrintTotals(decimal subtotal)
{
    decimal vat = Math.Round(subtotal * 0.23m, 2);
    Console.WriteLine(new string('-', 35));
    Console.WriteLine($"{"Subtotal",-26}{subtotal,9:F2}");
    Console.WriteLine($"{"VAT 23%",-26}{vat,9:F2}");
    Console.WriteLine($"{"TOTAL (EUR)",-26}{subtotal + vat,9:F2}");
}
