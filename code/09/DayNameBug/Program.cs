// DayNameBug: find the bug.
string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
Console.WriteLine($"Day 1: {DayName(days, 1)}");
Console.WriteLine($"Day 7: {DayName(days, 7)}");

static string DayName(string[] names, int number)
{
    if (number < 1 || number > names.Length) return "not a day";
    return names[number];
}
