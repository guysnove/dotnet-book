using Microsoft.EntityFrameworkCore;
using TaskFlow.Models;

namespace TaskFlow.Data;

// The bridge between TaskFlow's C# classes and the SQLite database.
public class TaskFlowDbContext : DbContext
{
    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : base(options)
    {
    }

    // One DbSet per table: this one is the Tasks table.
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    // The rules for the table: the same ones as Chapter 22's 01_schema.sql.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>(task =>
        {
            task.ToTable("Tasks", table => table.HasCheckConstraint(
                "CK_Tasks_Priority", "Priority IN ('High', 'Medium', 'Low')"));
            task.Property(t => t.Title).IsRequired().HasMaxLength(80);
            task.Property(t => t.Priority).IsRequired().HasMaxLength(10).HasDefaultValue("Medium");
            task.Property(t => t.Notes).HasMaxLength(500);
            task.HasIndex(t => t.Due);
        });
    }
}
