using Microsoft.AspNetCore.Mvc;
using TaskFlow.Models;
using Microsoft.Extensions.Options;
using TaskFlow.Services;
using TaskFlow.Settings;

namespace TaskFlow.Controllers;

// Attribute routing: every address of this controller starts with /tasks.
[Route("tasks")]
public class TasksController : Controller
{
    private readonly ITaskRepository _repository;
    private readonly TimeProvider _time;
    private readonly ILogger<TasksController> _logger;
    private readonly TaskFlowOptions _options;

    // Dependency injection passes in all four: see Program.cs.
    public TasksController(ITaskRepository repository, TimeProvider time, ILogger<TasksController> logger,
                           IOptions<TaskFlowOptions> options)
    {
        _repository = repository;
        _time = time;
        _logger = logger;
        _options = options.Value;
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

    // GET /tasks/3
    [HttpGet("{id:int:min(1)}", Name = "TaskDetails")]
    public IActionResult Details(int id)
    {
        var task = _repository.Find(id);
        if (task is null)
        {
            _logger.LogWarning("Task {TaskId} was requested but doesn't exist", id);
            return NotFound();
        }
        return View(task);
    }

    // GET /tasks/new  shows the empty form
    [HttpGet("new")]
    public IActionResult Create()
    {
        return View(new TaskInput());
    }

    // POST /tasks/new  model binding fills a TaskInput from the form
    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TaskInput input)
    {
        // A rule for new tasks only: no due dates in the past.
        var today = _time.Today();
        if (input.Due is not null && input.Due < today)
        {
            ModelState.AddModelError(nameof(input.Due), "A new task can't be due in the past.");
        }

        // Practice A: a limit on unfinished tasks, from the settings.
        int open = _repository.GetAll().Count(t => !t.Done);
        if (open >= _options.MaxOpenTasks)
        {
            ModelState.AddModelError("",
                $"You have {open} unfinished tasks. Finish one before adding more.");
        }

        if (!ModelState.IsValid)
        {
            return View(input);   // the same form, with the values and the messages
        }
        var task = _repository.Add(input);
        _logger.LogInformation("Task {TaskId} created: {Title}", task.Id, task.Title);
        TempData["Message"] = $"Added \"{task.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    // GET /tasks/3/edit
    [HttpGet("{id:int:min(1)}/edit")]
    public IActionResult Edit(int id)
    {
        var task = _repository.Find(id);
        if (task is null)
        {
            return NotFound();
        }
        ViewData["Id"] = id;
        return View(TaskInput.From(task));
    }

    // POST /tasks/3/edit  [FromRoute]: the id comes from the address, never from the form
    [HttpPost("{id:int:min(1)}/edit")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, TaskInput input)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Id"] = id;
            return View(input);
        }
        if (!_repository.Update(id, input))
        {
            return NotFound();
        }
        TempData["Message"] = $"Saved \"{input.Title!.Trim()}\".";
        return RedirectToRoute("TaskDetails", new { id });
    }

    // POST /tasks/3/done  marks a task as done
    [HttpPost("{id:int:min(1)}/done")]
    [ValidateAntiForgeryToken]
    public IActionResult Done([FromRoute] int id)
    {
        if (!_repository.MarkDone(id))
        {
            return NotFound();
        }
        _logger.LogInformation("Task {TaskId} marked done", id);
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
