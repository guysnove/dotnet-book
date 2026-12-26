// CafeTill: Sunny Cafe's till, now with checks and discounts.
const decimal CoffeePrice = 2.20m;
const decimal CakePrice = 3.75m;
const decimal MemberDiscount = 0.10m;
const decimal BigOrderLimit = 20.00m;

Console.WriteLine("Sunny Cafe - new order");

Console.Write("How many coffees? ");
if (!int.TryParse(Console.ReadLine(), out int coffees) || coffees < 0)
{
    Console.WriteLine("Please enter a whole number of 0 or more.");
    return;
}

Console.Write("How many cakes? ");
if (!int.TryParse(Console.ReadLine(), out int cakes) || cakes < 0)
{
    Console.WriteLine("Please enter a whole number of 0 or more.");
    return;
}

if (coffees + cakes == 0)
{
    Console.WriteLine("Nothing ordered. See you next time!");
    return;
}

Console.Write("Loyalty card? (y/n) ");
bool isMember = (Console.ReadLine() ?? "").Trim().ToLower() == "y";

decimal subtotal = coffees * CoffeePrice + cakes * CakePrice;
decimal discount = 0m;
string reason = "none";

if (isMember)
{
    discount = Math.Round(subtotal * MemberDiscount, 2);
    reason = "loyalty card 10%";
}
else if (subtotal > BigOrderLimit)
{
    discount = 1.00m;
    reason = "big order, EUR 1 off";
}

decimal total = subtotal - discount;

Console.WriteLine($"Subtotal: {subtotal,8:F2}");
Console.WriteLine($"Discount: {discount,8:F2}  ({reason})");
Console.WriteLine($"Total:    {total,8:F2}");
Console.WriteLine(total >= 15 ? "Free cookie with this order!" : "Thank you!");
