// Sunny Café's website, served by ASP.NET Core, with one small API endpoint
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();   // "/" means "/index.html"
app.UseStaticFiles();    // send files from wwwroot

// GET /api/open-now            → is the café open right now?
// GET /api/open-now?at=...     → ...or at another moment (handy for testing)
app.MapGet("/api/open-now", (DateTime? at) =>
{
    DateTime moment = at ?? DateTime.Now;
    bool open = OpeningHours.IsOpen(moment);
    return Results.Ok(new
    {
        open,
        message = open ? "We're open now. Come in!" : "We're closed right now.",
        checkedAt = moment.ToString("dddd HH:mm"),
    });
});

// POST /echo: the café's forms post here; for now, just show what arrived (Chapter 19 does this properly)
app.MapPost("/echo", async (HttpRequest request) =>
{
    IFormCollection form = await request.ReadFormAsync();
    var lines = form.Select(field => $"{field.Key} = {field.Value}");
    return Results.Text("Received:\n" + string.Join("\n", lines));
});

app.Run();

static class OpeningHours
{
    public static bool IsOpen(DateTime moment)
    {
        TimeSpan time = moment.TimeOfDay;
        return moment.DayOfWeek switch
        {
            DayOfWeek.Sunday => false,
            DayOfWeek.Saturday => time >= new TimeSpan(9, 0, 0) && time < new TimeSpan(17, 0, 0),
            _ => time >= new TimeSpan(8, 0, 0) && time < new TimeSpan(18, 0, 0),
        };
    }
}
