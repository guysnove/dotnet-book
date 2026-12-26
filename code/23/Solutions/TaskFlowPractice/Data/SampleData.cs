using Microsoft.EntityFrameworkCore;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.Data;

// Brings the database up to date, and adds the four sample tasks if it's empty.
public static class SampleData
{
    public static async Task PrepareAsync(TaskFlowDbContext db, TimeProvider time)
    {
        await db.Database.MigrateAsync();          // runs any migrations not applied yet

        if (await db.Tasks.AnyAsync())
        {
            return;                                 // already has tasks: leave them alone
        }

        var today = time.Today();
        db.Tasks.AddRange(
            new TaskItem { Title = "Write report", Priority = "High", Due = today.AddDays(-2),
                           CreatedOn = today },
            new TaskItem { Title = "Call supplier", Priority = "High", Due = today.AddDays(1),
                           CreatedOn = today },
            new TaskItem { Title = "Renew licence", Priority = "Medium", Due = today.AddDays(5),
                           CreatedOn = today },
            new TaskItem { Title = "Plan team lunch", Priority = "Low", CreatedOn = today });
        await db.SaveChangesAsync();
    }
}
