// DayNamesArray: Chapter 7's day names, with an array instead of a switch.
string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

foreach (int n in new[] { 3, 6, 9 })
{
    Console.WriteLine($"Day {n}: {DayName(days, n)}");
}

static string DayName(string[] names, int number)
{
    if (number < 1 || number > names.Length) return "not a day";
    return names[number - 1];
}
