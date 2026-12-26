// ShoppingTotal: Practice B.
Console.Write("Price of one item: ");
decimal price = decimal.Parse(Console.ReadLine() ?? "0");

Console.Write("Quantity: ");
int quantity = int.Parse(Console.ReadLine() ?? "0");

Console.Write("Discount percentage: ");
decimal discountPercent = decimal.Parse(Console.ReadLine() ?? "0");

decimal before = price * quantity;
decimal discount = Math.Round(before * discountPercent / 100, 2);
decimal after = before - discount;

Console.WriteLine($"Before discount: {before,8:F2}");
Console.WriteLine($"Discount:        {discount,8:F2}");
Console.WriteLine($"To pay:          {after,8:F2}");
