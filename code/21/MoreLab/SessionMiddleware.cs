namespace MoreLab;

// Right: a scoped service arrives as a parameter of InvokeAsync, once per request.
public class SessionHeaderMiddleware
{
    private readonly RequestDelegate _next;
    public SessionHeaderMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, OrderSession session)
    {
        context.Response.Headers["X-Order-Session"] = session.Id;
        await _next(context);
    }
}

// Wrong: the constructor runs once, for the whole app, so it can't receive a scoped service.
public class SessionInConstructorMiddleware
{
    private readonly RequestDelegate _next;
    private readonly OrderSession _session;

    public SessionInConstructorMiddleware(RequestDelegate next, OrderSession session)
    {
        _next = next;
        _session = session;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Order-Session"] = _session.Id;
        await _next(context);
    }
}
