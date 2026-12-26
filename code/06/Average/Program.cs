// Average: finding a bug by printing the steps.
int score1 = 7;
int score2 = 8;
int score3 = 8;

int sum = score1 + score2 + score3;
Console.WriteLine($"sum = {sum}");

double average = sum / 3;
Console.WriteLine($"average = {average}");

double fixedAverage = sum / 3.0;
Console.WriteLine($"fixed average = {fixedAverage:F2}");
