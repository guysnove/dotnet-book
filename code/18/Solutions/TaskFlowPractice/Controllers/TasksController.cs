using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.Controllers;

// Attribute routing: every address of this controller starts with /tasks.
[Route("tasks")]
public class TasksController : Controller
{
    private readonly TaskRepository _repository;

    public TasksController(TaskRepository repository)
    {
        _repository = repository;
    }

    // GET /tasks            all tasks
    // GET /tasks?show=open  only unfinished tasks
    // GET /tasks?sort=priority
    [HttpGet("")]
    public IActionResult Index(string? show, string? sort)
    {
        var tasks = _repository.GetAll();

        if (show == "open")
        {
            tasks = tasks.Where(t => !t.Done).ToList();
        }

        if (sort == "priority")
        {
            tasks = tasks.OrderBy(t => t.Done)
                         .ThenBy(t => PriorityRank(t.Priority))
                         .ToList();
        }
        else if (sort == "title")
        {
            tasks = tasks.OrderBy(t => t.Done).ThenBy(t => t.Title).ToList();
        }
        // anything else: the repository's order (by due date)

        ViewData["Show"] = show == "open" ? "open" : "all";
        ViewData["Sort"] = sort is "priority" or "title" ? sort : "due";
        return View(tasks);
    }

    // Practice A. GET /tasks/priority/high  (also medium or low; anything else: 404)
    [HttpGet("priority/{level:regex(^(high|medium|low)$)}")]
    public IActionResult ByPriority(string level)
    {
        var tasks = _repository.GetAll()
                               .Where(t => t.Priority.Equals(level, StringComparison.OrdinalIgnoreCase))
                               .ToList();
        ViewData["Show"] = "all";
        ViewData["Sort"] = "due";
        ViewData["Heading"] = $"{tasks.Count} {level} priority tasks";
        return View("Index", tasks);
    }

    // Practice B. GET /tasks/search?q=report
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return RedirectToAction(nameof(Index));
        }
        var tasks = _repository.GetAll()
                               .Where(t => t.Title.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase))
                               .ToList();
        ViewData["Show"] = "all";
        ViewData["Sort"] = "due";
        ViewData["Heading"] = $"Tasks containing \"{q.Trim()}\"";
        return View("Index", tasks);
    }

    // GET /tasks/3
    [HttpGet("{id:int:min(1)}", Name = "TaskDetails")]
    public IActionResult Details(int id)
    {
        var task = _repository.Find(id);
        if (task is null)
        {
            return NotFound();
        }
        return View(task);
    }

    // GET /tasks/new  shows the empty form
    [HttpGet("new")]
    public IActionResult Create()
    {
        return View();
    }

    // POST /tasks/new  receives the form
    [HttpPost("new")]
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

    // POST /tasks/3/done  marks a task as done
    [HttpPost("{id:int:min(1)}/done")]
    [ValidateAntiForgeryToken]
    public IActionResult Done(int id)
    {
        if (!_repository.MarkDone(id))
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }

    // High first, then Medium, then Low.
    private static int PriorityRank(string priority) => priority switch
    {
        "High" => 0,
        "Medium" => 1,
        _ => 2,
    };
}
