// TaskFlowModel: TaskFlow's TaskItem class, in its own file.
using TaskFlowModel.Models;

DateTime today = new DateTime(2026, 11, 4);

List<TaskItem> tasks = new List<TaskItem>
{
    new TaskItem(1, "Write report") { DueDate = new DateTime(2026, 11, 2), Priority = TaskPriority.High },
    new TaskItem(2, "Book meeting room") { DueDate = new DateTime(2026, 11, 6) },
    new TaskItem(3, "  Plan team lunch  ") { Priority = TaskPriority.Low }
};
tasks[1].MarkDone();

foreach (TaskItem t in tasks)
{
    Console.WriteLine($"{t}{(t.IsOverdue(today) ? "  <- OVERDUE" : "")}");
}

try
{
    tasks[0].Rename("   ");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Refused: {ex.Message}");
}
