using System.ComponentModel.DataAnnotations;

// One step of a checklist, what a program may send, and what it gets back.
public class TaskStep
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public bool Done { get; set; }
    public int Position { get; set; }
    public int TaskItemId { get; set; }
    public int UserId { get; set; }          // whose task it is
}

public class StepInput
{
    [Required(ErrorMessage = "Please write what the step is.")]
    [StringLength(120, ErrorMessage = "A step can be at most 120 characters.")]
    public string? Text { get; set; }
}

public record StepDto(int Id, string Text, bool Done, int Position)
{
    public static StepDto From(TaskStep s) => new(s.Id, s.Text, s.Done, s.Position);
}

// Null or false always means: you have no such task, or no such step.
public interface IStepRepository
{
    Task<List<TaskStep>?> GetForTaskAsync(int taskId);
    Task<TaskStep?> FindAsync(int taskId, int stepId);
    Task<TaskStep?> AddAsync(int taskId, string text);
    Task<TaskStep?> ToggleAsync(int taskId, int stepId);
    Task<bool> DeleteAsync(int taskId, int stepId);
}

// The data is in a list. Ana (user 1) has the tasks 1 and 2, and Ben (user 2) has task 3.
public class StepRepository : IStepRepository
{
    private readonly Dictionary<int, int> _owners = new() { [1] = 1, [2] = 1, [3] = 2 };
    private readonly List<TaskStep> _steps = new()
    {
        new() { Id = 1, Text = "Buy boxes", Done = true, Position = 1, TaskItemId = 1, UserId = 1 },
        new() { Id = 2, Text = "Pack books", Position = 2, TaskItemId = 1, UserId = 1 },
        new() { Id = 3, Text = "Book the van", Position = 3, TaskItemId = 1, UserId = 1 },
        new() { Id = 4, Text = "Choose a cake", Position = 1, TaskItemId = 3, UserId = 2 },
    };

    private int UserId => int.Parse(Server.User.Claims.FirstOrDefault()?.Value ?? "1");
    private bool Mine(int taskId) => _owners.TryGetValue(taskId, out int owner) && owner == UserId;

    public Task<List<TaskStep>?> GetForTaskAsync(int taskId) =>
        Task.FromResult(Mine(taskId) ? _steps.Where(s => s.TaskItemId == taskId).OrderBy(s => s.Position).ToList() : null);

    public Task<TaskStep?> FindAsync(int taskId, int stepId) =>
        Task.FromResult(_steps.Find(s => s.Id == stepId && s.TaskItemId == taskId && s.UserId == UserId));

    public Task<TaskStep?> AddAsync(int taskId, string text)
    {
        if (!Mine(taskId)) return Task.FromResult<TaskStep?>(null);
        int last = _steps.Where(s => s.TaskItemId == taskId).Select(s => s.Position).DefaultIfEmpty(0).Max();
        var step = new TaskStep { Id = _steps.Max(s => s.Id) + 1, Text = text.Trim(), Position = last + 1, TaskItemId = taskId, UserId = UserId };
        _steps.Add(step);
        return Task.FromResult<TaskStep?>(step);
    }

    public async Task<TaskStep?> ToggleAsync(int taskId, int stepId)
    {
        var step = await FindAsync(taskId, stepId);
        if (step is not null) step.Done = !step.Done;
        return step;
    }

    public async Task<bool> DeleteAsync(int taskId, int stepId) =>
        await FindAsync(taskId, stepId) is TaskStep step && _steps.Remove(step);
}
