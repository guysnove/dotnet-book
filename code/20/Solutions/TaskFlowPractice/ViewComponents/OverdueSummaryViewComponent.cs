using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.ViewComponents;

// A small piece of every page, with its own logic: how many tasks are overdue?
public class OverdueSummaryViewComponent : ViewComponent
{
    private readonly TaskRepository _repository;

    public OverdueSummaryViewComponent(TaskRepository repository)
    {
        _repository = repository;
    }

    public IViewComponentResult Invoke()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        int overdue = _repository.GetAll().Count(t => t.IsOverdue(today));
        return View(overdue);   // Views/Shared/Components/OverdueSummary/Default.cshtml
    }
}
