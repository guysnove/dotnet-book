using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.Api;

// Independent exercise A (Chapter 26): the signed-in user's projects, as JSON.
[ApiController]
[Route("api/projects")]
[SkipStatusCodePages]
[AutoValidateAntiforgeryToken]
[Produces("application/json")]
public class ProjectsApiController : ControllerBase
{
    private readonly IProjectRepository _projects;

    public ProjectsApiController(IProjectRepository projects) => _projects = projects;

    // GET /api/projects  ProjectSummary is already a safe shape: id, name, description, counts.
    [HttpGet]
    public Task<List<Models.ProjectSummary>> GetAll() => _projects.GetSummariesAsync();

    // GET /api/projects/1  the project, with its tasks as TaskDtos
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var project = await _projects.FindWithTasksAsync(id);
        if (project is null)
        {
            return NotFound();
        }
        return new ProjectDto(project.Id, project.Name, project.Description,
                              project.Tasks.Select(TaskDto.From).ToList());
    }
}

// A project, with its tasks. A record, like TaskDto: only what a client needs.
public record ProjectDto(int Id, string Name, string? Description, List<TaskDto> Tasks);
