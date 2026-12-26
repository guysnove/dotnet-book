// HeadingOutline: prints the heading outline of an HTML page, and warns about skipped levels.
using System.Text.RegularExpressions;

string file = args[0];
string html = File.ReadAllText(file);
int previous = 0;

foreach (Match m in Regex.Matches(html, @"<h([1-6])[^>]*>(.*?)</h\1>", RegexOptions.Singleline))
{
    int level = int.Parse(m.Groups[1].Value);
    string text = Regex.Replace(m.Groups[2].Value, "<[^>]+>", "").Trim();
    string warning = previous == 0 && level != 1 ? "   <- a page should start with h1"
                   : level > previous + 1 ? $"   <- skipped from h{previous}" : "";
    Console.WriteLine($"{new string(' ', (level - 1) * 2)}h{level} {text}{warning}");
    previous = level;
}
