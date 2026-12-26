using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.Controllers;

public class TasksController : Controller
{
    private readonly TaskRepository _repository;

    // ASP.NET Core passes in the TaskRepository registered in Program.cs.
    public TasksController(TaskRepository repository)
    {
        _repository = repository;
    }

    // GET /Tasks
    public IActionResult Index()
    {
        var tasks = _repository.GetAll();
        return View(tasks);
    }

    // GET /Tasks/High  only the high-priority tasks, shown with the same Index view
    public IActionResult High()
    {
        var tasks = _repository.GetAll()
                               .Where(t => t.Priority == "High")
                               .ToList();
        ViewData["Heading"] = "High-priority tasks";
        return View("Index", tasks);
    }

    // GET /Tasks/Details/2
    public IActionResult Details(int id)
    {
        var task = _repository.Find(id);
        if (task is null)
        {
            return NotFound();
        }
        return View(task);
    }

    // GET /Tasks/Create  shows the empty form
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST /Tasks/Create  receives the form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(string? title, string priority, DateOnly? due)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            ViewData["Error"] = "Please give the task a title.";
            return View();
        }
        var task = _repository.Add(title.Trim(), priority, due);
        TempData["Message"] = $"Added \"{task.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    // POST /Tasks/Done/2  marks a task as done
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Done(int id)
    {
        if (!_repository.MarkDone(id))
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }
}
