// Grades: choosing one of several options with else if.
Console.Write("Score (0-100): ");
int score = int.Parse(Console.ReadLine() ?? "0");

string grade;
if (score >= 90)
{
    grade = "A";
}
else if (score >= 80)
{
    grade = "B";
}
else if (score >= 70)
{
    grade = "C";
}
else if (score >= 50)
{
    grade = "D";
}
else
{
    grade = "F";
}

Console.WriteLine($"Grade: {grade}");
