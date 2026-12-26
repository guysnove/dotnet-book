// Student: Practice B - an object that owns a list.
Student s = new Student("Carla");
s.AddScore(88);
s.AddScore(72);
s.AddScore(95);

Console.WriteLine($"{s.Name}: {s.ScoreCount} scores, average {s.Average:F1}, best {s.Best}");

try { s.AddScore(140); }
catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Refused: {ex.Message}"); }

Student empty = new Student("Dan");
Console.WriteLine($"{empty.Name}: average {empty.Average:F1}, best {empty.Best}");

class Student
{
    private readonly List<int> scores = new();

    public string Name { get; }
    public int ScoreCount => scores.Count;
    public double Average => scores.Count == 0 ? 0 : scores.Average();
    public int Best => scores.Count == 0 ? 0 : scores.Max();

    public Student(string name) { Name = name; }

    public void AddScore(int score)
    {
        if (score is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(score), "A score must be from 0 to 100.");
        scores.Add(score);
    }
}
