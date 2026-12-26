// FormEcho: a tiny web server for Chapter 12. It serves the pages in wwwroot,
// and /echo shows exactly what the browser sent. (You'll learn how this works from Chapter 16.)
using System.Net;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapMethods("/echo", new[] { "GET", "POST" }, async (HttpRequest request) =>
{
    var fields = new List<(string Name, string Value)>();
    foreach (var q in request.Query)
        foreach (var v in q.Value) fields.Add((q.Key, v ?? ""));
    if (request.HasFormContentType)
    {
        var form = await request.ReadFormAsync();
        foreach (var f in form)
            foreach (var v in f.Value) fields.Add((f.Key, v ?? ""));
        foreach (var file in form.Files)
            fields.Add((file.Name, $"(a file: {file.FileName}, {file.Length:N0} bytes, {file.ContentType})"));
    }

    Console.WriteLine($"{request.Method} {request.Path}{request.QueryString}");
    foreach (var (name, value) in fields) Console.WriteLine($"  {name} = \"{value}\"");

    var html = new StringBuilder();
    html.Append("<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>What the server received</title></head><body>");
    html.Append($"<h1>What the server received</h1><p>Method: <strong>{request.Method}</strong></p>");
    html.Append("<table border=\"1\"><thead><tr><th scope=\"col\">name</th><th scope=\"col\">value</th></tr></thead><tbody>");
    foreach (var (name, value) in fields)
        html.Append($"<tr><td>{WebUtility.HtmlEncode(name)}</td><td>{WebUtility.HtmlEncode(value)}</td></tr>");
    if (fields.Count == 0) html.Append("<tr><td colspan=\"2\">(nothing)</td></tr>");
    html.Append("</tbody></table><p><a href=\"javascript:history.back()\">Back</a></p></body></html>");
    return Results.Content(html.ToString(), "text/html; charset=utf-8");
});

app.Lifetime.ApplicationStarted.Register(() =>
    Console.WriteLine($"FormEcho is running. Open {string.Join(", ", app.Urls)}/ in your browser. Press Ctrl+C to stop."));

app.Run();
