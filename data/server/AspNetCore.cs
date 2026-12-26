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
using System.Security.Claims;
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
        public ClaimsPrincipal User { get; set; } = new(new ClaimsIdentity());
        public IServiceProvider RequestServices { get; internal set; } = null!;
    }
    public delegate Task RequestDelegate(HttpContext context);
    public interface IHttpContextAccessor { HttpContext? HttpContext { get; set; } }
    internal class ContextHolder : IHttpContextAccessor { public HttpContext? HttpContext { get; set; } }
    public static class StatusCodes
    {
        public const int Status200OK = 200, Status201Created = 201, Status204NoContent = 204, Status302Found = 302, Status400BadRequest = 400, Status401Unauthorized = 401, Status403Forbidden = 403, Status404NotFound = 404,
            Status409Conflict = 409, Status413PayloadTooLarge = 413, Status415UnsupportedMediaType = 415, Status429TooManyRequests = 429, Status500InternalServerError = 500, Status503ServiceUnavailable = 503;
    }

    public interface IResult { }
    internal record Answer(int Status, object? Body = null, string? Location = null, bool Plain = false) : IResult;

    public static class Results
    {
        public static IResult Ok(object? value = null) => new Answer(200, value);
        public static IResult Json(object? value, object? options = null, string? contentType = null, int? statusCode = null) => new Answer(statusCode ?? 200, value);
        public static IResult Text(string text) => new Answer(200, text, Plain: true);
        public static IResult Content(string text, string? contentType = null) => new Answer(200, text, Plain: true);
        public static IResult Created(string? uri, object? value) => new Answer(201, value, uri);
        public static IResult NoContent() => new Answer(204);
        public static IResult BadRequest(object? error = null) => new Answer(400, error);
        public static IResult NotFound(object? value = null) => new Answer(404, value);
        public static IResult Redirect(string url, bool permanent = false) => new Answer(permanent ? 301 : 302, null, url);
        public static IResult Conflict(object? error = null) => new Answer(409, error);
        public static IResult Unauthorized() => new Answer(401);
        public static IResult StatusCode(int statusCode) => new Answer(statusCode);
    }
    public static class TypedResults
    {
        public static HttpResults.Ok<T> Ok<T>(T value) => new(value);
        public static HttpResults.Created<T> Created<T>(string? uri, T value) => new(uri, value);
        public static HttpResults.NoContent NoContent() => new();
        public static HttpResults.NotFound NotFound() => new();
        public static HttpResults.BadRequest<T> BadRequest<T>(T error) => new(error);
        public static HttpResults.Conflict Conflict() => new();
    }
}

namespace Microsoft.AspNetCore.Http.HttpResults
{
    internal interface ITyped { Answer Answer { get; } }
    public class Ok<T>(T value) : IResult, ITyped { public T Value => value; public int StatusCode => 200; Answer ITyped.Answer => new(200, value); }
    public class Created<T>(string? uri, T value) : IResult, ITyped { public string? Location => uri; public T Value => value; public int StatusCode => 201; Answer ITyped.Answer => new(201, value, uri); }
    public class NoContent : IResult, ITyped { public int StatusCode => 204; Answer ITyped.Answer => new(204); }
    public class NotFound : IResult, ITyped { public int StatusCode => 404; Answer ITyped.Answer => new(404); }
    public class Conflict : IResult, ITyped { public int StatusCode => 409; Answer ITyped.Answer => new(409); }
    public class BadRequest<T>(T error) : IResult, ITyped { public T Value => error; public int StatusCode => 400; Answer ITyped.Answer => new(400, error); }
    public class Results<T1, T2> : IResult, ITyped where T1 : IResult where T2 : IResult
    {
        public IResult Result { get; } Results(IResult r) => Result = r; Answer ITyped.Answer => ((ITyped)Result).Answer;
        public static implicit operator Results<T1, T2>(T1 r) => new(r); public static implicit operator Results<T1, T2>(T2 r) => new(r);
    }
    public class Results<T1, T2, T3> : IResult, ITyped where T1 : IResult where T2 : IResult where T3 : IResult
    {
        public IResult Result { get; } Results(IResult r) => Result = r; Answer ITyped.Answer => ((ITyped)Result).Answer;
        public static implicit operator Results<T1, T2, T3>(T1 r) => new(r); public static implicit operator Results<T1, T2, T3>(T2 r) => new(r); public static implicit operator Results<T1, T2, T3>(T3 r) => new(r);
    }
}

