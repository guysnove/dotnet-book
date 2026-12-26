// TaskItemExtended: Exercise 3 - Reopen, DaysUntilDue and Notes.
using TaskItemExtended.Models;

DateTime today = new DateTime(2026, 11, 4);

TaskItem report = new TaskItem(1, "Write report") { DueDate = new DateTime(2026, 11, 2) };
TaskItem room = new TaskItem(2, "Book meeting room") { DueDate = new DateTime(2026, 11, 6) };
TaskItem lunch = new TaskItem(3, "Plan team lunch");

Console.WriteLine($"Days until due: {report.DaysUntilDue(today)}, {room.DaysUntilDue(today)}, {lunch.DaysUntilDue(today)?.ToString() ?? "none"}");

room.MarkDone();
Console.WriteLine(room);
room.Reopen();
Console.WriteLine(room);

lunch.Notes = "Ask about vegetarian options.";
Console.WriteLine($"Notes: {lunch.Notes}");

try
{
    lunch.Notes = new string('x', 201);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Refused: {ex.Message}");
}
Console.WriteLine($"Notes are still: {lunch.Notes}");
