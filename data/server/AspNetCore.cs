// A tiny stand-in for ASP.NET Core, so that your code can run inside this page.
// It uses the same names, and gives the same answers for everything in these exercises.
// You don't need to read it, and you don't need to change it.
global using Microsoft.AspNetCore.Builder;
global using Microsoft.AspNetCore.Http;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Logging;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

namespace Microsoft.AspNetCore.Http
{
    // A missing name gives an empty text, not an error.
    public class Values() : Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { public new string this[string key] { get => TryGetValue(key, out var v) ? v : ""; set => base[key] = value; } }
    public class HttpRequest
    {
        public string Method { get; set; } = "GET";
        public string Path { get; set; } = "/";
        public string QueryString { get; set; } = "";
        public Values Query { get; } = new();
        public Values Form { get; } = new();
        internal readonly List<(string Name, string Value)> All = new();
        public Values Headers { get; } = new();
        internal string Body = "";
    }
    public class HttpResponse
    {
        public int StatusCode { get; set; } = 200;
        public string ContentType { get; set; } = "";
        public Values Headers { get; } = new();
        internal string Text = "";
        internal bool Started;
        public Task WriteAsync(string text) { Started = true; Text += text; return Task.CompletedTask; }
    }
    public class HttpContext
    {
        public HttpRequest Request { get; } = new();
        public HttpResponse Response { get; } = new();
        public Dictionary<object, object?> Items { get; } = new();
        public IServiceProvider RequestServices { get; internal set; } = null!;
    }
    public delegate Task RequestDelegate(HttpContext context);

    public interface IResult { }
    internal record Answer(int Status, object? Body = null, string? Location = null, bool Plain = false) : IResult;

    public static class Results
    {
        public static IResult Ok(object? value = null) => new Answer(200, value);
        public static IResult Json(object? value) => new Answer(200, value);
        public static IResult Text(string text) => new Answer(200, text, Plain: true);
        public static IResult Content(string text, string? contentType = null) => new Answer(200, text, Plain: true);
        public static IResult Created(string? uri, object? value) => new Answer(201, value, uri);
        public static IResult NoContent() => new Answer(204);
        public static IResult BadRequest(object? error = null) => new Answer(400, error);
        public static IResult NotFound(object? value = null) => new Answer(404, value);
        public static IResult Redirect(string url, bool permanent = false) => new Answer(permanent ? 301 : 302, null, url);
    }
}

namespace Microsoft.Extensions.Logging
{
    public interface ILogger { void Write(string level, string template, object?[] values); }
    public interface ILogger<out T> : ILogger { }
    internal class PageLogger<T> : ILogger<T>
    {
        public void Write(string level, string template, object?[] values)
        {
            int i = 0;
            Console.WriteLine($"{level}: " + Regex.Replace(template, @"\{[^}]+\}", m => i < values.Length ? Convert.ToString(values[i++], CultureInfo.InvariantCulture) ?? "(null)" : m.Value));
        }
    }
    public static class LoggerExtensions
    {
        public static void LogInformation(this ILogger logger, string message, params object?[] args) => logger.Write("info", message, args);
        public static void LogWarning(this ILogger logger, string message, params object?[] args) => logger.Write("warn", message, args);
        public static void LogError(this ILogger logger, string message, params object?[] args) => logger.Write("fail", message, args);
    }
}

namespace Microsoft.Extensions.Options
{
    public interface IOptions<out T> where T : class { T Value { get; } }
    internal class OptionsBox<T>(T value) : IOptions<T> where T : class { public T Value => value; }
    public static class Options { public static IOptions<T> Create<T>(T value) where T : class => new OptionsBox<T>(value); }
}

namespace Microsoft.Extensions.DependencyInjection
{
    internal record Service(string Life, Type Type, Func<IServiceProvider, object> Make) { public object? One; }
    public interface IServiceCollection { }
    internal class Services : IServiceCollection { public List<Service> List = new(); }

