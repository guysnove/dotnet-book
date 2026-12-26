// GradeStats: Practice A - statistics with methods and a List.
List<int> scores = new List<int> { 95, 72, 88, 45, 67, 91, 53, 79 };

Console.WriteLine($"Scores:  {string.Join(", ", scores)}");
Console.WriteLine($"Average: {Average(scores):F1}");
Console.WriteLine($"Highest: {Highest(scores)}   Lowest: {scores.Min()}");
Console.WriteLine($"Passed (50+): {CountAtLeast(scores, 50)} of {scores.Count}");

static double Average(List<int> values)
{
    if (values.Count == 0) return 0;
    int sum = 0;
    foreach (int v in values) sum += v;
    return (double)sum / values.Count;
}

static int Highest(List<int> values)
{
    int best = values[0];
    foreach (int v in values)
    {
        if (v > best) best = v;
    }
    return best;
}

static int CountAtLeast(List<int> values, int limit) => values.Count(v => v >= limit);
