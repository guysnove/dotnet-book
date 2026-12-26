// DebugMeFixed: convert to double before dividing, so nothing is thrown away.
int[] scores = { 7, 8, 8 };
double average = Average(scores);
Console.WriteLine($"Average: {average:F2}");

static double Average(int[] values)
{
    int sum = 0;
    foreach (int v in values)
    {
        sum += v;
    }
    double result = (double)sum / values.Length;
    return result;
}
