using TaskFlow.Api;
using TaskFlow.Models;

namespace TaskFlow.Tests.Unit;

// Independent exercise A (Chapter 28): TaskDto.From copies what clients need, and nothing else.
public class TaskDtoTests
{
    [Fact]
    public void From_CopiesTheProjectName()
    {
        var task = new TaskItem { Id = 7, Title = "Order chairs", Priority = "High", ProjectId = 1,
                                  Project = new Project { Id = 1, Name = "Office move" }, Version = 3 };

        var dto = TaskDto.From(task);

        Assert.Equal(7, dto.Id);
        Assert.Equal("Office move", dto.ProjectName);
        Assert.Equal(3, dto.Version);
    }

    [Fact]
    public void From_TaskWithoutProject_HasNullProjectName()
    {
        var dto = TaskDto.From(new TaskItem { Title = "Plan team lunch" });
        Assert.Null(dto.ProjectName);                       // no crash: task.Project?.Name
    }

    [Fact]
    public void TaskDto_HasNoUserId()
    {
        // A test about what must NOT be there: the owner never leaves the server.
        Assert.Null(typeof(TaskDto).GetProperty("UserId"));
    }
}