// ---- who is signed in (Chapter 25) ----
namespace System.Security.Claims { public static class PrincipalExtensions { public static string? FindFirstValue(this ClaimsPrincipal principal, string claimType) => principal.FindFirst(claimType)?.Value; } }

namespace Microsoft.AspNetCore.Authorization
{
    public class AuthorizeAttribute : Attribute { public string? Roles { get; set; } public string? Policy { get; set; } }
    public class AllowAnonymousAttribute : Attribute { }
    public class AuthorizationPolicy { internal List<string[]> Roles = new(); }
    public class AuthorizationPolicyBuilder
    {
        readonly AuthorizationPolicy policy = new();
        public AuthorizationPolicyBuilder RequireAuthenticatedUser() => this;
        public AuthorizationPolicyBuilder RequireRole(params string[] roles) { policy.Roles.Add(roles); return this; }
        public AuthorizationPolicy Build() => policy;
    }
    public class AuthorizationOptions
    {
        public AuthorizationPolicy? FallbackPolicy { get; set; }
        internal Dictionary<string, AuthorizationPolicy> Named = new();
        public void AddPolicy(string name, Action<AuthorizationPolicyBuilder> make) { var b = new AuthorizationPolicyBuilder(); make(b); Named[name] = b.Build(); }
    }
}

namespace Microsoft.AspNetCore.Authentication
{
    public class AuthenticationProperties { public bool IsPersistent { get; set; } }
    public class AuthenticationBuilder { }
    public static class AuthenticationExtensions
    {
        public static Task SignInAsync(this HttpContext context, string? scheme, ClaimsPrincipal principal, AuthenticationProperties? properties = null) { Server.User = principal; return Task.CompletedTask; }
        public static Task SignOutAsync(this HttpContext context, string? scheme = null) { Server.SignOut(); return Task.CompletedTask; }
    }
}
namespace Microsoft.AspNetCore.Authentication.Cookies
{
    public static class CookieAuthenticationDefaults { public const string AuthenticationScheme = "Cookies"; }
    public class CookieBuilder { public string? Name { get; set; } public bool HttpOnly { get; set; } = true; }
    public class CookieAuthenticationOptions { public CookieBuilder Cookie { get; } = new(); public string LoginPath { get; set; } = "/Account/Login"; public string AccessDeniedPath { get; set; } = "/Account/AccessDenied"; public TimeSpan ExpireTimeSpan { get; set; } = TimeSpan.FromDays(14); public bool SlidingExpiration { get; set; } = true; }
}

