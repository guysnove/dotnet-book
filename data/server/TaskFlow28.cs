using System.ComponentModel.DataAnnotations;

// The code that your tests check. The last line of each switch is the right code.
// The numbered lines have one mistake each, on purpose. Good tests find every one of them.

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateOnly? Due { get; set; }
    public bool Done { get; set; }
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
    public int Version { get; set; }

    // Not done, and the due date is before today.
    public bool IsOverdue(DateOnly today) => Copy.Number switch
    {
        1 => !Done && Due <= today,
        2 => Due < today,
        3 => !Done && (Due is null || Due < today),
        4 => false,
        _ => !Done && Due < today,
    };
}

public static class TaskRules
{
    // A title has 3 to 80 characters. Spaces at the ends don't count.
    public static bool IsValidTitle(string? title)
    {
        int n = title?.Trim().Length ?? 0;
        return Copy.Number switch
        {
            5 => n > 3 && n <= 80,
            6 => n >= 3 && n < 80,
            7 => n >= 2 && n <= 80,
            8 => n >= 3 && n <= 81,
            9 => (title?.Length ?? 0) is >= 3 and <= 80,
            _ => n >= 3 && n <= 80,
        };
    }
}

public record TaskDto(int Id, string Title, DateOnly? Due, bool Done, string? ProjectName, int Version)
{
    public static TaskDto From(TaskItem task) => Copy.Number switch
    {
        10 => new(task.Id, task.Title, task.Due, task.Done, task.Project!.Name, task.Version),
        11 => new(task.Id, task.Title, task.Due, task.Done, null, task.Version),
        12 => new(task.Id, task.Title, task.Due, task.Done, task.Project?.Name, 0),
        _ => new(task.Id, task.Title, task.Due, task.Done, task.Project?.Name, task.Version),
    };
}
