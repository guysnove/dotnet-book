// WeekTemps: one loop, several accumulators, one report.
double[] temps = { 14.5, 16.0, 19.5, 22.0, 21.5, 17.0, 15.5 };
string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

double sum = 0;
int warmestIndex = 0;
for (int i = 0; i < temps.Length; i++)
{
    sum += temps[i];
    if (temps[i] > temps[warmestIndex])
    {
        warmestIndex = i;
    }
}

Console.WriteLine($"Average: {sum / temps.Length:F1} C");
Console.WriteLine($"Warmest: {days[warmestIndex]} ({temps[warmestIndex]} C)");
