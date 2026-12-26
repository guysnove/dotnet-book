// SortThenBy: sorting by one thing, then another.
List<(string Title, int Priority, DateTime Due)> tasks = new List<(string Title, int Priority, DateTime Due)>
{
    ("Pay invoice", 2, new DateTime(2026, 11, 9)),
    ("Fix login bug", 1, new DateTime(2026, 11, 7)),
    ("Write report", 2, new DateTime(2026, 11, 5)),
    ("Update website", 1, new DateTime(2026, 11, 12)),
    ("Order coffee beans", 3, new DateTime(2026, 11, 6))
};

foreach (var t in tasks.OrderBy(t => t.Priority).ThenBy(t => t.Due))
{
    Console.WriteLine($"P{t.Priority}  {t.Due:dd MMM}  {t.Title}");
}