namespace Microsoft.AspNetCore.Identity
{
    public enum PasswordVerificationResult { Failed, Success, SuccessRehashNeeded }
    public interface IPasswordHasher<TUser> where TUser : class { string HashPassword(TUser user, string password); PasswordVerificationResult VerifyHashedPassword(TUser user, string hashedPassword, string providedPassword); }
    // The same recipe as the real one: a random salt, and many rounds. Only 1,000 rounds here, because a page is slower than a server. The real one uses 100,000.
    public class PasswordHasher<TUser> : IPasswordHasher<TUser> where TUser : class
    {
        const int Rounds = 1000;
        public string HashPassword(TUser user, string password)
        {
            byte[] salt = System.Security.Cryptography.RandomNumberGenerator.GetBytes(16); var all = new byte[61]; all[0] = 1; Put(all, 1, 2); Put(all, 5, Rounds); Put(all, 9, 16); salt.CopyTo(all, 13); Key(password, salt, Rounds).CopyTo(all, 29); return Convert.ToBase64String(all);
        }
        public PasswordVerificationResult VerifyHashedPassword(TUser user, string hashedPassword, string providedPassword)
        {
            byte[] all; try { all = Convert.FromBase64String(hashedPassword); } catch (FormatException) { return PasswordVerificationResult.Failed; }
            if (all.Length != 61) return PasswordVerificationResult.Failed;
            int rounds = all[5] << 24 | all[6] << 16 | all[7] << 8 | all[8];
            return !System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(Key(providedPassword, all[13..29], rounds), all.AsSpan(29)) ? PasswordVerificationResult.Failed : rounds < Rounds ? PasswordVerificationResult.SuccessRehashNeeded : PasswordVerificationResult.Success;
        }
        static byte[] Key(string password, byte[] salt, int rounds) => System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(password, salt, rounds, System.Security.Cryptography.HashAlgorithmName.SHA512, 32);
        static void Put(byte[] a, int at, int v) { a[at] = (byte)(v >> 24); a[at + 1] = (byte)(v >> 16); a[at + 2] = (byte)(v >> 8); a[at + 3] = (byte)v; }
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
    internal class Services : IServiceCollection { public List<Service> List = new(); public Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions Cookie = new(); public Microsoft.AspNetCore.Authorization.AuthorizationOptions Rules = new(); public bool Checks; }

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
        public static IServiceCollection AddProblemDetails(this IServiceCollection s) => s;
        public static IServiceCollection AddValidation(this IServiceCollection s) { ((Services)s).Checks = true; return s; }
        public static IServiceCollection AddHttpContextAccessor(this IServiceCollection s) => Add(s, "scoped", typeof(IHttpContextAccessor), typeof(ContextHolder));
        public static Microsoft.AspNetCore.Authentication.AuthenticationBuilder AddAuthentication(this IServiceCollection s, string? scheme = null) => new Signs((Services)s);
        class Signs(Services s) : Microsoft.AspNetCore.Authentication.AuthenticationBuilder { public Services S => s; }
        public static Microsoft.AspNetCore.Authentication.AuthenticationBuilder AddCookie(this Microsoft.AspNetCore.Authentication.AuthenticationBuilder b, Action<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>? options = null) { options?.Invoke(((Signs)b).S.Cookie); return b; }
        public static IServiceCollection AddAuthorization(this IServiceCollection s, Action<Microsoft.AspNetCore.Authorization.AuthorizationOptions>? options = null) { options?.Invoke(((Services)s).Rules); return s; }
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
    public abstract class ActionResult : IActionResult { }
    public class StatusCodeResult(int status) : ActionResult { public int StatusCode => status; }
    public class ObjectResult(object? value) : ActionResult { public object? Value => value; public int? StatusCode { get; set; } }
    public class NotFoundResult() : StatusCodeResult(404) { }
    public class BadRequestResult() : StatusCodeResult(400) { }
    public class NoContentResult() : StatusCodeResult(204) { }
    public class ConflictResult() : StatusCodeResult(409) { }
    public class UnauthorizedResult() : StatusCodeResult(401) { }
    public class ForbidResult : ActionResult { }
    public class OkObjectResult : ObjectResult { public OkObjectResult(object? value) : base(value) => StatusCode = 200; }
    public class CreatedAtActionResult : ObjectResult { public CreatedAtActionResult(string? action, object? values, object? value) : base(value) { StatusCode = 201; ActionName = action; RouteValues = values; } public string? ActionName { get; } public object? RouteValues { get; } }
    public class LocalRedirectResult(string url) : ActionResult { public string Url => url; }
    public class ActionResult<T>
    {
        ActionResult(T? value, ActionResult? result) { Value = value; Result = result; }
        public T? Value { get; } public ActionResult? Result { get; }
        public static implicit operator ActionResult<T>(T value) => new(value, null); public static implicit operator ActionResult<T>(ActionResult result) => new(default, result);
    }
    public class ProblemDetails { public string? Title { get; set; } public int? Status { get; set; } public string? Detail { get; set; } }
    public class ValidationProblemDetails : ProblemDetails { public Dictionary<string, List<string>> Errors { get; set; } = new(); }
    public interface IUrlHelper { bool IsLocalUrl(string? url); }
    internal class Urls : IUrlHelper { public bool IsLocalUrl(string? u) => !string.IsNullOrEmpty(u) && !u.Any(char.IsControl) && (u[0] == '/' ? u.Length == 1 || u[1] is not ('/' or '\\') : u.StartsWith("~/") && (u.Length == 2 || u[2] is not ('/' or '\\'))); }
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
        public ObjectResult BadRequest(object? error) => new(error) { StatusCode = 400 };
        public ObjectResult NotFound(object? value) => new(value) { StatusCode = 404 };
        public NoContentResult NoContent() => new();
        public ConflictResult Conflict() => new();
        public ObjectResult Conflict(object? error) => new(error) { StatusCode = 409 };
        public UnauthorizedResult Unauthorized() => new();
        public ForbidResult Forbid() => new();
        public StatusCodeResult StatusCode(int statusCode) => new(statusCode);
        public CreatedAtActionResult CreatedAtAction(string? actionName, object? routeValues, object? value) => new(actionName, routeValues, value);
        public ObjectResult Problem(string? detail = null, string? instance = null, int? statusCode = null, string? title = null, string? type = null) => new(new ProblemDetails { Title = title ?? Server.Name(statusCode ?? 500), Status = statusCode ?? 500, Detail = detail }) { StatusCode = statusCode ?? 500 };
        public ActionResult ValidationProblem(ModelStateDictionary modelState) => new ObjectResult(new ValidationProblemDetails { Title = "One or more validation errors occurred.", Status = 400, Errors = modelState.Errors }) { StatusCode = 400 };
        public ActionResult ValidationProblem() => ValidationProblem(ModelState);
        public LocalRedirectResult LocalRedirect(string url) => new(url);
        public ClaimsPrincipal User => HttpContext.User;
        public IUrlHelper Url { get; set; } = new Urls();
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
    public class HttpPutAttribute(string? template = null) : HttpMethodAttribute("PUT", template) { }
    public class HttpPatchAttribute(string? template = null) : HttpMethodAttribute("PATCH", template) { }
    public class HttpDeleteAttribute(string? template = null) : HttpMethodAttribute("DELETE", template) { }
    public class ApiControllerAttribute : Attribute { }
    public class AutoValidateAntiforgeryTokenAttribute : Attribute { }
    public class SkipStatusCodePagesAttribute : Attribute { }
    public class ProducesAttribute(string contentType) : Attribute { public string ContentType => contentType; }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class ProducesResponseTypeAttribute(int statusCode) : Attribute { public int StatusCode => statusCode; }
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
        public Delegate? Code; public Type? Controller; public MethodInfo? Action; public bool Conventional, Open; public Microsoft.AspNetCore.Authorization.AuthorizeAttribute? Rule;
        public bool Api => Code is not null || Controller!.IsDefined(typeof(ApiControllerAttribute));
    }
    public class RouteHandlerBuilder
    {
        internal readonly List<Endpoint> For = new();
        public RouteHandlerBuilder AllowAnonymous() { foreach (var e in For) e.Open = true; return this; }
        public RouteHandlerBuilder RequireAuthorization() { foreach (var e in For) e.Rule = new(); return this; }
        public RouteHandlerBuilder WithName(string name) { foreach (var e in For) e.Name = name; return this; }
    }
    public interface IEndpointRouteBuilder { RouteHandlerBuilder Map(string method, string pattern, Delegate handler); }
    public class RouteGroupBuilder(IEndpointRouteBuilder on, string prefix) : IEndpointRouteBuilder { public RouteHandlerBuilder Map(string method, string pattern, Delegate handler) => on.Map(method, prefix.TrimEnd('/') + "/" + pattern.TrimStart('/'), handler); }
    public static class EndpointExtensions
    {
        public static RouteGroupBuilder MapGroup(this IEndpointRouteBuilder on, string prefix) => new(on, prefix);
        public static RouteHandlerBuilder MapGet(this IEndpointRouteBuilder on, string pattern, Delegate handler) => on.Map("GET", pattern, handler);
        public static RouteHandlerBuilder MapPost(this IEndpointRouteBuilder on, string pattern, Delegate handler) => on.Map("POST", pattern, handler);
        public static RouteHandlerBuilder MapPut(this IEndpointRouteBuilder on, string pattern, Delegate handler) => on.Map("PUT", pattern, handler);
        public static RouteHandlerBuilder MapDelete(this IEndpointRouteBuilder on, string pattern, Delegate handler) => on.Map("DELETE", pattern, handler);
    }

