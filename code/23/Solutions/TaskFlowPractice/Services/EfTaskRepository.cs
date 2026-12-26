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
    public Task<List<TaskItem>> GetAllAsync()
    {
        return _db.Tasks
                  .AsNoTracking()
                  .OrderBy(t => t.Done)
                  .ThenBy(t => t.Due == null)
                  .ThenBy(t => t.Due)
                  .ToListAsync();
    }

    public Task<TaskItem?> FindAsync(int id)
    {
        return _db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TaskItem> AddAsync(TaskInput input)
    {
        var task = new TaskItem
        {
            Title = input.Title!.Trim(),
            Priority = input.Priority,
            Due = input.Due,
            Notes = input.Notes,
            CreatedOn = _time.Today(),
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();               // INSERT; the database fills in task.Id
        return task;
    }

    public async Task<bool> UpdateAsync(int id, TaskInput input)
    {
        var task = await _db.Tasks.FindAsync(id);   // tracked: EF notices the changes below
        if (task is null)
        {
            return false;
        }
        task.Title = input.Title!.Trim();
        task.Priority = input.Priority;
        task.Due = input.Due;
        task.Notes = input.Notes;
        await _db.SaveChangesAsync();               // UPDATE, only for the columns that changed
        return true;
    }

    public async Task<bool> MarkDoneAsync(int id)
    {
        int rows = await _db.Tasks
                            .Where(t => t.Id == id)
                            .ExecuteUpdateAsync(set => set.SetProperty(t => t.Done, true));
        return rows == 1;                            // 0 rows: no task with that id
    }

    // Practice A. With SQLite, Contains alone is case-sensitive (it becomes instr),
    // so both sides are made lower case first. The text still travels as a parameter.
    public Task<List<TaskItem>> SearchAsync(string text)
    {
        string lower = text.ToLower();
        return _db.Tasks.AsNoTracking()
                  .Where(t => t.Title.ToLower().Contains(lower))
                  .OrderBy(t => t.Title)
                  .ToListAsync();
    }

    // Practice B: GroupBy becomes GROUP BY.
    public Task<List<PriorityStats>> StatsAsync()
    {
        return _db.Tasks
                  .GroupBy(t => t.Priority)
                  .Select(g => new PriorityStats(g.Key, g.Count(), g.Count(t => t.Done)))
                  .ToListAsync();
    }
}
