// RequestInfo: shows what a request really contains, and logs it
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/info", (HttpRequest request, ILogger<Program> logger) =>
{
    logger.LogInformation("Request for {Path} from {Agent}", request.Path, request.Headers.UserAgent.ToString());
    var lines = new List<string>
    {
        $"Method: {request.Method}",
        $"Path: {request.Path}",
        $"Query string: {request.QueryString}",
    };
    foreach (var header in request.Headers)
    {
        lines.Add($"{header.Key}: {header.Value}");
    }
    return string.Join("\n", lines);
});

app.MapGet("/order/{quantity:int}", (int quantity, ILogger<Program> logger) =>
{
    if (quantity > 20)
    {
        logger.LogWarning("Unusually large order: {Quantity} items", quantity);
    }
    return $"Order for {quantity} received.";
});

app.Run();
