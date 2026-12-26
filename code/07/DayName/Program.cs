// DayName: Exercise 3 - a switch expression.
Console.Write("Day number (1 = Monday ... 7 = Sunday): ");
int day = int.Parse(Console.ReadLine() ?? "0");

string name = day switch
{
    1 => "Monday",
    2 => "Tuesday",
    3 => "Wednesday",
    4 => "Thursday",
    5 => "Friday",
    6 => "Saturday",
    7 => "Sunday",
    _ => "not a day"
};

bool isWeekend = day is 6 or 7;

Console.WriteLine($"Day {day} is {name}.");
if (isWeekend)
{
    Console.WriteLine("Weekend! Sunny Cafe opens at 09:00.");
}
