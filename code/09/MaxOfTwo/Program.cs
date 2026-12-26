// MaxOfTwo: Exercise 1 - small methods that return values.
Console.WriteLine($"Max(4, 9) = {Max(4, 9)}");
Console.WriteLine($"Max(-2, -7) = {Max(-2, -7)}");
Console.WriteLine($"IsEven(10) = {IsEven(10)}, IsEven(7) = {IsEven(7)}");
Console.WriteLine($"Celsius 21.5 = {ToFahrenheit(21.5):F1} F");

static int Max(int a, int b)
{
    return a > b ? a : b;
}

static bool IsEven(int n) => n % 2 == 0;

static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
