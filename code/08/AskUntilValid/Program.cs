// AskUntilValid: keep asking until the answer is a valid number.
int coffees;

while (true)
{
    Console.Write("How many coffees (0-20)? ");
    if (int.TryParse(Console.ReadLine(), out coffees) && coffees is >= 0 and <= 20)
    {
        break;
    }
    Console.WriteLine("Please enter a whole number from 0 to 20.");
}

Console.WriteLine($"OK: {coffees} coffee(s), EUR {coffees * 2.20m:F2}");
