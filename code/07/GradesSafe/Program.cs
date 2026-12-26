// GradesSafe: Grades with input validation.
Console.Write("Score (0-100): ");
if (!int.TryParse(Console.ReadLine(), out int score) || score is < 0 or > 100)
{
    Console.WriteLine("Please enter a whole number from 0 to 100.");
    return;
}

string grade = score switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    >= 50 => "D",
    _ => "F"
};

Console.WriteLine($"Grade: {grade}");
