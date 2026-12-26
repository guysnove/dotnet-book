using Microsoft.EntityFrameworkCore;

// TaskFlow's task, and its context, as you built them in the lessons.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "Medium";
    public DateOnly? Due { get; set; }
    public bool Done { get; set; }
}

public class TaskFlowDbContext : DbContext
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    // A database with six tasks.
    public static async Task<TaskFlowDbContext> CreateAsync()
    {
        await using var db = new TaskFlowDbContext();
        db.Tasks.AddRange(
            new() { Title = "Write report", Priority = "High", Due = new(2026, 11, 5), Done = true },
            new() { Title = "Call supplier", Priority = "High", Due = new(2026, 11, 8) },
            new() { Title = "Renew licence", Priority = "Medium", Due = new(2026, 11, 12) },
            new() { Title = "Plan team lunch", Priority = "Low" },
            new() { Title = "Report to Ana", Priority = "High" },
            new() { Title = "Buy paper", Priority = "Low", Done = true });
        await db.SaveChangesAsync();
        Db.Sql.Clear();
        return new TaskFlowDbContext();
    }
}
