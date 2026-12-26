// LinkCrawler: starts at one page, follows every link to another page on the same site,
// and reports the status code of each one. Usage:  dotnet run -- http://localhost:5135/
using System.Text.RegularExpressions;

if (args.Length != 1)
{
    Console.WriteLine("Usage: dotnet run -- <start address>");
    return 1;
}

var start = new Uri(args[0]);
// Don't follow redirects automatically: we want to see them.
using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });

var queue = new Queue<string>();
var foundOn = new Dictionary<string, string>();   // address -> the page that linked to it
queue.Enqueue(start.PathAndQuery);
foundOn[start.PathAndQuery] = "(start)";
int problems = 0;

while (queue.Count > 0)
{
    string path = queue.Dequeue();
    var response = await http.GetAsync(new Uri(start, path));
    int status = (int)response.StatusCode;

    string note = status >= 400 ? $"   <- broken, linked from {foundOn[path]}" : "";
    if (status is >= 300 and < 400)
    {
        note = $"   -> redirects to {response.Headers.Location}";
    }
    Console.WriteLine($"{status}  {path}{note}");

    if (status >= 400) { problems++; continue; }

    var next = new List<string>();
    if (status is >= 300 and < 400 && response.Headers.Location is not null)
    {
        next.Add(response.Headers.Location.ToString());
    }
    else if (response.Content.Headers.ContentType?.MediaType == "text/html")
    {
        string html = await response.Content.ReadAsStringAsync();
        foreach (Match m in Regex.Matches(html, "<a [^>]*href=\"([^\"]+)\""))
        {
            next.Add(System.Net.WebUtility.HtmlDecode(m.Groups[1].Value));
        }
    }

    foreach (string link in next)
    {
        // Only addresses on this site, like "/tasks/3". Skip "#", "mailto:" and other sites.
        if (!link.StartsWith('/') || link.StartsWith("//")) continue;
        if (foundOn.ContainsKey(link)) continue;
        foundOn[link] = path;
        queue.Enqueue(link);
    }
}

Console.WriteLine($"\nChecked {foundOn.Count} addresses, {problems} broken.");
return problems == 0 ? 0 : 2;
