// CafeBillTea: CafeBill with a third product added.
const decimal CoffeePrice = 2.20m;
const decimal CakePrice = 3.75m;
const decimal TeaPrice = 1.80m;
const decimal VatRate = 0.23m;

Console.WriteLine("Sunny Cafe - new order");
Console.Write($"How many coffees (EUR {CoffeePrice:F2} each)? ");
int coffees = int.Parse(Console.ReadLine() ?? "0");

Console.Write($"How many cakes (EUR {CakePrice:F2} each)? ");
int cakes = int.Parse(Console.ReadLine() ?? "0");

Console.Write($"How many teas (EUR {TeaPrice:F2} each)? ");
int teas = int.Parse(Console.ReadLine() ?? "0");

decimal subtotal = coffees * CoffeePrice + cakes * CakePrice + teas * TeaPrice;
decimal vat = Math.Round(subtotal * VatRate, 2);
decimal total = subtotal + vat;
int items = coffees + cakes + teas;

Console.WriteLine();
Console.WriteLine($"{"Coffee",-10}{coffees,4} x {CoffeePrice,6:F2} = {coffees * CoffeePrice,8:F2}");
Console.WriteLine($"{"Cake",-10}{cakes,4} x {CakePrice,6:F2} = {cakes * CakePrice,8:F2}");
Console.WriteLine($"{"Tea",-10}{teas,4} x {TeaPrice,6:F2} = {teas * TeaPrice,8:F2}");
Console.WriteLine(new string('-', 35));
Console.WriteLine($"{"Subtotal",-26}{subtotal,9:F2}");
Console.WriteLine($"{"VAT 23%",-26}{vat,9:F2}");
Console.WriteLine($"{"TOTAL (EUR)",-26}{total,9:F2}");
Console.WriteLine($"{items} items. Thank you!");
