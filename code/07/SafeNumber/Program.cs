// SafeNumber: never crash on bad input - check it with TryParse.
Console.Write("How many coffees? ");
string? text = Console.ReadLine();

if (!int.TryParse(text, out int coffees))
{
    Console.WriteLine($"Sorry, \"{text}\" is not a whole number.");
    return;
}

if (coffees < 0 || coffees > 20)
{
    Console.WriteLine("Please order between 0 and 20 coffees.");
    return;
}

Console.WriteLine($"OK: {coffees} coffee(s), EUR {coffees * 2.20m:F2}");
