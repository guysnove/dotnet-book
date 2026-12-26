// ChangeMakerLoop: Chapter 6's ChangeMaker, shrunk with a loop.
Console.Write("Change to give, in cents: ");
int cents = int.Parse(Console.ReadLine() ?? "0");

int[] coins = { 200, 100, 50, 20, 10, 5, 2, 1 };
foreach (int coin in coins)
{
    int howMany = cents / coin;
    cents %= coin;
    if (howMany > 0)
    {
        Console.WriteLine($"{howMany} x {coin}c");
    }
}
