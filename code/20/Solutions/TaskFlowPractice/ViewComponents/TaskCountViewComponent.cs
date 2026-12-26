using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.ViewComponents;

// Practice A: <vc:task-count priority="High"></vc:task-count>  shows "2 High".
public class TaskCountViewComponent : ViewComponent
{
    private readonly TaskRepository _repository;

    public TaskCountViewComponent(TaskRepository repository)
    {
        _repository = repository;
    }

    public IViewComponentResult Invoke(string priority)
    {
        int count = _repository.GetAll().Count(t => !t.Done && t.Priority == priority);
        return Content($"{count} {priority}");
    }
}
