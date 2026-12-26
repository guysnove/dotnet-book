// NextSevenDays: a TaskFlow preview - looping over dates.
DateTime start = new DateTime(2026, 11, 4);
DateTime due = new DateTime(2026, 11, 7);

for (int d = 0; d < 7; d++)
{
    DateTime day = start.AddDays(d);
    string marker = day == due ? "  <- task due" : "";
    Console.WriteLine($"{day:ddd dd MMM}{marker}");
}
