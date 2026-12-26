// QuizLoop: Exercise 4 - five multiplication questions and a score.
int score = 0;
const int Questions = 5;

for (int q = 1; q <= Questions; q++)
{
    int a = q + 2;
    int b = q * 2 + 1;
    Console.Write($"Question {q}: {a} x {b} = ");

    int answer;
    while (!int.TryParse(Console.ReadLine(), out answer))
    {
        Console.Write("  Please type a number: ");
    }

    if (answer == a * b)
    {
        Console.WriteLine("  Correct!");
        score++;
    }
    else
    {
        Console.WriteLine($"  Not quite: {a} x {b} = {a * b}");
    }
}

Console.WriteLine($"You scored {score} out of {Questions}.");
