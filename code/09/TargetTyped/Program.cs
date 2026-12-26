// TargetTyped: shorter ways to create collections.
List<string> a = new List<string> { "tea" };
var b = new List<string> { "tea" };
List<string> c = new() { "tea" };
List<string> d = ["tea", "cake"];
int[] e = [1, 2, 3];
Console.WriteLine($"{a.Count} {b.Count} {c.Count} {d.Count} {e.Length}");
Console.WriteLine(string.Join(", ", d));
