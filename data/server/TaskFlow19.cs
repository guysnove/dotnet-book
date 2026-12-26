// TaskFlow's model and its list of tasks, as you built them in the lessons.
// (The due dates are fixed here, so that the tests always see the same tasks.)
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "Medium";   // "High", "Medium" or "Low"
    public DateOnly? Due { get; set; }
    public bool Done { get; set; }
    public string? Notes { get; set; }

    public bool IsOverdue(DateOnly today) => !Done && Due is not null && Due < today;
}

public class TaskRepository
{
    private readonly List<TaskItem> _tasks = new()
    {
        new() { Id = 1, Title = "Write report", Priority = "High", Due = new(2026, 11, 5) },
        new() { Id = 2, Title = "Call supplier", Priority = "High", Due = new(2026, 11, 8) },
        new() { Id = 3, Title = "Renew licence", Priority = "Medium", Due = new(2026, 11, 12) },
        new() { Id = 4, Title = "Plan team lunch", Priority = "Low" },
    };

    // Unfinished tasks first, then by due date. Tasks without a date come last.
    public List<TaskItem> GetAll() =>
        _tasks.OrderBy(t => t.Done).ThenBy(t => t.Due ?? DateOnly.MaxValue).ToList();

    public TaskItem? Find(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public TaskItem Add(TaskInput input)
    {
        var task = new TaskItem { Id = _tasks.Max(t => t.Id) + 1 };
        _tasks.Add(task);
        Update(task.Id, input);
        return task;
    }

    // Returns false if there is no task with that id.
    public bool Update(int id, TaskInput input)
    {
        var task = Find(id);
        if (task is null) return false;
        task.Title = input.Title!.Trim();
        task.Priority = input.Priority;
        task.Due = input.Due;
        task.Notes = input.Notes;
        return true;
    }

    public bool MarkDone(int id)
    {
        var task = Find(id);
        if (task is null) return false;
        task.Done = true;
        return true;
    }
}
