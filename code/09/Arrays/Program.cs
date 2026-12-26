// Arrays: a fixed number of values in one variable.
string[] drinks = { "Coffee", "Tea", "Juice" };
decimal[] prices = new decimal[3];
prices[0] = 2.20m;
prices[1] = 1.80m;
prices[2] = 2.90m;

Console.WriteLine($"There are {drinks.Length} drinks.");
Console.WriteLine($"The first is {drinks[0]}, the last is {drinks[drinks.Length - 1]}.");

for (int i = 0; i < drinks.Length; i++)
{
    Console.WriteLine($"  {i}: {drinks[i],-7} {prices[i]:F2}");
}

int[] empty = new int[4];
Console.WriteLine($"A new int[4] contains: {string.Join(", ", empty)}");
