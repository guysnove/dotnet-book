// EvenOdd: Exercise 1.
Console.Write("Whole number: ");
if (!int.TryParse(Console.ReadLine(), out int n))
{
    Console.WriteLine("That's not a whole number.");
    return;
}

if (n % 2 == 0)
{
    Console.WriteLine($"{n} is even.");
}
else
{
    Console.WriteLine($"{n} is odd.");
}

if (n > 0)
{
    Console.WriteLine("It's positive.");
}
else if (n < 0)
{
    Console.WriteLine("It's negative.");
}
else
{
    Console.WriteLine("It's zero.");
}
