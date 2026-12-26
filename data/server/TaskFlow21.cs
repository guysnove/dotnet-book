// TaskFlow's model, and its list of tasks behind an interface.
// (The due dates are fixed here, so that the tests always see the same tasks.)
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateOnly? Due { get; set; }
    public bool Done { get; set; }

    public bool IsOverdue(DateOnly today) => !Done && Due is not null && Due < today;
}

public interface ITaskRepository
{
    List<TaskItem> GetAll();
    TaskItem Add(string title);
    bool MarkDone(int id);
}

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new()
    {
        new() { Id = 1, Title = "Write report", Due = new(2026, 11, 5) },
        new() { Id = 2, Title = "Call supplier", Due = new(2026, 11, 8) },
        new() { Id = 3, Title = "Renew licence", Due = new(2026, 11, 12) },
        new() { Id = 4, Title = "Plan team lunch" },
    };

    public List<TaskItem> GetAll() => _tasks.OrderBy(t => t.Done).ToList();

    public TaskItem Add(string title)
    {
        var task = new TaskItem { Id = _tasks.Count + 1, Title = title };
        _tasks.Add(task);
        return task;
    }

    public bool MarkDone(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return false;
        task.Done = true;
        return true;
    }
}

// A clock that always shows the same moment, for testing.
public class FixedClock(DateTime now) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    public override DateTimeOffset GetUtcNow() => new(now, TimeSpan.Zero);
}

public static class TimeProviderExtensions
{
    public static DateOnly Today(this TimeProvider time) =>
        DateOnly.FromDateTime(time.GetLocalNow().DateTime);
}
