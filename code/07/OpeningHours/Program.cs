// OpeningHours: Exercise 4 - is Sunny Cafe open?
Console.Write("Day (1 = Monday ... 7 = Sunday): ");
if (!int.TryParse(Console.ReadLine(), out int day) || day is < 1 or > 7)
{
    Console.WriteLine("Please enter a day from 1 to 7.");
    return;
}

Console.Write("Hour (0-23): ");
if (!int.TryParse(Console.ReadLine(), out int hour) || hour is < 0 or > 23)
{
    Console.WriteLine("Please enter an hour from 0 to 23.");
    return;
}

bool isWeekend = day is 6 or 7;
int opens = isWeekend ? 9 : 8;
int closes = isWeekend ? 17 : 19;

if (hour >= opens && hour < closes)
{
    Console.WriteLine($"Open! Today's hours: {opens:00}:00-{closes:00}:00");
}
else
{
    Console.WriteLine($"Closed. Today's hours: {opens:00}:00-{closes:00}:00");
}
