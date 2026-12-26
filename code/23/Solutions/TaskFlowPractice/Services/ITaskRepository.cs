using TaskFlow.Models;

namespace TaskFlow.Services;

// What TaskFlow needs from "somewhere that stores tasks".
// Since Chapter 23 every method is asynchronous: a database answers over time,
// and while a request waits, the server can work on other requests.
public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllAsync();
    Task<TaskItem?> FindAsync(int id);
    Task<TaskItem> AddAsync(TaskInput input);
    Task<bool> UpdateAsync(int id, TaskInput input);
    Task<bool> MarkDoneAsync(int id);

    // Practice A: tasks whose title contains the text
    Task<List<TaskItem>> SearchAsync(string text);

    // Practice B: per priority, how many tasks, and how many done
    Task<List<PriorityStats>> StatsAsync();
}

public record PriorityStats(string Priority, int Tasks, int Done);
