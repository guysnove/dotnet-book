// A tiny stand-in for xUnit and "dotnet test", so that your tests can run inside this page.
// It has the same names, and the same rules. You don't need to read it.
global using Xunit;
using System.Collections;
using System.Reflection;

namespace Xunit
{
    [AttributeUsage(AttributeTargets.Method)] public class FactAttribute : Attribute { }
    public class TheoryAttribute : FactAttribute { }
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)] public class InlineDataAttribute(params object?[]? data) : Attribute { public object?[] Data => data ?? [null]; }

    public class AssertException(string message) : Exception(message) { }

    public static class Assert
    {
        static string Show(object? v) => v switch { null => "null", string s => $"\"{s}\"", IEnumerable l => "[" + string.Join(", ", l.Cast<object?>().Select(Show)) + "]", IFormattable f => f.ToString(v is DateOnly ? "yyyy-MM-dd" : null, System.Globalization.CultureInfo.InvariantCulture), _ => v.ToString() ?? "" };
        static void Fail(string name, string what, object? expected, object? actual) => throw new AssertException($"Assert.{name}() Failure: {what}\nExpected: {Show(expected)}\nActual:   {Show(actual)}");
        public static void True(bool condition) { if (!condition) Fail("True", "Values differ", true, false); }
        public static void False(bool condition) { if (condition) Fail("False", "Values differ", false, true); }
        public static void Equal<T>(T expected, T actual) { bool same = expected is IEnumerable a && actual is IEnumerable b && expected is not string ? a.Cast<object?>().SequenceEqual(b.Cast<object?>()) : EqualityComparer<T>.Default.Equals(expected, actual); if (!same) Fail("Equal", "Values differ", expected, actual); }
        public static void NotEqual<T>(T expected, T actual) { if (EqualityComparer<T>.Default.Equals(expected, actual)) Fail("NotEqual", "Values are equal", expected, actual); }
        public static void Null(object? value) { if (value is not null) Fail("Null", "Value is not null", null, value); }
        public static void NotNull(object? value) { if (value is null) throw new AssertException("Assert.NotNull() Failure: Value is null"); }
        public static void Contains(string expected, string? actual) { if (actual?.Contains(expected) != true) throw new AssertException($"Assert.Contains() Failure: Sub-string not found\nString:    {Show(actual)}\nNot found: {Show(expected)}"); }
        public static void Contains<T>(T expected, IEnumerable<T> list) { if (!list.Contains(expected)) throw new AssertException($"Assert.Contains() Failure: Item not found in collection\nCollection: {Show(list)}\nNot found:  {Show(expected)}"); }
        public static void DoesNotContain(string expected, string? actual) { if (actual?.Contains(expected) == true) throw new AssertException($"Assert.DoesNotContain() Failure: Sub-string found\nString: {Show(actual)}\nFound:  {Show(expected)}"); }
        public static void DoesNotContain<T>(T expected, IEnumerable<T> list) { if (list.Contains(expected)) throw new AssertException($"Assert.DoesNotContain() Failure: Item found in collection\nFound: {Show(expected)}"); }
        public static void Empty(IEnumerable list) { if (list.Cast<object?>().Any()) throw new AssertException($"Assert.Empty() Failure: Collection was not empty\nCollection: {Show(list)}"); }
        public static void NotEmpty(IEnumerable list) { if (!list.Cast<object?>().Any()) throw new AssertException("Assert.NotEmpty() Failure: Collection was empty"); }
        public static T Single<T>(IEnumerable<T> list) { var l = list.ToList(); if (l.Count != 1) throw new AssertException($"Assert.Single() Failure: The collection contained {l.Count} items"); return l[0]; }
        public static void All<T>(IEnumerable<T> list, Action<T> check) { foreach (var x in list) check(x); }
        public static T Throws<T>(Action code) where T : Exception { try { code(); } catch (T e) when (e.GetType() == typeof(T)) { return e; } catch (Exception e) { throw new AssertException($"Assert.Throws() Failure: Exception type was not an exact match\nExpected: {typeof(T)}\nActual:   {e.GetType()}"); } throw new AssertException($"Assert.Throws() Failure: No exception was thrown\nExpected: {typeof(T)}"); }
    }
}

// 0 is the right code. Other numbers are copies with a mistake, for the exercises.
public static class Copy { public static int Number; }

public record TestResult(int Passed, int Failed);

public static class Tests
{
    // Finds every [Fact] and [Theory], and runs each test in a new object, like "dotnet test".
    public static TestResult Run(bool quiet = false)
    {
        int passed = 0, failed = 0;
        foreach (var type in typeof(Tests).Assembly.GetTypes().Where(t => t.IsClass && t.IsPublic && !t.IsAbstract).OrderBy(t => t.Name))
            foreach (var m in type.GetMethods().Where(m => m.IsDefined(typeof(FactAttribute), true)))
            {
                var cases = m.IsDefined(typeof(TheoryAttribute)) ? m.GetCustomAttributes<InlineDataAttribute>().Select(d => d.Data).ToList() : [[]];
                if (cases.Count == 0) { failed++; if (!quiet) Console.WriteLine($"Failed {type.Name}.{m.Name}\n  No data found: a [Theory] needs [InlineData] lines."); }
                foreach (var data in cases)
                {
                    var ps = m.GetParameters(); string name = $"{type.Name}.{m.Name}" + (ps.Length == 0 ? "" : "(" + string.Join(", ", ps.Select((p, i) => $"{p.Name}: {(i < data.Length ? data[i] is string s ? $"\"{(s.Length > 20 ? s[..20] + "…" : s)}\"" : data[i] ?? "null" : "?")}")) + ")"); Exception? wrong = null;
                    try
                    {
                        if (ps.Length != data.Length) throw new InvalidOperationException($"The test method expected {ps.Length} parameter values, but {data.Length} were provided.");
                        var one = Activator.CreateInstance(type); try { if (m.Invoke(one, data) is Task t) t.GetAwaiter().GetResult(); } finally { (one as IDisposable)?.Dispose(); }
                    }
                    catch (TargetInvocationException e) { wrong = e.InnerException ?? e; } catch (Exception e) { wrong = e; }
                    if (wrong is null) passed++; else failed++;
                    if (!quiet) Console.WriteLine(wrong is null ? $"Passed {name}" : $"Failed {name}\n  " + (wrong is AssertException ? wrong.Message : $"{wrong.GetType().Name}: {wrong.Message}").Replace("\n", "\n  "));
                }
            }
        if (!quiet) Console.WriteLine(passed + failed == 0 ? "No test is available." : $"{(failed == 0 ? "Passed!" : "Failed!")}  - Failed: {failed}, Passed: {passed}, Total: {passed + failed}");
        return new(passed, failed);
    }

    // Is the right code accepted, and is the copy with the mistake refused?
    public static string Judge(int copy)
    {
        Copy.Number = 0; var good = Run(true); Copy.Number = copy; var bad = Run(true); Copy.Number = 0;
        return good.Passed + good.Failed == 0 ? "there is no test yet" : good.Failed > 0 ? "your tests refuse the right code" : bad.Failed > 0 ? "found" : "not found";
    }
}
