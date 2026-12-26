// SecurityLab (Chapter 27): small experiments about injection and encoding.
// Run one with: dotnet run -- <name>     (names: search, params, drop, ef-raw, ef-sql, encode)
using System.Text.Encodings.Web;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

string experiment = args.Length > 0 ? args[0] : "search";
using var connection = new SqliteConnection("Data Source=lab.db");
connection.Open();
Setup(connection);

switch (experiment)
{
    case "search":
        // Ana searches her own tasks. The search text is glued into the SQL: DON'T do this.
        Search(connection, "report");
        Search(connection, "' OR '1'='1");
        Search(connection, "' OR 1=1 --");
        break;

    case "drop":
        Search(connection, "x'; DROP TABLE Tasks; --");
        Console.WriteLine($"Tasks table still there? {TableExists(connection, "Tasks")}");
        break;

    case "params":
        // The same search, with a parameter: the text is data, never SQL.
        SearchSafely(connection, "report");
        SearchSafely(connection, "' OR 1=1 --");
        break;

    case "ef-raw":
    {
        using var db = new LabContext();
        string term = "' OR 1=1 --";
        // FromSqlRaw with string concatenation: the same mistake, through EF Core.
        var query = db.Tasks.FromSqlRaw(
            "SELECT * FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%" + term + "%'");
        Console.WriteLine(query.ToQueryString());
        Print(query.Select(t => t.Owner + ": " + t.Title).ToList());
        break;
    }

    case "ef-sql":
    {
        using var db = new LabContext();
        string term = "' OR 1=1 --";
        // FromSql with an interpolated string: {term} becomes a parameter, automatically.
        var query = db.Tasks.FromSql(
            $"SELECT * FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' || {term} || '%'");
        Console.WriteLine(query.ToQueryString());
        Print(query.Select(t => t.Owner + ": " + t.Title).ToList());
        break;
    }

    case "encode":
    {
        string name = "<img src=x onerror=\"alert('hi')\">";
        Console.WriteLine("Raw:     " + name);
        Console.WriteLine("Encoded: " + HtmlEncoder.Default.Encode(name));
        break;
    }
}

static void Setup(SqliteConnection c)
{
    Run(c, "DROP TABLE IF EXISTS Tasks;");
    Run(c, "CREATE TABLE Tasks (Id INTEGER PRIMARY KEY, Owner TEXT NOT NULL, Title TEXT NOT NULL);");
    Run(c, "INSERT INTO Tasks (Owner, Title) VALUES ('ana', 'Write report'), ('ana', 'Call supplier'), " +
           "('ben', 'Salary review: Carl'), ('ben', 'Fix bike');");
}

static void Search(SqliteConnection c, string term)
{
    string sql = "SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%" + term + "%'";
    Console.WriteLine("SQL> " + sql);
    using var cmd = c.CreateCommand();
    cmd.CommandText = sql;
    using var reader = cmd.ExecuteReader();
    var rows = new List<string>();
    while (reader.Read()) rows.Add(reader.GetString(0) + ": " + reader.GetString(1));
    Print(rows);
}

static void SearchSafely(SqliteConnection c, string term)
{
    using var cmd = c.CreateCommand();
    cmd.CommandText = "SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' || $term || '%'";
    cmd.Parameters.AddWithValue("$term", term);
    Console.WriteLine("SQL> " + cmd.CommandText + "      $term = " + term);
    using var reader = cmd.ExecuteReader();
    var rows = new List<string>();
    while (reader.Read()) rows.Add(reader.GetString(0) + ": " + reader.GetString(1));
    Print(rows);
}

static bool TableExists(SqliteConnection c, string name)
{
    using var cmd = c.CreateCommand();
    cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = $n";
    cmd.Parameters.AddWithValue("$n", name);
    return (long)cmd.ExecuteScalar()! > 0;
}

static void Run(SqliteConnection c, string sql)
{
    using var cmd = c.CreateCommand();
    cmd.CommandText = sql;
    cmd.ExecuteNonQuery();
}

static void Print(List<string> rows)
{
    Console.WriteLine($"     {rows.Count} row(s)");
    foreach (var r in rows) Console.WriteLine("     " + r);
    Console.WriteLine();
}

public class LabTask
{
    public int Id { get; set; }
    public string Owner { get; set; } = "";
    public string Title { get; set; } = "";
}

public class LabContext : DbContext
{
    public DbSet<LabTask> Tasks => Set<LabTask>();
    protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite("Data Source=lab.db");
}
