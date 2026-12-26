// DebugMe: the average of 7, 8 and 8 should be 7.67. Find the bug.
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
    double result = sum / values.Length;
    return result;
}