    public static class ServiceExtensions
    {
        static IServiceCollection Add(IServiceCollection s, string life, Type type, Type real) { ((Services)s).List.Add(new(life, type, p => ((Provider)p).Build(real))); return s; }
        public static IServiceCollection AddSingleton<T>(this IServiceCollection s) where T : class => Add(s, "one", typeof(T), typeof(T));
        public static IServiceCollection AddSingleton<TI, T>(this IServiceCollection s) where T : class, TI => Add(s, "one", typeof(TI), typeof(T));
        public static IServiceCollection AddSingleton<T>(this IServiceCollection s, T instance) where T : class { ((Services)s).List.Add(new("one", typeof(T), _ => instance)); return s; }
        public static IServiceCollection AddScoped<T>(this IServiceCollection s) where T : class => Add(s, "scoped", typeof(T), typeof(T));
        public static IServiceCollection AddScoped<TI, T>(this IServiceCollection s) where T : class, TI => Add(s, "scoped", typeof(TI), typeof(T));
        public static IServiceCollection AddTransient<T>(this IServiceCollection s) where T : class => Add(s, "new", typeof(T), typeof(T));
        public static IServiceCollection AddTransient<TI, T>(this IServiceCollection s) where T : class, TI => Add(s, "new", typeof(TI), typeof(T));
        public static IServiceCollection AddControllersWithViews(this IServiceCollection s) => s;
        public static IServiceCollection AddControllers(this IServiceCollection s) => s;
        public static T GetRequiredService<T>(this IServiceProvider p) where T : notnull => (T)(p.GetService(typeof(T)) ?? throw new InvalidOperationException($"No service for type '{typeof(T).Name}' has been registered."));
        public static T? GetService<T>(this IServiceProvider p) => (T?)p.GetService(typeof(T));
    }

    internal class Provider(Services services) : IServiceProvider
    {
        readonly Dictionary<Service, object> scope = new();
        public object? GetService(Type type)
        {
            if (type == typeof(IServiceProvider)) return this;
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ILogger<>)) return Activator.CreateInstance(typeof(PageLogger<>).MakeGenericType(type.GetGenericArguments()));
            var s = services.List.LastOrDefault(x => x.Type == type);
            if (s is null) return null;
            if (s.Life == "one") return s.One ??= s.Make(this);
            if (s.Life == "new") return s.Make(this);
            return scope.TryGetValue(s, out var made) ? made : scope[s] = s.Make(this);
        }
        public object Build(Type type, params object[] given)
        {
            var c = type.GetConstructors().OrderByDescending(x => x.GetParameters().Length).FirstOrDefault() ?? throw new InvalidOperationException($"{type.Name} has no public constructor.");
            return Invoke(() => c.Invoke(c.GetParameters().Select(p => given.FirstOrDefault(g => p.ParameterType.IsInstanceOfType(g)) ?? GetService(p.ParameterType)
                ?? (p.HasDefaultValue ? p.DefaultValue : throw new InvalidOperationException($"Unable to resolve service for type '{p.ParameterType.Name}' while attempting to activate '{type.Name}'."))).ToArray()))!;
        }
        internal static object? Invoke(Func<object?> f) { try { return f(); } catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; } }
    }
}

namespace Microsoft.AspNetCore.Mvc
{
    public interface IActionResult { }
    public class ViewResult : IActionResult { public string? ViewName { get; set; } public object? Model { get; set; } }
    public class NotFoundResult : IActionResult { public int StatusCode => 404; }
    public class BadRequestResult : IActionResult { public int StatusCode => 400; }
    public class OkObjectResult(object? value) : IActionResult { public object? Value => value; }
    public class JsonResult(object? value) : IActionResult { public object? Value => value; }
    public class ContentResult : IActionResult { public string? Content { get; set; } }
    public class RedirectResult(string url, bool permanent = false) : IActionResult { public string Url => url; public bool Permanent => permanent; }
    public class RedirectToActionResult(string action, string? controller, object? values, bool permanent) : IActionResult { public string ActionName => action; public string? ControllerName => controller; public object? RouteValues => values; public bool Permanent => permanent; }
    public class RedirectToRouteResult(string name, object? values, bool permanent) : IActionResult { public string RouteName => name; public object? RouteValues => values; public bool Permanent => permanent; }