    public class WebApplicationBuilder
    {
        public IServiceCollection Services { get; } = new Services();
        public WebApplication Build() => Server.App = new WebApplication((Services)Services);
    }

    public class WebApplication : IEndpointRouteBuilder
    {
        internal readonly Services services; internal readonly List<Endpoint> endpoints = new(); internal readonly List<Func<RequestDelegate, RequestDelegate>> pipeline = new();
        internal WebApplication(Services s) => services = s;
        public static WebApplicationBuilder CreateBuilder(string[]? args = null) => new();
        public IServiceProvider Services => new Provider(services);
        public ILogger Logger { get; } = new PageLogger<WebApplication>();
        internal bool Reads, Asks;
        public RouteHandlerBuilder Map(string method, string pattern, Delegate handler) { var e = new Endpoint { Method = method, Pattern = pattern, Code = handler }; endpoints.Add(e); return new() { For = { e } }; }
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
        public void UseAuthentication() { Reads = true; Use((context, next) => { context.User = Server.User; return next(context); }); }
        public void UseAuthorization() { Asks = true; Use((context, next) => Server.Allowed(context) ? next(context) : Task.CompletedTask); }
        public RouteHandlerBuilder MapStaticAssets() => new();
        public void UseStatusCodePages() { }
        public void UseExceptionHandler(string path) { }
        public void UseHsts() { }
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
        static readonly JsonSerializerOptions Short = new(Web) { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };

