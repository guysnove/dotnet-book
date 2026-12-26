// TaskPreview: a TaskFlow-style task list with tuples, LINQ and methods.
DateTime today = new DateTime(2026, 11, 4);
List<(string Title, DateTime Due, bool Done)> tasks = new List<(string Title, DateTime Due, bool Done)>
{
    ("Write report", new DateTime(2026, 11, 2), false),
    ("Book meeting room", new DateTime(2026, 11, 6), false),
    ("Pay invoice", new DateTime(2026, 10, 30), true),
    ("Plan team lunch", new DateTime(2026, 11, 1), false)
};

var overdue = tasks.Where(t => !t.Done && t.Due < today).OrderBy(t => t.Due).ToList();
Console.WriteLine($"{overdue.Count} overdue task(s):");
foreach (var t in overdue)
{
    Console.WriteLine($"  {t.Title,-18} due {t.Due:dd MMM} ({DaysLate(t.Due, today)} days late)");
}
Console.WriteLine($"Done: {tasks.Count(t => t.Done)} of {tasks.Count}");

static int DaysLate(DateTime due, DateTime today) => (today - due).Days;
