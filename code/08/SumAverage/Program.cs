// SumAverage: Exercise 3 - add up numbers until an empty line.
int count = 0;
double sum = 0;

while (true)
{
    Console.Write($"Number {count + 1} (Enter to finish): ");
    string text = Console.ReadLine() ?? "";
    if (text == "")
    {
        break;
    }
    if (double.TryParse(text, out double value))
    {
        sum += value;
        count++;
    }
    else
    {
        Console.WriteLine("  Not a number - ignored.");
    }
}

if (count > 0)
{
    Console.WriteLine($"Count: {count}, sum: {sum}, average: {sum / count:F2}");
}
else
{
    Console.WriteLine("No numbers entered.");
}
