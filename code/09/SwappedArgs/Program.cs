// SwappedArgs: same types, wrong order - the compiler can't help.
decimal total = 40.00m;
decimal percent = 10m;

Console.WriteLine($"Positional, wrong order: {ApplyDiscount(percent, total):F2}");
Console.WriteLine($"Positional, right order: {ApplyDiscount(total, percent):F2}");
Console.WriteLine($"Named arguments:         {ApplyDiscount(percent: percent, amount: total):F2}");

static decimal ApplyDiscount(decimal amount, decimal percent)
{
    return amount - amount * percent / 100;
}