        static string Json(object? value, JsonSerializerOptions options) => Regex.Replace(JsonSerializer.Serialize(value, options), @"\\u([0-9A-F]{4})", m => (char)Convert.ToInt32(m.Groups[1].Value, 16) is var c && c == '"' ? "\\\"" : c < ' ' ? m.Value : c.ToString());

        public static void Get(string address) => Console.WriteLine($"GET {address} -> {Send("GET", address, "")}");
        public static void Post(string address, string body = "") => Console.WriteLine($"POST {address} -> {Send("POST", address, body)}");
        public static void Put(string address, string body = "") => Console.WriteLine($"PUT {address} -> {Send("PUT", address, body)}");
        // The status, and every header of the answer, like curl -D -
        public static void Headers(string address) { string all = Send("GET", address, ""); Console.WriteLine($"GET {address} -> {Last!.Response.StatusCode} {Name(Last.Response.StatusCode)}"); foreach (var h in Last.Response.Headers) Console.WriteLine($"{h.Key}: {h.Value}"); }
        static HttpContext? Last;
        public static string LastHeader(string name) => Last?.Response.Headers[name] ?? "";
        public static void Delete(string address) => Console.WriteLine($"DELETE {address} -> {Send("DELETE", address, "")}");

        // Who sends the next requests? In a real app, the sign-in cookie says it.
        public static ClaimsPrincipal User { get; internal set; } = new(new ClaimsIdentity());
        public static void SignIn(int id, string name, params string[] roles) => User = new(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, id.ToString()), new Claim(ClaimTypes.Name, name) }.Concat(roles.Select(r => new Claim(ClaimTypes.Role, r))), "Cookies"));
        public static void SignOut() => User = new(new ClaimsIdentity());

        // May this person use the chosen endpoint?
        internal static bool Allowed(HttpContext c)
        {
            var e = All().Select(x => (x, m: Match(x, c.Request.Path))).Where(x => x.m is not null && (x.x.Method == "ANY" || x.x.Method == c.Request.Method)).OrderByDescending(x => x.m!.Value.Score).Select(x => x.x).FirstOrDefault(); if (e is null) return true;
            bool Has<T>() where T : Attribute => e.Action is not null && (e.Action.IsDefined(typeof(T)) || e.Controller!.IsDefined(typeof(T), true));
            if (e.Open || Has<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>()) return true;
            var rules = new[] { e.Rule, e.Action?.GetCustomAttribute<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>(), e.Controller?.GetCustomAttribute<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>() }.Where(x => x is not null).ToList(); var all = App.services.Rules;
            if (rules.Count == 0 && all.FallbackPolicy is null) return true;
            string back = "?ReturnUrl=" + Uri.EscapeDataString(c.Request.Path + c.Request.QueryString);
            if (c.User.Identity?.IsAuthenticated != true) { if (e.Api) c.Response.StatusCode = 401; else { c.Response.StatusCode = 302; c.Response.Headers["Location"] = App.services.Cookie.LoginPath + back; } return false; }
            var roles = rules.Where(x => x!.Roles is not null).Select(x => x!.Roles!.Split(',', StringSplitOptions.TrimEntries)).Concat(rules.Where(x => x!.Policy is not null).SelectMany(x => all.Named.TryGetValue(x!.Policy!, out var p) ? p.Roles : throw new InvalidOperationException($"The AuthorizationPolicy named: '{x.Policy}' was not found."))).Concat(rules.Count == 0 ? all.FallbackPolicy!.Roles : []);
            if (roles.All(r => r.Any(c.User.IsInRole))) return true;
            if (e.Api) c.Response.StatusCode = 403; else { c.Response.StatusCode = 302; c.Response.Headers["Location"] = App.services.Cookie.AccessDeniedPath + back; }
            return false;
        }

        public static string Send(string method, string address, string body)
        {
            var context = Last = new HttpContext(); var parts = address.Split('?', 2);
            context.Request.Method = method; context.Request.Path = parts[0]; context.Request.Body = body; context.Request.Headers["User-Agent"] = "this page";
            if (parts.Length > 1) { context.Request.QueryString = "?" + parts[1]; Pairs(parts[1], context.Request.Query); }
            if (!body.TrimStart().StartsWith('{')) Pairs(body, context.Request.Form, context.Request.All);
            context.RequestServices = new Provider(App.services); if (context.RequestServices.GetService(typeof(IHttpContextAccessor)) is IHttpContextAccessor holder) holder.HttpContext = context;
            if (!App.Reads) context.User = User;
            string note = "";
            RequestDelegate run = c => { if (App.Asks || Allowed(c)) note = Endpoint(c); return Task.CompletedTask; };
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
        internal static string Name(int s) => s switch { 200 => "OK", 201 => "Created", 204 => "No Content", 301 => "Moved Permanently", 302 => "Found", 400 => "Bad Request", 401 => "Unauthorized", 409 => "Conflict", 410 => "Gone", 413 => "Payload Too Large", 415 => "Unsupported Media Type", 429 => "Too Many Requests", 403 => "Forbidden", 404 => "Not Found", 405 => "Method Not Allowed", 500 => "Internal Server Error", 503 => "Service Unavailable", _ => "" };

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
                    if (!Bind(p, route, c, null, out var v, out string why)) { if (c.Response.StatusCode == 200) c.Response.StatusCode = 400; return why; }
                    if (App.services.Checks && v is not null && !Simple(p.ParameterType) && p.ParameterType != typeof(HttpContext)) { var wrong = new ModelStateDictionary(); Check(v, wrong, new()); if (!wrong.IsValid) { c.Response.StatusCode = 400; return Json(new ValidationProblemDetails { Title = "One or more validation errors occurred.", Status = 400, Errors = wrong.Errors }, Short); } }
                    args.Add(v);
                }
                var made = Provider.Invoke(() => e.Code.DynamicInvoke(args.ToArray())); if (made is Task t) { t.GetAwaiter().GetResult(); made = t.GetType().GetProperty("Result")?.GetValue(t); if (made?.GetType().Name == "VoidTaskResult") made = null; }
                if (made is Microsoft.AspNetCore.Http.HttpResults.ITyped typed) made = typed.Answer; if (made is Answer a) { c.Response.StatusCode = a.Status; if (a.Location is not null) c.Response.Headers["Location"] = a.Location; return a.Body is null ? "" : a.Plain ? a.Body.ToString()! : Json(a.Body, Web); }
                return made is null ? "" : made is string s ? s : Json(made, Web);
            }
            var controller = (ControllerBase)((Provider)c.RequestServices).Build(e.Controller!); controller.HttpContext = c;
            var given = e.Action!.GetParameters().Select(p => { Bind(p, route, c, controller, out var v, out _); return v; }).ToArray();
            if (e.Api && c.Response.StatusCode == 415) return Json(new ProblemDetails { Title = Name(415), Status = 415 }, Short);
            var result = e.Api && !controller.ModelState.IsValid ? controller.ValidationProblem() : Provider.Invoke(() => e.Action.Invoke(controller, given)); if (result is Task w) { w.GetAwaiter().GetResult(); result = w.GetType().GetProperty("Result")?.GetValue(w); }
            if (controller is Controller full) ViewData = full.ViewData;
            string own = e.Controller!.Name.Replace("Controller", "");
            if (result?.GetType() is { IsGenericType: true } g && g.GetGenericTypeDefinition() == typeof(ActionResult<>)) result = g.GetProperty("Result")!.GetValue(result) ?? g.GetProperty("Value")!.GetValue(result);
            switch (result)
            {
                case ViewResult v:
                    string errors = string.Join(" ", controller.ModelState.Errors.SelectMany(x => x.Value.Select(m => $"[{(x.Key == "" ? "form" : x.Key)}: {m}]")));
                    return $"view {v.ViewName ?? e.Action.Name}{(v.Model is null ? "" : ": " + Describe(v.Model))}{(errors == "" ? "" : " " + errors)}";
                case StatusCodeResult s: c.Response.StatusCode = s.StatusCode; return e.Api && s.StatusCode >= 400 ? Json(new ProblemDetails { Title = Name(s.StatusCode), Status = s.StatusCode }, Short) : "";
                case ForbidResult: c.Response.StatusCode = 403; return "";
                case LocalRedirectResult l: if (!controller.Url.IsLocalUrl(l.Url)) throw new InvalidOperationException("The supplied URL is not local."); c.Response.StatusCode = 302; c.Response.Headers["Location"] = l.Url; return "";
                case CreatedAtActionResult r: c.Response.StatusCode = 201; c.Response.Headers["Location"] = Address(x => x.Action?.Name == r.ActionName && x.Controller == e.Controller, r.RouteValues); return Json(r.Value, Web);
                case ContentResult t2: return t2.Content ?? "";
                case JsonResult j: return Json(j.Value, Web);
                case ObjectResult o: c.Response.StatusCode = o.StatusCode ?? 200; return o.Value is string text ? text : Json(o.Value, o.Value is ProblemDetails ? Short : Web);
                case RedirectResult r: c.Response.StatusCode = r.Permanent ? 301 : 302; c.Response.Headers["Location"] = r.Url; return "";
                case RedirectToActionResult r: c.Response.StatusCode = r.Permanent ? 301 : 302; c.Response.Headers["Location"] = Address(x => x.Action is not null && x.Method != "POST" && (x.Action.GetCustomAttribute<ActionNameAttribute>()?.Name ?? x.Action.Name) == r.ActionName && x.Controller!.Name == (r.ControllerName ?? own) + "Controller", r.RouteValues); return "";
                case RedirectToRouteResult r: c.Response.StatusCode = r.Permanent ? 301 : 302; c.Response.Headers["Location"] = Address(x => x.Name == r.RouteName, r.RouteValues); return "";
                default: return result is null ? "" : result is string or ValueType ? result.ToString()! : Json(result, Web);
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
            var bad = new HashSet<string>();
            if (p.IsDefined(typeof(FromBodyAttribute)) || controller.GetType().IsDefined(typeof(ApiControllerAttribute)))
            {
                if (c.Request.Body.Trim() != "" && c.Request.Body.TrimStart()[0] is not ('{' or '[' or '"')) { c.Response.StatusCode = 415; return true; }
                try { value = JsonSerializer.Deserialize(c.Request.Body, t, Web); } catch (JsonException) { controller.ModelState.AddModelError("$", "The JSON value could not be converted."); return true; }
                if (value is null) { controller.ModelState.AddModelError("", "A non-empty request body is required."); return true; }
                Check(value, controller.ModelState, bad); return true;
            }
            value = Activator.CreateInstance(t)!;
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
            Check(value, controller.ModelState, bad); return true;
        }
        static void Check(object value, ModelStateDictionary state, HashSet<string> bad)
        {
            var t = value.GetType(); var made = t.GetConstructors().OrderByDescending(x => x.GetParameters().Length).FirstOrDefault()?.GetParameters() ?? [];
            foreach (var q in t.GetProperties().Where(q => !bad.Contains(q.Name) && q.GetIndexParameters().Length == 0))
            {
                // A string without a question mark must have a value, even without [Required].
                if (q.PropertyType == typeof(string) && q.CanWrite && !q.IsDefined(typeof(RequiredAttribute)) && string.IsNullOrWhiteSpace((string?)q.GetValue(value)) && new NullabilityInfoContext().Create(q).WriteState == NullabilityState.NotNull) { state.AddModelError(q.Name, $"The {q.GetCustomAttribute<DisplayAttribute>()?.Name ?? q.Name} field is required."); continue; }
                var results = new List<ValidationResult>(); Validator.TryValidateProperty(q.GetValue(value), new ValidationContext(value) { MemberName = q.Name }, results);
                // In a record, the rules stand at the parameters.
                if (made.FirstOrDefault(m => m.Name == q.Name) is { } param) foreach (var rule in param.GetCustomAttributes<ValidationAttribute>()) if (rule.GetValidationResult(q.GetValue(value), new ValidationContext(value) { MemberName = q.Name }) is { } no) results.Add(no);
                if (results.Count == 0) continue;
                foreach (var r in results) state.AddModelError(q.Name, r.ErrorMessage ?? "Not valid.");
            }
            // Rules about several fields run only when every single field is right.
            if (state.IsValid && value is IValidatableObject whole)
                foreach (var r in whole.Validate(new ValidationContext(value))) foreach (var n in r.MemberNames.DefaultIfEmpty("")) state.AddModelError(n, r.ErrorMessage ?? "Not valid.");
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
