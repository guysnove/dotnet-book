using TaskFlow.Models;

namespace TaskFlow.Services;

// Keeps TaskFlow's tasks in the server's memory.
// (They are lost when the app stops. A real database arrives in Chapter 23.)
public class TaskRepository
{
    private readonly List<TaskItem> _tasks = new();
    private readonly Lock _lock = new();   // many requests can arrive at once: they take turns

    public TaskRepository()
    {
        // Sample tasks, with due dates relative to today, so the demo always looks the same.
        var today = DateOnly.FromDateTime(DateTime.Today);
        _tasks.Add(new() { Id = 1, Title = "Write report", Priority = "High", Due = today.AddDays(-2) });
        _tasks.Add(new() { Id = 2, Title = "Call supplier", Priority = "High", Due = today.AddDays(1) });
        _tasks.Add(new() { Id = 3, Title = "Renew licence", Priority = "Medium", Due = today.AddDays(5) });
        _tasks.Add(new() { Id = 4, Title = "Plan team lunch", Priority = "Low" });
    }

    // All tasks: unfinished first, then by due date (no date last).
    public List<TaskItem> GetAll()
    {
        lock (_lock)
        {
            return _tasks.OrderBy(t => t.Done)
                         .ThenBy(t => t.Due ?? DateOnly.MaxValue)
                         .ToList();
        }
    }

    // One task, or null if there is no task with that id.
    public TaskItem? Find(int id)
    {
        lock (_lock)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public TaskItem Add(TaskInput input)
    {
        lock (_lock)
        {
            int id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
            var task = new TaskItem
            {
                Id = id,
                Title = input.Title!.Trim(),
                Priority = input.Priority,
                Due = input.Due,
                Notes = input.Notes,
            };
            _tasks.Add(task);
            return task;
        }
    }

    // Copies the editable fields onto an existing task. Returns false if there is no such task.
    public bool Update(int id, TaskInput input)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
            {
                return false;
            }
            task.Title = input.Title!.Trim();
            task.Priority = input.Priority;
            task.Due = input.Due;
            task.Notes = input.Notes;
            return true;
        }
    }

    // Replaces the task that has the same Id. Returns false if there is none.
    public bool Replace(TaskItem task)
    {
        lock (_lock)
        {
            int index = _tasks.FindIndex(t => t.Id == task.Id);
            if (index < 0)
            {
                return false;
            }
            _tasks[index] = task;
            return true;
        }
    }

    // Returns false if there is no task with that id.
    public bool MarkDone(int id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
            {
                return false;
            }
            task.Done = true;
            return true;
        }
    }
}
