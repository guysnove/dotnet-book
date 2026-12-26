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
    public DbSet<Project> Projects => Set<Project>();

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
            task.Property(t => t.Version).IsConcurrencyToken();     // checked on UPDATE and DELETE

            // Each task may belong to one project; a project with tasks can't be deleted.
            task.HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Project>(project =>
        {
            project.Property(p => p.Name).IsRequired().HasMaxLength(60)
                   .UseCollation("NOCASE");                         // "office move" = "Office Move"
            project.HasIndex(p => p.Name).IsUnique();               // no two projects with one name
            project.Property(p => p.Description).HasMaxLength(300);
        });
    }
}
