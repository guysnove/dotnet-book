using Microsoft.EntityFrameworkCore;

// TaskFlow's classes and its context, now with the steps of a checklist.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int? UserId { get; set; }
    public List<TaskStep> Steps { get; set; } = new();
}

public class TaskStep
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public bool Done { get; set; }
    public int Position { get; set; }
    public int TaskItemId { get; set; }
    public TaskItem? TaskItem { get; set; }
}

public interface ICurrentUser
{
    int Id { get; }
}

// In the tests: "Ana is asking" or "Ben is asking".
public class Asking(int id) : ICurrentUser
{
    public int Id => id;
}

public class TaskFlowDbContext : DbContext
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskStep> Steps => Set<TaskStep>();

    // Ana (user 1) has the tasks 1 and 2. Ben (user 2) has task 3.
    public static async Task<TaskFlowDbContext> CreateAsync()
    {
        await using var db = new TaskFlowDbContext();
        db.Tasks.AddRange(
            new() { Title = "Pack the old office", UserId = 1 },
            new() { Title = "Call supplier", UserId = 1 },
            new() { Title = "Birthday", UserId = 2 });
        await db.SaveChangesAsync();
        db.Steps.AddRange(
            new() { TaskItemId = 1, Text = "Buy boxes", Position = 1, Done = true },
            new() { TaskItemId = 1, Text = "Pack books", Position = 2 },
            new() { TaskItemId = 1, Text = "Book the van", Position = 4 },
            new() { TaskItemId = 3, Text = "Choose a cake", Position = 1, Done = true });
        await db.SaveChangesAsync();
        Db.Sql.Clear();
        return new TaskFlowDbContext();
    }

    // How many steps do these tasks have together?
    public static int CountSteps(params int[] taskIds)
    {
        using var db = new TaskFlowDbContext();
        return db.Steps.ToList().Count(s => taskIds.Contains(s.TaskItemId));
    }

    // Prints the steps of one task, as they are in the database now.
    public static async Task ShowAsync(int taskId)
    {
        await using var db = new TaskFlowDbContext();
        foreach (var s in await db.Steps.Where(s => s.TaskItemId == taskId).OrderBy(s => s.Position).ToListAsync())
        {
            Console.WriteLine($"{s.Position} {s.Text}{(s.Done ? " (done)" : "")}");
        }
    }
}
