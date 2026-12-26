// Dates: DateTime, the type TaskFlow will use for due dates.
DateTime created = new DateTime(2026, 11, 4);
DateTime due = created.AddDays(10);

Console.WriteLine($"Created: {created:yyyy-MM-dd}");
Console.WriteLine($"Due:     {due:yyyy-MM-dd} ({due.DayOfWeek})");

TimeSpan timeLeft = due - created;
Console.WriteLine($"Days to finish: {timeLeft.Days}");
Console.WriteLine($"Is it overdue on 2026-11-20? {new DateTime(2026, 11, 20) > due}");
