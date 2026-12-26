// DayTill: Sunny Cafe's till for a whole day (the case study).
const decimal CoffeePrice = 2.20m;
const decimal CakePrice = 3.75m;

int customers = 0;
int coffeesSold = 0;
int cakesSold = 0;
decimal takings = 0m;
decimal biggestOrder = 0m;
bool open = true;

Console.WriteLine("Sunny Cafe - till open. Type 'close' instead of a number to end the day.");

while (open)
{
    Console.WriteLine($"Customer {customers + 1}:");
    int coffees = -1;
    int cakes = -1;

    while (coffees < 0)
    {
        Console.Write("  coffees: ");
        string text = (Console.ReadLine() ?? "").Trim().ToLower();
        if (text == "close") { open = false; break; }
        if (!int.TryParse(text, out coffees) || coffees < 0)
        {
            Console.WriteLine("  Please type a whole number of 0 or more.");
            coffees = -1;
        }
    }
    if (!open) { break; }

    while (cakes < 0)
    {
        Console.Write("  cakes: ");
        if (!int.TryParse(Console.ReadLine(), out cakes) || cakes < 0)
        {
            Console.WriteLine("  Please type a whole number of 0 or more.");
            cakes = -1;
        }
    }

    decimal order = coffees * CoffeePrice + cakes * CakePrice;
    if (order == 0)
    {
        Console.WriteLine("  Nothing ordered.");
        continue;
    }

    customers++;
    coffeesSold += coffees;
    cakesSold += cakes;
    takings += order;
    if (order > biggestOrder) { biggestOrder = order; }
    Console.WriteLine($"  Order: EUR {order:F2}   (takings so far: EUR {takings:F2})");
}

Console.WriteLine("=== End of day ===");
Console.WriteLine($"Customers: {customers}");
Console.WriteLine($"Sold: {coffeesSold} coffees, {cakesSold} cakes");
Console.WriteLine($"Takings: EUR {takings:F2}");
if (customers > 0)
{
    Console.WriteLine($"Average order: EUR {takings / customers:F2}   Biggest: EUR {biggestOrder:F2}");
}
