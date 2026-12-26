using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

// TaskFlow's classes and its context, now with an owner for each task.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "Medium";
    public bool Done { get; set; }
    public int? UserId { get; set; }
}

public class TaskInput
{
    [Required] public string? Title { get; set; }
    public string Priority { get; set; } = "Medium";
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

    // Ana (user 1) has the tasks 1 to 3, and Ben (user 2) has task 4.
    public static async Task<TaskFlowDbContext> CreateAsync()
    {
        await using var db = new TaskFlowDbContext();
        db.Tasks.AddRange(
            new() { Title = "Write report", Priority = "High", UserId = 1 },
            new() { Title = "Call supplier", Priority = "High", UserId = 1 },
            new() { Title = "Renew licence", UserId = 1 },
            new() { Title = "Order cake", Priority = "Low", UserId = 2 });
        await db.SaveChangesAsync();
        Db.Sql.Clear();
        return new TaskFlowDbContext();
    }
}
