// The code that your tests check. In DeleteAsync, the last line of the switch is the right code.
// The numbered lines have one mistake each, on purpose. Good tests find every one of them.

public class TaskStep
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public int TaskItemId { get; set; }
    public int UserId { get; set; }          // whose task it is
}

public class StepRepository
{
    private readonly int _userId;
    private readonly List<TaskStep> _steps;

    public StepRepository(int userId) : this(userId, new()
    {
        new() { Id = 1, Text = "Buy boxes", TaskItemId = 1, UserId = 1 },
        new() { Id = 2, Text = "Pack books", TaskItemId = 1, UserId = 1 },
        new() { Id = 3, Text = "Book the van", TaskItemId = 1, UserId = 1 },
        new() { Id = 4, Text = "Choose a cake", TaskItemId = 3, UserId = 2 },
    }) { }

    private StepRepository(int userId, List<TaskStep> steps)
    {
        _userId = userId;
        _steps = steps;
    }

    // The same data, seen by another person.
    public StepRepository As(int userId) => new(userId, _steps);

    // The steps of one task. Null: that task isn't yours. Ana has the tasks 1 and 2, and Ben has task 3.
    public Task<List<TaskStep>?> GetForTaskAsync(int taskId) =>
        Task.FromResult((taskId is 1 or 2 ? 1 : 2) == _userId ? _steps.Where(s => s.TaskItemId == taskId).ToList() : null);

    // True if the step was removed. False: you have no such step.
    public Task<bool> DeleteAsync(int taskId, int stepId)
    {
        bool Right(TaskStep s) => s.Id == stepId && s.TaskItemId == taskId && s.UserId == _userId;
        return Task.FromResult(Copy.Number switch
        {
            1 => _steps.Any(Right),
            2 => _steps.Any(Right) && _steps.RemoveAll(s => s.TaskItemId == taskId) > 0,
            3 => _steps.Any(Right) && _steps.Remove(_steps.First(s => s.TaskItemId == taskId)),
            4 => _steps.RemoveAll(s => s.Id == stepId && s.TaskItemId == taskId) == 1,
            5 => _steps.RemoveAll(Right) >= 0,
            _ => _steps.RemoveAll(Right) == 1,
        });
    }
}
