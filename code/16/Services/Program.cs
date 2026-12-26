// Dependency injection: ASP.NET Core creates services and gives them to endpoints
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IMenuService, MenuService>(); // one object for the whole app
builder.Services.AddScoped<VisitCounter>();                  // a new object for every request
var app = builder.Build();

app.MapGet("/menu", (IMenuService menu) => menu.GetNames());

app.MapGet("/count", (VisitCounter counter, IMenuService menu) =>
{
    counter.Add();
    counter.Add();
    return $"This request's counter: {counter.Count}. The menu service has answered {menu.Requests} requests.";
});

app.Run();

interface IMenuService
{
    int Requests { get; }
    string[] GetNames();
}

class MenuService : IMenuService
{
    public int Requests { get; private set; }

    public string[] GetNames()
    {
        Requests++;
        return ["Coffee", "Tea", "Lemon tart"];
    }
}

class VisitCounter
{
    public int Count { get; private set; }
    public void Add() => Count++;
}
