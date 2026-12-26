// Arithmetic: operators, integer division and remainder.
Console.WriteLine(7 + 2);
Console.WriteLine(7 - 2);
Console.WriteLine(7 * 2);
Console.WriteLine(7 / 2);
Console.WriteLine(7 % 2);
Console.WriteLine(7.0 / 2);

int totalMinutes = 135;
int hours = totalMinutes / 60;
int minutes = totalMinutes % 60;
Console.WriteLine($"{totalMinutes} minutes = {hours} h {minutes} min");

Console.WriteLine(2 + 3 * 4);
Console.WriteLine((2 + 3) * 4);

int score = 10;
score += 5;
score -= 2;
score *= 2;
score++;
Console.WriteLine($"score = {score}");
