// WeatherAdvice: Exercise 2 - an else-if chain.
Console.Write("Temperature in C: ");
if (!double.TryParse(Console.ReadLine(), out double t))
{
    Console.WriteLine("Please type a number.");
    return;
}

if (t < 0)
{
    Console.WriteLine("Freezing! Stay inside with a hot chocolate.");
}
else if (t < 15)
{
    Console.WriteLine("Cold. Take a warm coat.");
}
else if (t < 25)
{
    Console.WriteLine("Pleasant. A light jacket is enough.");
}
else
{
    Console.WriteLine("Hot! Drink plenty of water.");
}
