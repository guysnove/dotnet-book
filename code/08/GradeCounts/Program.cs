// GradeCounts: a loop and a decision working together.
int[] scores = { 95, 72, 88, 45, 67, 91, 53, 79 };
int a = 0, b = 0, c = 0, d = 0, f = 0;

foreach (int score in scores)
{
    switch (score)
    {
        case >= 90: a++; break;
        case >= 80: b++; break;
        case >= 70: c++; break;
        case >= 50: d++; break;
        default: f++; break;
    }
}

Console.WriteLine($"{scores.Length} students: A={a} B={b} C={c} D={d} F={f}");