    public class Bag : Dictionary<string, object?> { public new object? this[string key] { get => TryGetValue(key, out var v) ? v : null; set => base[key] = value; } }
    public class ModelStateDictionary
    {
        public Dictionary<string, List<string>> Errors { get; } = new();
        public bool IsValid => Errors.Count == 0;
        public int ErrorCount => Errors.Values.Sum(x => x.Count);
        public void AddModelError(string key, string message) { if (!Errors.TryGetValue(key, out var l)) Errors[key] = l = new(); l.Add(message); }
    }
    public abstract class ControllerBase
    {
        public HttpContext HttpContext { get; internal set; } = new();
        public HttpRequest Request => HttpContext.Request;
        public HttpResponse Response => HttpContext.Response;
        public ModelStateDictionary ModelState { get; } = new();
        public NotFoundResult NotFound() => new();
        public BadRequestResult BadRequest() => new();
        public OkObjectResult Ok(object? value = null) => new(value);
        public ContentResult Content(string text) => new() { Content = text };
        public RedirectResult Redirect(string url) => new(url);
        public RedirectResult RedirectPermanent(string url) => new(url, true);
        public RedirectToActionResult RedirectToAction(string action) => new(action, null, null, false);
        public RedirectToActionResult RedirectToAction(string action, object? values) => new(action, null, values, false);
        public RedirectToActionResult RedirectToAction(string action, string? controller, object? values = null) => new(action, controller, values, false);
        public RedirectToActionResult RedirectToActionPermanent(string action) => new(action, null, null, true);
        public RedirectToActionResult RedirectToActionPermanent(string action, string? controller, object? values = null) => new(action, controller, values, true);
        public RedirectToRouteResult RedirectToRoute(string name, object? values = null) => new(name, values, false);
        public RedirectToRouteResult RedirectToRoutePermanent(string name, object? values = null) => new(name, values, true);
    }
    public abstract class Controller : ControllerBase
    {
        public Bag ViewData { get; } = new();
        public Bag TempData { get; } = Server.TempData;
        public ViewResult View() => new();
        public ViewResult View(string name) => new() { ViewName = name };
        public ViewResult View(object? model) => new() { Model = model };
        public ViewResult View(string name, object? model) => new() { ViewName = name, Model = model };
        public JsonResult Json(object? value) => new(value);
    }
    public interface IViewComponentResult { }
    public class ContentViewComponentResult(string text) : IViewComponentResult { public override string ToString() => text; }
    public class ViewViewComponentResult(object? model) : IViewComponentResult { public override string ToString() => "view with " + Server.Describe(model); }
    public abstract class ViewComponent
    {
        public IViewComponentResult Content(string text) => new ContentViewComponentResult(text);
        public IViewComponentResult View(object? model = null) => new ViewViewComponentResult(model);
    }
    public class RouteAttribute(string template) : Attribute { public string? Template => template; public string? Name { get; set; } }
    public abstract class HttpMethodAttribute(string method, string? template) : Attribute { public string Method => method; public string? Template => template; public string? Name { get; set; } }
    public class HttpGetAttribute(string? template = null) : HttpMethodAttribute("GET", template) { }
    public class HttpPostAttribute(string? template = null) : HttpMethodAttribute("POST", template) { }
    public class ValidateAntiForgeryTokenAttribute : Attribute { }
    public class ActionNameAttribute(string name) : Attribute { public string Name => name; }
    public class BindAttribute(string names) : Attribute { public string[] Names => names.Split(',', StringSplitOptions.TrimEntries); }
    public class FromRouteAttribute : Attribute { }
    public class FromQueryAttribute : Attribute { }
    public class FromFormAttribute : Attribute { }
    public class FromBodyAttribute : Attribute { }
}

namespace Microsoft.AspNetCore.Razor.TagHelpers
{
    public enum TagMode { StartTagAndEndTag, SelfClosing, StartTagOnly }
    public class TagHelperContext { }
    public class TagHelperContent { internal string Html = ""; public TagHelperContent SetContent(string text) { Html = System.Net.WebUtility.HtmlEncode(text); return this; } public TagHelperContent SetHtmlContent(string html) { Html = html; return this; } }
    public class TagHelperAttributeList { internal List<(string Name, object? Value)> List = new(); public void SetAttribute(string name, object? value) { List.RemoveAll(a => a.Name == name); List.Add((name, value)); } public bool RemoveAll(string name) => List.RemoveAll(a => a.Name == name) > 0; }
    public class TagHelperOutput(string tag)
    {
        public string? TagName { get; set; } = tag;
        public TagMode TagMode { get; set; } = TagMode.SelfClosing;
        public TagHelperAttributeList Attributes { get; } = new();
        public TagHelperContent Content { get; } = new();
        public override string ToString()
        {
            string a = string.Concat(Attributes.List.Select(x => $" {x.Name}=\"{System.Net.WebUtility.HtmlEncode(Convert.ToString(x.Value, CultureInfo.InvariantCulture))}\""));
            return TagMode == TagMode.SelfClosing ? $"<{TagName}{a} />" : $"<{TagName}{a}>{Content.Html}</{TagName}>";
        }
    }
    public abstract class TagHelper { public virtual void Process(TagHelperContext context, TagHelperOutput output) { } }
}

