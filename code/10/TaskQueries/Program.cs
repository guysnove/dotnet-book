// TaskQueries: LINQ from Chapter 9 works just as well on your own objects.
using TaskQueries.Models;

DateTime today = new DateTime(2026, 11, 4);
List<TaskItem> tasks = new List<TaskItem>
{
    new TaskItem(1, "Write report") { DueDate = new DateTime(2026, 11, 2), Priority = TaskPriority.High },
    new TaskItem(2, "Book meeting room") { DueDate = new DateTime(2026, 11, 6) },
    new TaskItem(3, "Plan team lunch") { Priority = TaskPriority.Low },
    new TaskItem(4, "Renew licence") { DueDate = new DateTime(2026, 11, 3), Priority = TaskPriority.Medium },
    new TaskItem(5, "Call supplier") { DueDate = new DateTime(2026, 11, 5), Priority = TaskPriority.High }
};
tasks[1].MarkDone();

List<TaskItem> open = tasks.Where(t => !t.IsDone).ToList();
Console.WriteLine($"Open: {open.Count} of {tasks.Count}, overdue: {tasks.Count(t => t.IsOverdue(today))}");

Console.WriteLine("Most important first:");
foreach (TaskItem t in open.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate ?? DateTime.MaxValue))
{
    Console.WriteLine($"  {t}");
}

Console.WriteLine($"High priority: {string.Join(", ", tasks.Where(t => t.Priority == TaskPriority.High).Select(t => t.Title))}");
