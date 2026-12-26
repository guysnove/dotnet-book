// GuessNumber: Exercise 2 - a guessing game with a while loop.
// Run with "dotnet run -- test" to use a fixed secret number (42) for testing.
int secret = args.Length > 0 && args[0] == "test" ? 42 : Random.Shared.Next(1, 101);
int guesses = 0;
int guess = 0;

Console.WriteLine("I'm thinking of a number from 1 to 100.");
while (guess != secret)
{
    Console.Write("Your guess: ");
    if (!int.TryParse(Console.ReadLine(), out guess))
    {
        Console.WriteLine("That's not a number.");
        continue;
    }
    guesses++;

    if (guess < secret)
    {
        Console.WriteLine("Higher!");
    }
    else if (guess > secret)
    {
        Console.WriteLine("Lower!");
    }
}

Console.WriteLine($"Correct! You needed {guesses} guess{(guesses == 1 ? "" : "es")}.");
