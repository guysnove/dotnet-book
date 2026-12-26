// Recursion: a method that calls itself.
Countdown(3);
Console.WriteLine($"5! = {Factorial(5)}");

static void Countdown(int n)
{
    if (n == 0)
    {
        Console.WriteLine("Go!");
        return;
    }
    Console.WriteLine(n);
    Countdown(n - 1);
}

static int Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