namespace Microsoft.Extensions.Diagnostics.HealthChecks
{
    public class HealthCheckContext { }
    public record HealthCheckResult(string Status, string? Description)
    {
        public static HealthCheckResult Healthy(string? description = null) => new("Healthy", description);
        public static HealthCheckResult Degraded(string? description = null) => new("Degraded", description);
        public static HealthCheckResult Unhealthy(string? description = null) => new("Unhealthy", description);
        public override string ToString() => $"{Status}: {Description}";
    }
    public interface IHealthCheck { Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default); }
}

namespace Microsoft.AspNetCore.Builder
{
    using Microsoft.Extensions.DependencyInjection;

    internal class Endpoint
    {
        public string Method = "GET", Pattern = "", Name = "";
        public Delegate? Code; public Type? Controller; public MethodInfo? Action; public bool Conventional;
    }

    public class WebApplicationBuilder
    {
        public IServiceCollection Services { get; } = new Services();
        public WebApplication Build() => Server.App = new WebApplication((Services)Services);
    }

    public class WebApplication
    {
        internal readonly Services services; internal readonly List<Endpoint> endpoints = new(); internal readonly List<Func<RequestDelegate, RequestDelegate>> pipeline = new();
        internal WebApplication(Services s) => services = s;
        public static WebApplicationBuilder CreateBuilder(string[]? args = null) => new();
        public IServiceProvider Services => new Provider(services);
        public ILogger Logger { get; } = new PageLogger<WebApplication>();
        public void MapGet(string pattern, Delegate handler) => endpoints.Add(new() { Pattern = pattern, Code = handler });
        public void MapPost(string pattern, Delegate handler) => endpoints.Add(new() { Method = "POST", Pattern = pattern, Code = handler });
        public void Use(Func<HttpContext, RequestDelegate, Task> step) => pipeline.Add(next => context => step(context, next));
        public void Use(Func<HttpContext, Func<Task>, Task> step) => pipeline.Add(next => context => step(context, () => next(context)));
        public void UseMiddleware<T>() => pipeline.Add(next =>
        {
            var one = new Provider(services).Build(typeof(T), next); var m = typeof(T).GetMethod("InvokeAsync") ?? throw new InvalidOperationException($"{typeof(T).Name} needs a public method InvokeAsync(HttpContext context).");
            return context => (Task)Provider.Invoke(() => m.Invoke(one, m.GetParameters().Select(p => p.ParameterType == typeof(HttpContext) ? context : context.RequestServices.GetService(p.ParameterType)).ToArray()))!;
        });
        public void UseDefaultFiles() { }
        public void UseStaticFiles() { }
        public void UseHttpsRedirection() { }
        public void UseRouting() { }
        public void UseAuthorization() { }
        public void MapStaticAssets() { }
        public void MapControllers() { }
        public void MapControllerRoute(string name, string pattern) { }
        public void Run() => Console.WriteLine("Now listening on: http://localhost:5000");
    }

    // Sends requests to your app, like curl or a browser.
    public static class Server
    {
        static WebApplication? app;
        internal static WebApplication App { get => app ??= new(new Services()); set => app = value; }
        public static Bag TempData { get; } = new();
        public static Bag ViewData { get; private set; } = new();
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web) { TypeInfoResolver = new DefaultJsonTypeInfoResolver() };

        static string Json(object? value, JsonSerializerOptions options) => Regex.Replace(JsonSerializer.Serialize(value, options), @"\\u([0-9A-F]{4})", m => (char)Convert.ToInt32(m.Groups[1].Value, 16) is var c && c == '"' ? "\\\"" : c < ' ' ? m.Value : c.ToString());

        public static void Get(string address) => Console.WriteLine($"GET {address} -> {Send("GET", address, "")}");
        public static void Post(string address, string body = "") => Console.WriteLine($"POST {address} -> {Send("POST", address, body)}");

        public static string Send(string method, string address, string body)
        {
            var context = new HttpContext(); var parts = address.Split('?', 2);
            context.Request.Method = method; context.Request.Path = parts[0]; context.Request.Body = body; context.Request.Headers["User-Agent"] = "this page";
            if (parts.Length > 1) { context.Request.QueryString = "?" + parts[1]; Pairs(parts[1], context.Request.Query); }
            if (!body.TrimStart().StartsWith('{')) Pairs(body, context.Request.Form, context.Request.All);
            context.RequestServices = new Provider(App.services);
            string note = "";
            RequestDelegate run = c => { note = Endpoint(c); return Task.CompletedTask; };
            try
            {
                foreach (var step in Enumerable.Reverse(App.pipeline)) run = step(run);
                var task = run(context); if (task.IsFaulted) task.GetAwaiter().GetResult();
            }
            catch (Exception e) { return $"500 Internal Server Error, {e.GetType().Name}: {e.Message}"; }
            var r = context.Response; string where = r.Headers.TryGetValue("Location", out var l) ? $", Location: {l}" : "";
            return $"{r.StatusCode} {Name(r.StatusCode)}{where}{(r.Text != "" ? ", " + r.Text : note != "" ? ", " + note : "")}";
        }

