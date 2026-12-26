using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

// TaskFlow's classes and its context, as you built them in the lessons.
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public List<TaskItem> Tasks { get; set; } = new();
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "Medium";
    public bool Done { get; set; }
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
    public int Version { get; set; }
}

public class ProjectInput
{
    [Required(ErrorMessage = "Please give the project a name.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "A name needs 2 to 60 characters.")]
    public string? Name { get; set; }
    public string? Description { get; set; }
}

public class TaskInput
{
    [Required] public string? Title { get; set; }
    [Required] public string Priority { get; set; } = "Medium";
    public int Version { get; set; }
}

public enum SaveResult { Saved, NotFound, NameTaken, Conflict }
public enum DeleteResult { Deleted, NotFound, HasTasks }

public class TaskFlowDbContext : DbContext
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>(task =>
        {
            task.Property(t => t.Version).IsConcurrencyToken();
            task.HasOne(t => t.Project).WithMany().HasForeignKey("ProjectId").OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Project>(project =>
        {
            project.Property(p => p.Name).IsRequired().UseCollation("NOCASE");   // "office move" = "Office move"
            project.HasIndex(p => p.Name).IsUnique();
        });
    }

    // A database with three projects and four tasks.
    public static async Task<TaskFlowDbContext> CreateAsync()
    {
        await using var db = new TaskFlowDbContext();
        db.Projects.AddRange(new() { Name = "Office move" }, new() { Name = "Quarterly report" }, new() { Name = "Team events" });
        await db.SaveChangesAsync();
        db.Tasks.AddRange(
            new() { Title = "Write report", Priority = "High", ProjectId = 2, Done = true },
            new() { Title = "Call supplier", Priority = "High", ProjectId = 1, Version = 1 },
            new() { Title = "Renew licence", ProjectId = 1 },
            new() { Title = "Plan team lunch", Priority = "Low" });
        await db.SaveChangesAsync();
        Db.Sql.Clear();
        return new TaskFlowDbContext();
    }
}
