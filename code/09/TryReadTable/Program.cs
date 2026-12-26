// TryReadTable: writing your own Try method with an out parameter.
string[] answers = { "5", "15", "seven" };
foreach (string text in answers)
{
    if (TryReadTable(text, out int table))
    {
        Console.WriteLine($"\"{text}\" -> table {table}");
    }
    else
    {
        Console.WriteLine($"\"{text}\" -> not a valid table (1-12)");
    }
}

static bool TryReadTable(string text, out int table)
{
    table = 0;
    if (!int.TryParse(text, out int n)) return false;
    if (n < 1 || n > 12) return false;
    table = n;
    return true;
}
