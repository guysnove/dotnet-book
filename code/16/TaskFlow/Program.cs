// TaskFlow, Chapter 16: the first server. The tasks now live in the server's memory.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var tasks = new List<TaskItem>
{
    new(1, "Write report", "High", new DateOnly(2026, 11, 2), false),
    new(2, "Call supplier", "High", new DateOnly(2026, 11, 5), false),
    new(3, "Renew licence", "Medium", new DateOnly(2026, 11, 3), false),
    new(4, "Plan team lunch", "Low", null, false),
};

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/tasks", () => tasks);

app.MapPost("/api/tasks", (NewTask input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest("A task needs a title.");
    }
    int id = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1;
    var task = new TaskItem(id, input.Title.Trim(), input.Priority, input.Due, false);
    tasks.Add(task);
    return Results.Created($"/api/tasks/{id}", task);
});

app.Run();

record TaskItem(int Id, string Title, string Priority, DateOnly? Due, bool Done);
record NewTask(string Title, string Priority, DateOnly? Due);
