namespace TaskFlow.Models;

// One task in TaskFlow.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "Medium";   // "High", "Medium" or "Low"
    public DateOnly? Due { get; set; }                  // null means "no due date"
    public bool Done { get; set; }

    // Overdue means: not done yet, and the due date is before today.
    public bool IsOverdue(DateOnly today)
    {
        return !Done && Due is not null && Due < today;
    }
}
