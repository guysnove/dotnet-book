// What happens when an endpoint throws an exception?
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Try /divide/10/2 and /divide/10/0");

app.MapGet("/divide/{a:int}/{b:int}", (int a, int b) => $"{a} / {b} = {a / b}");

app.Run();
