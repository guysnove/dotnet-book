// LeapYear: the chapter challenge.
Console.Write("Year: ");
int year = int.Parse(Console.ReadLine() ?? "0");

bool isLeap = (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;

Console.WriteLine(isLeap ? $"{year} is a leap year." : $"{year} is not a leap year.");
Console.WriteLine($"Check with .NET: {DateTime.IsLeapYear(year)}");
