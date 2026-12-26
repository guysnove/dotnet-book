using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Controllers;
using TaskFlow.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// One TaskRepository for the whole app, shared by every request.
builder.Services.AddSingleton<TaskRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Log every request: method, path, status code and the time it took.
app.Use(async (context, next) =>
{
    var timer = Stopwatch.StartNew();
    await next(context);
    app.Logger.LogInformation("{Method} {Path}{Query} -> {Status} in {Ms} ms",
        context.Request.Method, context.Request.Path, context.Request.QueryString,
        context.Response.StatusCode, timer.ElapsedMilliseconds);
});

// Error status codes without a body (like NotFound()) get a friendly page.
app.UseStatusCodePagesWithReExecute("/status/{0}");

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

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

app.Run();
