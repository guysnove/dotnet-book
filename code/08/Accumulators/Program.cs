// Accumulators: total, count, average, biggest and smallest.
decimal total = 0m;
int count = 0;
decimal biggest = decimal.MinValue;
decimal smallest = decimal.MaxValue;

Console.WriteLine("Enter today's order totals. Press Enter on an empty line to finish.");
while (true)
{
    Console.Write("Order total: ");
    string text = Console.ReadLine() ?? "";
    if (text == "")
    {
        break;
    }
    if (!decimal.TryParse(text, out decimal amount) || amount <= 0)
    {
        Console.WriteLine("  Please enter an amount above 0.");
        continue;
    }

    total += amount;
    count++;
    if (amount > biggest) { biggest = amount; }
    if (amount < smallest) { smallest = amount; }
}

if (count == 0)
{
    Console.WriteLine("No orders today.");
}
else
{
    Console.WriteLine($"Orders: {count}  Total: {total:F2}  Average: {total / count:F2}");
    Console.WriteLine($"Biggest: {biggest:F2}  Smallest: {smallest:F2}");
}