        static void Pairs(string text, Dictionary<string, string> into, List<(string, string)>? all = null)
        {
            static string Text(string s) => Uri.UnescapeDataString(s.Replace('+', ' '));
            foreach (var p in text.Split('&', StringSplitOptions.RemoveEmptyEntries)) { var kv = p.Split('=', 2); string k = Text(kv[0]), v = kv.Length > 1 ? Text(kv[1]) : ""; into.TryAdd(k, v); all?.Add((k, v)); }
        }
        static string Name(int s) => s switch { 200 => "OK", 201 => "Created", 204 => "No Content", 301 => "Moved Permanently", 302 => "Found", 400 => "Bad Request", 403 => "Forbidden", 404 => "Not Found", 405 => "Method Not Allowed", 500 => "Internal Server Error", 503 => "Service Unavailable", _ => "" };

        // ---- choosing the endpoint ----
        static List<Endpoint> All()
        {
            var list = App.endpoints.ToList();
            foreach (var t in ((AppDomain.CurrentDomain.GetData("book.program") as Assembly) ?? typeof(Server).Assembly).GetTypes().Where(t => t.IsSubclassOf(typeof(ControllerBase)) && !t.IsAbstract))
            {
                string name = t.Name.EndsWith("Controller") ? t.Name[..^10] : t.Name; string? start = t.GetCustomAttribute<RouteAttribute>()?.Template?.Replace("[controller]", name);
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(m => !m.IsSpecialName))
                {
                    var http = m.GetCustomAttribute<HttpMethodAttribute>(); var route = m.GetCustomAttribute<RouteAttribute>(); string? own = http?.Template ?? route?.Template; string method = http?.Method ?? "ANY";
                    if (start is null && own is null) list.Add(new() { Method = method, Pattern = $"{name}/{m.GetCustomAttribute<ActionNameAttribute>()?.Name ?? m.Name}/{{id?}}", Controller = t, Action = m, Conventional = true });
                    else list.Add(new() { Method = method, Pattern = own is not null && own.StartsWith('/') ? own[1..] : string.Join("/", new[] { start, own }.Where(x => !string.IsNullOrEmpty(x))), Controller = t, Action = m, Name = http?.Name ?? route?.Name ?? "" });
                }
            }
            return list;
        }
        static string[] Cut(string pattern)
        {
            var parts = new List<string>(); int depth = 0; string now = "";
            foreach (char c in pattern.Trim('/')) { if (c == '{') depth++; if (c == '}') depth--; if (c == '/' && depth == 0) { parts.Add(now); now = ""; } else now += c; }
            if (now != "" || parts.Count > 0) parts.Add(now); return parts.ToArray();
        }
        static (Dictionary<string, string> Values, int Score)? Match(Endpoint e, string path)
        {
            var have = path.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries).Select(Uri.UnescapeDataString).ToList(); var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); int score = 0;
            if (e.Conventional) { if (have.Count == 0) have.Add("Home"); if (have.Count == 1) have.Add("Index"); }
            var want = Cut(e.Pattern);
            for (int i = 0; i < want.Length; i++)
            {
                string w = want[i];
                if (!w.StartsWith('{')) { if (i >= have.Count || !w.Equals(have[i], StringComparison.OrdinalIgnoreCase)) return null; score = score * 4 + 3; continue; }
                w = w[1..^1]; if (w.StartsWith('*')) { values[w.TrimStart('*')] = string.Join("/", have.Skip(i)); return (values, score * 4); }
                string? standard = null; int eq = w.IndexOf('='); if (eq > 0 && !w.Contains('(')) { standard = w[(eq + 1)..]; w = w[..eq]; }
                bool optional = w.EndsWith('?'); if (optional) w = w[..^1];
                var rules = Regex.Matches(w, @"[^:(]+(\((?:[^()]|\((?:[^()]|\([^()]*\))*\))*\))?").Select(m => m.Value).ToArray();
                if (i >= have.Count) { if (standard is not null) values[rules[0]] = standard; else if (!optional) return null; continue; }
                if (rules.Skip(1).Any(r => !Fits(r, have[i]))) return null;
                values[rules[0]] = have[i]; score = score * 4 + (rules.Length > 1 ? 2 : 1);
            }
            return have.Count > want.Length ? null : (values, score);
        }
        static bool Fits(string rule, string v)
        {
            int p = rule.IndexOf('('); string name = p < 0 ? rule : rule[..p], arg = p < 0 ? "" : rule[(p + 1)..^1]; var n = arg.Split(',');
            return name switch
            {
                "int" => int.TryParse(v, NumberStyles.AllowLeadingSign, Inv, out _), "decimal" => decimal.TryParse(v, NumberStyles.Number, Inv, out _), "bool" => bool.TryParse(v, out _), "datetime" => DateTime.TryParse(v, Inv, out _),
                "alpha" => v.All(char.IsAsciiLetter), "min" => long.TryParse(v, out var a) && a >= long.Parse(arg), "max" => long.TryParse(v, out var b) && b <= long.Parse(arg), "range" => long.TryParse(v, out var c) && c >= long.Parse(n[0]) && c <= long.Parse(n[1]),
                "length" => n.Length == 1 ? v.Length == int.Parse(arg) : v.Length >= int.Parse(n[0]) && v.Length <= int.Parse(n[1]), "minlength" => v.Length >= int.Parse(arg), "maxlength" => v.Length <= int.Parse(arg),
                "regex" => Regex.IsMatch(v, arg, RegexOptions.IgnoreCase), _ => throw new InvalidOperationException($"The constraint reference '{name}' could not be resolved to a type."),
            };
        }

        // ---- running it ----
        static string Endpoint(HttpContext c)
        {
            var fits = All().Select(e => (e, m: Match(e, c.Request.Path))).Where(x => x.m is not null).ToList(); var right = fits.Where(x => x.e.Method == "ANY" || x.e.Method == c.Request.Method).OrderByDescending(x => x.m!.Value.Score).ToList();
            if (right.Count == 0) { c.Response.StatusCode = fits.Any(x => x.e.Code is not null) ? 405 : 404; return ""; }
            var best = right.Where(x => x.m!.Value.Score == right[0].m!.Value.Score).ToList(); if (best.Count(x => x.e.Method != "ANY") is var k && k == 1) best = best.Where(x => x.e.Method != "ANY").ToList();
            if (best.Count > 1) throw new AmbiguousMatchException("The request matched multiple endpoints.");
            var (e, match) = best[0]; var route = match!.Value.Values;
            if (e.Code is not null)
            {
                var args = new List<object?>();
                foreach (var p in e.Code.Method.GetParameters().Where(p => p.ParameterType.Name != "Closure"))
                {
                    if (!Bind(p, route, c, null, out var v, out string why)) { c.Response.StatusCode = 400; return why; }
                    args.Add(v);
                }
                var made = Provider.Invoke(() => e.Code.DynamicInvoke(args.ToArray())); if (made is Task t) { t.GetAwaiter().GetResult(); made = t.GetType().GetProperty("Result")?.GetValue(t); if (made?.GetType().Name == "VoidTaskResult") made = null; }
                if (made is Answer a) { c.Response.StatusCode = a.Status; if (a.Location is not null) c.Response.Headers["Location"] = a.Location; return a.Body is null ? "" : a.Plain ? a.Body.ToString()! : Json(a.Body, Web); }
                return made is null ? "" : made is string s ? s : Json(made, Web);
            }
            var controller = (ControllerBase)((Provider)c.RequestServices).Build(e.Controller!); controller.HttpContext = c;
            var given = e.Action!.GetParameters().Select(p => { Bind(p, route, c, controller, out var v, out _); return v; }).ToArray();
            var result = Provider.Invoke(() => e.Action.Invoke(controller, given)); if (result is Task w) { w.GetAwaiter().GetResult(); result = w.GetType().GetProperty("Result")?.GetValue(w); }
            if (controller is Controller full) ViewData = full.ViewData;
            string own = e.Controller!.Name.Replace("Controller", "");
            switch (result)
            {
                case ViewResult v:
                    string errors = string.Join(" ", controller.ModelState.Errors.SelectMany(x => x.Value.Select(m => $"[{(x.Key == "" ? "form" : x.Key)}: {m}]")));
                    return $"view {v.ViewName ?? e.Action.Name}{(v.Model is null ? "" : ": " + Describe(v.Model))}{(errors == "" ? "" : " " + errors)}";
                case NotFoundResult: c.Response.StatusCode = 404; return "";
                case BadRequestResult: c.Response.StatusCode = 400; return "";
                case ContentResult t2: return t2.Content ?? "";
                case JsonResult j: return Json(j.Value, Web);
                case OkObjectResult o: return Json(o.Value, Web);
                case RedirectResult r: c.Response.StatusCode = r.Permanent ? 301 : 302; c.Response.Headers["Location"] = r.Url; return "";
                case RedirectToActionResult r: c.Response.StatusCode = r.Permanent ? 301 : 302; c.Response.Headers["Location"] = Address(x => x.Action is not null && x.Method != "POST" && (x.Action.GetCustomAttribute<ActionNameAttribute>()?.Name ?? x.Action.Name) == r.ActionName && x.Controller!.Name == (r.ControllerName ?? own) + "Controller", r.RouteValues); return "";
                case RedirectToRouteResult r: c.Response.StatusCode = r.Permanent ? 301 : 302; c.Response.Headers["Location"] = Address(x => x.Name == r.RouteName, r.RouteValues); return "";
                default: return result?.ToString() ?? "";
            }
        }
        static string Address(Func<Endpoint, bool> which, object? values)
        {
            var left = values is null ? new() : values.GetType().GetProperties().ToDictionary(p => p.Name, p => Convert.ToString(p.GetValue(values), Inv) ?? "", StringComparer.OrdinalIgnoreCase);
            foreach (var e in All().Where(which))
            {
                var rest = new Dictionary<string, string>(left, StringComparer.OrdinalIgnoreCase); var parts = new List<string>(); bool ok = true;
                foreach (var p in Cut(e.Pattern)) { if (!p.StartsWith('{')) { parts.Add(p); continue; } string n = Regex.Match(p, @"\w+").Value; if (rest.Remove(n, out var v)) parts.Add(v); else if (!p.Contains('?') && !p.Contains('=')) ok = false; }
                if (!ok) continue;
                if (e.Conventional && parts.Count == 2 && parts[1] == "Index") { parts.RemoveAt(1); if (parts[0] == "Home") parts.Clear(); }
                return "/" + string.Join("/", parts) + (rest.Count == 0 ? "" : "?" + string.Join("&", rest.Select(x => $"{x.Key}={Uri.EscapeDataString(x.Value)}")));
            }
            throw new InvalidOperationException("No route matches the supplied values.");
        }

        // ---- turning text into parameters ----
        static bool Simple(Type t) { t = Nullable.GetUnderlyingType(t) ?? t; return t == typeof(string) || t == typeof(decimal) || t == typeof(DateOnly) || t == typeof(DateTime) || t == typeof(TimeOnly) || t == typeof(Guid) || t.IsPrimitive || t.IsEnum; }
        static bool Convert_(string text, Type t, out object? value)
        {
            value = null; var u = Nullable.GetUnderlyingType(t) ?? t; if (u == typeof(string)) { value = text; return true; }
            if (text == "") return u != t;
            try { value = u == typeof(DateOnly) ? DateOnly.Parse(text, Inv) : u == typeof(DateTime) ? DateTime.Parse(text, Inv) : u == typeof(TimeOnly) ? TimeOnly.Parse(text, Inv) : u == typeof(Guid) ? Guid.Parse(text) : u == typeof(bool) ? text.Split(',')[0] is "true" or "True" or "on" : u.IsEnum ? Enum.Parse(u, text, true) : Convert.ChangeType(text, u, Inv); return true; }
            catch (Exception e) when (e is FormatException or OverflowException or ArgumentException) { return false; }
        }
        static bool Bind(ParameterInfo p, Dictionary<string, string> route, HttpContext c, ControllerBase? controller, out object? value, out string why)
        {
            var t = p.ParameterType; why = ""; value = t.IsValueType && Nullable.GetUnderlyingType(t) is null ? Activator.CreateInstance(t) : null; string name = p.Name!;
            if (t == typeof(HttpContext)) { value = c; return true; }
            if (t == typeof(HttpRequest)) { value = c.Request; return true; }
            if (t == typeof(CancellationToken)) return true;
            if (Simple(t))
            {
                bool any = !p.GetCustomAttributes().Any(a => a is FromRouteAttribute or FromQueryAttribute or FromFormAttribute); string? text = null;
                if (any || p.IsDefined(typeof(FromFormAttribute))) c.Request.Form.TryGetValue(name, out text);
                if (text is null && (any || p.IsDefined(typeof(FromRouteAttribute)))) route.TryGetValue(name, out text);
                if (text is null && (any || p.IsDefined(typeof(FromQueryAttribute)))) c.Request.Query.TryGetValue(name, out text);
                if (text is null || (controller is not null && text.Trim() == "" && t == typeof(string)))
                {
                    if (p.HasDefaultValue) { value = p.DefaultValue; return true; }
                    if (controller is not null || new NullabilityInfoContext().Create(p).WriteState == NullabilityState.Nullable) return true;
                    why = $"Required parameter \"{t.Name} {name}\" was not provided."; return false;
                }
                if (Convert_(text, t, out var made)) { value = made; return true; }
                why = $"Failed to bind parameter \"{t.Name} {name}\" from \"{text}\"."; controller?.ModelState.AddModelError(name, $"The value '{text}' is not valid."); return false;
            }
            if (controller is null)
            {
                value = c.RequestServices.GetService(t); if (value is not null) return true;
                try { value = JsonSerializer.Deserialize(c.Request.Body, t, Web); return value is not null; } catch (JsonException) { why = $"Failed to read parameter \"{t.Name} {name}\" from the request body as JSON."; return false; }
            }
            value = Activator.CreateInstance(t)!; var bad = new HashSet<string>();
            var allowed = p.GetCustomAttribute<BindAttribute>()?.Names; foreach (var q in t.GetProperties().Where(q => q.CanWrite && Simple(q.PropertyType) && (allowed is null || allowed.Contains(q.Name))))
            {
                if (!c.Request.Form.TryGetValue(q.Name, out var text) && !route.TryGetValue(q.Name, out text) && !c.Request.Query.TryGetValue(q.Name, out text)) continue;
                if (q.PropertyType == typeof(string) && text.Trim() == "") { q.SetValue(value, null); continue; }
                if (Convert_(text, q.PropertyType, out var made)) q.SetValue(value, made); else { bad.Add(q.Name); controller.ModelState.AddModelError(q.Name, $"The value '{text}' is not valid for {q.GetCustomAttribute<DisplayAttribute>()?.Name ?? q.Name}."); }
            }
            foreach (var q in t.GetProperties().Where(q => q.CanWrite && q.PropertyType == typeof(List<string>)))
            {
                var many = c.Request.All.Where(x => x.Name.Equals(q.Name, StringComparison.OrdinalIgnoreCase)).Select(x => x.Value).ToList(); if (many.Count > 0) q.SetValue(value, many);
            }
            foreach (var q in t.GetProperties().Where(q => !bad.Contains(q.Name)))
            {
                // A string without a question mark must have a value, even without [Required].
                if (q.PropertyType == typeof(string) && q.CanWrite && !q.IsDefined(typeof(RequiredAttribute)) && string.IsNullOrWhiteSpace((string?)q.GetValue(value)) && new NullabilityInfoContext().Create(q).WriteState == NullabilityState.NotNull) { controller.ModelState.AddModelError(q.Name, $"The {q.GetCustomAttribute<DisplayAttribute>()?.Name ?? q.Name} field is required."); continue; }
                var results = new List<ValidationResult>(); Validator.TryValidateProperty(q.GetValue(value), new ValidationContext(value) { MemberName = q.Name }, results); if (results.Count == 0) continue;
                foreach (var r in results) controller.ModelState.AddModelError(q.Name, r.ErrorMessage ?? "Not valid.");
            }
            // Rules about several fields run only when every single field is right.
            if (controller.ModelState.IsValid && value is IValidatableObject whole)
                foreach (var r in whole.Validate(new ValidationContext(value))) foreach (var n in r.MemberNames.DefaultIfEmpty("")) controller.ModelState.AddModelError(n, r.ErrorMessage ?? "Not valid.");
            return true;
        }

        // ---- a short text for a model ----
        public static string Describe(object? model)
        {
            if (model is null) return "nothing";
            if (model is string s) return s;
            if (model is IEnumerable many) { var list = many.Cast<object>().Select(Describe).ToList(); return list.Count == 0 ? "an empty list" : string.Join(", ", list); }
            var title = model.GetType().GetProperty("Title") ?? model.GetType().GetProperty("Name");
            return title is not null ? title.GetValue(model)?.ToString() ?? "an empty form" : Simple(model.GetType()) ? Convert.ToString(model, Inv)! : model.GetType().Name;
        }
        // Runs one tag helper, and gives the HTML it writes.
        public static string Html(Microsoft.AspNetCore.Razor.TagHelpers.TagHelper helper) { var o = new Microsoft.AspNetCore.Razor.TagHelpers.TagHelperOutput(helper.GetType().Name.Replace("TagHelper", "").ToLowerInvariant()); helper.Process(new(), o); return o.ToString(); }
    }
}
