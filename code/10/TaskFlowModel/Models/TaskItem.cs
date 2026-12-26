namespace TaskFlowModel.Models;

public class TaskItem
{
    public int Id { get; }
    public string Title { get; private set; }
    public DateTime? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public bool IsDone { get; private set; }

    public TaskItem(int id, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("A task needs a title.", nameof(title));
        }
        Id = id;
        Title = title.Trim();
    }

    public void Rename(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            throw new ArgumentException("A task needs a title.", nameof(newTitle));
        }
        Title = newTitle.Trim();
    }

    public void MarkDone() => IsDone = true;

    public bool IsOverdue(DateTime today) => !IsDone && DueDate is not null && DueDate.Value.Date < today.Date;

    public override string ToString()
    {
        string due = DueDate is null ? "no due date" : $"due {DueDate:dd MMM}";
        string done = IsDone ? "[x]" : "[ ]";
        return $"{done} #{Id} {Title} ({Priority}, {due})";
    }
}
