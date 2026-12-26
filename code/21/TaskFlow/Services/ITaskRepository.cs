using TaskFlow.Models;

namespace TaskFlow.Services;

// What TaskFlow needs from "somewhere that stores tasks".
// Controllers and components ask for this interface, not for a particular class,
// so the storage can change (Chapter 23: a database) without changing them.
public interface ITaskRepository
{
    List<TaskItem> GetAll();
    TaskItem? Find(int id);
    TaskItem Add(TaskInput input);
    bool Update(int id, TaskInput input);
    bool MarkDone(int id);
}
