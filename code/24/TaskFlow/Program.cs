using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Middleware;
using TaskFlow.Services;
using TaskFlow.Settings;

// 1. The builder: configuration, logging and the list of services.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// The database: SQLite, in the file named by ConnectionStrings:TaskFlow.
builder.Services.AddDbContext<TaskFlowDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TaskFlow")));

// Storage: since Chapter 23, the database. Scoped, like the DbContext it uses.
builder.Services.AddScoped<ITaskRepository, EfTaskRepository>();
builder.Services.AddScoped<IProjectRepository, EfProjectRepository>();   // Chapter 24

// The clock: ask for TimeProvider instead of calling DateTime.Today directly.
builder.Services.AddSingleton(TimeProvider.System);

// TaskFlow's settings, from the "TaskFlow" section, checked when the app starts.
builder.Services.AddOptions<TaskFlowOptions>()
    .Bind(builder.Configuration.GetSection(TaskFlowOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// A simple "am I alive?" endpoint for hosting platforms (Chapter 29).
builder.Services.AddHealthChecks()
    .AddDbContextCheck<TaskFlowDbContext>();       // "can I reach the database?"

// 2. Build the app: after this line, the list of services is fixed.
var app = builder.Build();

// Before the first request: create or update the database, and add sample tasks if empty.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
    var time = scope.ServiceProvider.GetRequiredService<TimeProvider>();
    await SampleData.PrepareAsync(db, time);
}

// 3. The pipeline: middleware, in order.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<RequestTimingMiddleware>();

// Error status codes without a body (like NotFound()) get a friendly page.
app.UseStatusCodePagesWithReExecute("/status/{0}");

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// 4. The endpoints: what can answer a request.
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapHealthChecks("/health");

// Development only: list the routes of every controller action.
if (app.Environment.IsDevelopment())
{
    app.MapGet("/debug/routes", (EndpointDataSource source) =>
        string.Join("\n", source.Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null)
            .Select(e => e.RoutePattern.RawText)
            .Distinct()
            .Order()));
}

// 5. Start listening for requests.
app.Run();
