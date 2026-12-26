using System.ComponentModel.DataAnnotations;

// TaskFlow's classes and its two repositories, as in the lessons.
// The data is in lists. Ana (user 1) is signed in, and Ben is user 2.
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public int UserId { get; set; }
    public List<TaskItem> Tasks { get; set; } = new();
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "Medium";
    public DateOnly? Due { get; set; }
    public bool Done { get; set; }
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
    public int UserId { get; set; }          // who owns it
    public int Version { get; set; }
}

public class TaskInput
{
    [Required, StringLength(80, MinimumLength = 3, ErrorMessage = "A title needs 3 to 80 characters.")]
    public string? Title { get; set; }
    [RegularExpression("High|Medium|Low", ErrorMessage = "Please choose High, Medium or Low.")]
    public string Priority { get; set; } = "Medium";
    public DateOnly? Due { get; set; }
    public int? ProjectId { get; set; }
    public int Version { get; set; }
}

public record ProjectSummary(int Id, string Name, string? Description, int Tasks, int Open);
public enum SaveResult { Saved, NotFound, Conflict }

public class Data
{
    public int UserId => int.Parse(Server.User.Claims.FirstOrDefault()?.Value ?? "1");
    public List<Project> Projects { get; } = new();
    public List<TaskItem> Tasks { get; } = new();

    public Data()
    {
        Projects.Add(new() { Id = 1, Name = "Office move", Description = "To the new building", UserId = 1 });
        Projects.Add(new() { Id = 2, Name = "Birthday", UserId = 2 });
        Add(new() { Id = 1, Title = "Write report", Priority = "High", Due = new(2026, 11, 6), UserId = 1 });
        Add(new() { Id = 2, Title = "Call supplier", Priority = "High", ProjectId = 1, UserId = 1 });
        Add(new() { Id = 3, Title = "Pack boxes", ProjectId = 1, UserId = 1, Done = true });
        Add(new() { Id = 4, Title = "Order cake", Priority = "Low", ProjectId = 2, UserId = 2 });
    }

    public void Add(TaskItem task)
    {
        Tasks.Add(task);
        task.Project = Projects.Find(p => p.Id == task.ProjectId);
        task.Project?.Tasks.Add(task);
    }
}

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllAsync();
    Task<TaskItem?> FindAsync(int id);
    Task<TaskItem> AddAsync(TaskInput input);
    Task<SaveResult> UpdateAsync(int id, TaskInput input);
    Task<bool> MarkDoneAsync(int id);
    Task<bool> DeleteAsync(int id);
}

// Every method sees only the tasks of the person who is asking.
public class TaskRepository(Data data) : ITaskRepository
{
    private IEnumerable<TaskItem> Mine => data.Tasks.Where(t => t.UserId == data.UserId);

    public Task<List<TaskItem>> GetAllAsync() => Task.FromResult(Mine.OrderBy(t => t.Done).ToList());
    public Task<TaskItem?> FindAsync(int id) => Task.FromResult(Mine.FirstOrDefault(t => t.Id == id));

    public Task<TaskItem> AddAsync(TaskInput input)
    {
        var task = new TaskItem { Id = data.Tasks.Max(t => t.Id) + 1, Title = input.Title!.Trim(), Priority = input.Priority, Due = input.Due, ProjectId = input.ProjectId, UserId = data.UserId };
        data.Add(task);
        return Task.FromResult(task);
    }

    public async Task<SaveResult> UpdateAsync(int id, TaskInput input)
    {
        var task = await FindAsync(id);
        if (task is null) return SaveResult.NotFound;
        if (task.Version != input.Version) return SaveResult.Conflict;
        (task.Title, task.Priority, task.Due, task.Version) = (input.Title!.Trim(), input.Priority, input.Due, task.Version + 1);
        return SaveResult.Saved;
    }

    public async Task<bool> MarkDoneAsync(int id)
    {
        var task = await FindAsync(id);
        if (task is null) return false;
        task.Done = true;
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await FindAsync(id) is TaskItem task && data.Tasks.Remove(task);
}

public interface IProjectRepository
{
    Task<List<ProjectSummary>> GetSummariesAsync();
    Task<Project?> FindWithTasksAsync(int id);
}

public class ProjectRepository(Data data) : IProjectRepository
{
    public Task<List<ProjectSummary>> GetSummariesAsync() => Task.FromResult(data.Projects.Where(p => p.UserId == data.UserId)
        .Select(p => new ProjectSummary(p.Id, p.Name, p.Description, p.Tasks.Count, p.Tasks.Count(t => !t.Done))).ToList());
    public Task<Project?> FindWithTasksAsync(int id) => Task.FromResult(data.Projects.Find(p => p.Id == id && p.UserId == data.UserId));
}
