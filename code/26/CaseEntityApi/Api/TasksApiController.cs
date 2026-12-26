using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.Api;

// CASE STUDY (Chapter 26): a first API that sends and receives the entities themselves.
// It's shorter than the real one. Count what goes wrong.
[ApiController]
[Route("api/tasks")]
[SkipStatusCodePages]
public class TasksApiController : ControllerBase
{
    private readonly TaskFlowDbContext _db;
    private readonly ICurrentUser _me;

    public TasksApiController(TaskFlowDbContext db, ICurrentUser me)
    {
        _db = db;
        _me = me;
    }

    // GET /api/tasks  the entities, with their projects
    [HttpGet]
    public async Task<List<TaskItem>> GetAll()
    {
        return await _db.Tasks.Where(t => t.UserId == _me.Id)
                              .Include(t => t.Project)
                              .ToListAsync();
    }

    // POST /api/tasks  binds the body straight into an entity, and saves it
    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create(TaskItem task)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }
}
