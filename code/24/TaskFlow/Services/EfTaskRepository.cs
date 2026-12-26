using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Models;

namespace TaskFlow.Services;

// TaskFlow's tasks, kept in the database through Entity Framework Core.
public class EfTaskRepository : ITaskRepository
{
    private readonly TaskFlowDbContext _db;
    private readonly TimeProvider _time;

    public EfTaskRepository(TaskFlowDbContext db, TimeProvider time)
    {
        _db = db;
        _time = time;
    }

    // Unfinished first, then by due date, tasks without a date last (as in Chapter 22's SQL).
    // Include: each task's project comes in the same query (a LEFT JOIN), not one query per task.
    public Task<List<TaskItem>> GetAllAsync()
    {
        return _db.Tasks
                  .AsNoTracking()
                  .Include(t => t.Project)
                  .OrderBy(t => t.Done)
                  .ThenBy(t => t.Due == null)
                  .ThenBy(t => t.Due)
                  .ToListAsync();
    }

    public Task<TaskItem?> FindAsync(int id)
    {
        return _db.Tasks.AsNoTracking()
                        .Include(t => t.Project)
                        .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TaskItem> AddAsync(TaskInput input)
    {
        var task = new TaskItem
        {
            Title = input.Title!.Trim(),
            Priority = input.Priority,
            Due = input.Due,
            Notes = input.Notes,
            ProjectId = input.ProjectId,
            CreatedOn = _time.Today(),
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();               // INSERT; the database fills in task.Id
        return task;
    }

    public async Task<SaveResult> UpdateAsync(int id, TaskInput input)
    {
        var task = await _db.Tasks.FindAsync(id);   // tracked: EF notices the changes below
        if (task is null)
        {
            return SaveResult.NotFound;
        }

        // The version the form was shown with becomes the "original" value, so the UPDATE
        // only succeeds if nobody has saved this task since: ... WHERE Id = @id AND Version = @v
        _db.Entry(task).Property(t => t.Version).OriginalValue = input.Version;

        task.Title = input.Title!.Trim();
        task.Priority = input.Priority;
        task.Due = input.Due;
        task.Notes = input.Notes;
        task.ProjectId = input.ProjectId;
        task.Version = input.Version + 1;           // the next version
        try
        {
            await _db.SaveChangesAsync();           // UPDATE, only for the columns that changed
            return SaveResult.Saved;
        }
        catch (DbUpdateConcurrencyException)
        {
            return SaveResult.Conflict;             // 0 rows matched: someone else saved first
        }
    }

    public async Task<bool> MarkDoneAsync(int id)
    {
        int rows = await _db.Tasks
                            .Where(t => t.Id == id)
                            .ExecuteUpdateAsync(set => set
                                .SetProperty(t => t.Done, true)
                                .SetProperty(t => t.Version, t => t.Version + 1));
        return rows == 1;                            // 0 rows: no task with that id
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null)
        {
            return false;
        }
        _db.Tasks.Remove(task);                     // marked Deleted...
        await _db.SaveChangesAsync();               // ...DELETE sent here
        return true;
    }
}
