// LinkChecker: finds links and images in a folder of HTML files that point to files that don't exist.
using System.Text.RegularExpressions;

string folder = args.Length > 0 ? args[0] : ".";
int problems = 0;

foreach (string page in Directory.GetFiles(folder, "*.html").Order())
{
    string html = File.ReadAllText(page);
    foreach (Match m in Regex.Matches(html, "(?:href|src)=\"([^\"#:]+)\""))
    {
        string target = m.Groups[1].Value;
        string path = Path.Combine(Path.GetDirectoryName(page)!, target);
        if (!ExistsExactly(path))
        {
            Console.WriteLine($"{Path.GetFileName(page)}: broken link to \"{target}\"");
            problems++;
        }
    }
}
Console.WriteLine(problems == 0 ? "No broken links." : $"{problems} broken link(s).");

// Checks the exact spelling, including upper and lower case, like a Linux web server does.
static bool ExistsExactly(string path)
{
    string full = Path.GetFullPath(path);
    string? dir = Path.GetDirectoryName(full);
    if (dir is null || !Directory.Exists(dir)) return false;
    return Directory.GetFileSystemEntries(dir).Any(e => Path.GetFileName(e) == Path.GetFileName(full));
}
