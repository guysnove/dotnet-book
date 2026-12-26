using Microsoft.Data.Sqlite;

// Usage:  dotnet run -- list
//         dotnet run -- search-unsafe "text"
//         dotnet run -- search-safe "text"
string mode = args.Length > 0 ? args[0] : "list";
string text = args.Length > 1 ? args[1] : "";

// The database file made in this chapter (a copy, so experiments can't hurt the original).
using var connection = new SqliteConnection("Data Source=../Sql/demo.db");
connection.Open();

if (mode == "list")
{
    using var command = connection.CreateCommand();
    command.CommandText = "SELECT Id, Title, Priority, Due FROM Tasks ORDER BY Id;";
    using var reader = command.ExecuteReader();
    while (reader.Read())                                  // one row at a time
    {
        int id = reader.GetInt32(0);
        string title = reader.GetString(1);
        string priority = reader.GetString(2);
        string due = reader.IsDBNull(3) ? "—" : reader.GetString(3);
        Console.WriteLine($"{id}  {title,-16} {priority,-7} {due}");
    }
}
else if (mode == "search-unsafe")
{
    // WRONG: the user's text is pasted into the SQL itself.
    using var command = connection.CreateCommand();
    command.CommandText = "SELECT Id, Title FROM Tasks WHERE Title = '" + text + "';";
    Console.WriteLine("SQL sent: " + command.CommandText);
    using var reader = command.ExecuteReader();
    while (reader.Read()) Console.WriteLine($"  found: {reader.GetInt32(0)} {reader.GetString(1)}");
}
else if (mode == "search-safe")
{
    // RIGHT: the SQL has a parameter, $title; the text travels separately, as data.
    using var command = connection.CreateCommand();
    command.CommandText = "SELECT Id, Title FROM Tasks WHERE Title = $title;";
    command.Parameters.AddWithValue("$title", text);
    Console.WriteLine("SQL sent: " + command.CommandText + "   ($title = " + text + ")");
    using var reader = command.ExecuteReader();
    int found = 0;
    while (reader.Read())
    {
        Console.WriteLine($"  found: {reader.GetInt32(0)} {reader.GetString(1)}");
        found++;
    }
    if (found == 0) Console.WriteLine("  no task has exactly that title");
}
else if (mode == "add")
{
    // Add a task, as TaskFlow's repository will: parameters, inside a transaction.
    using var transaction = connection.BeginTransaction();
    using var insert = connection.CreateCommand();
    insert.Transaction = transaction;
    insert.CommandText = "INSERT INTO Tasks (Title, Priority, Due) VALUES ($title, $priority, $due);";
    insert.Parameters.AddWithValue("$title", text);
    insert.Parameters.AddWithValue("$priority", "Low");
    insert.Parameters.AddWithValue("$due", DBNull.Value);           // no due date: NULL
    int rows = insert.ExecuteNonQuery();                             // number of rows changed

    using var lastId = connection.CreateCommand();
    lastId.Transaction = transaction;
    lastId.CommandText = "SELECT last_insert_rowid();";
    long newId = (long)lastId.ExecuteScalar()!;

    transaction.Commit();
    Console.WriteLine($"Inserted {rows} row; the database chose Id {newId}");
}
else if (mode == "objects")
{
    // Rows become C# objects; then ordinary C# (LINQ) works on them.
    var tasks = new List<TaskRow>();
    using var command = connection.CreateCommand();
    command.CommandText = "SELECT Id, Title, Due FROM Tasks;";
    using var reader = command.ExecuteReader();
    while (reader.Read())
    {
        DateOnly? due = reader.IsDBNull(2) ? null : DateOnly.Parse(reader.GetString(2));
        tasks.Add(new TaskRow(reader.GetInt32(0), reader.GetString(1), due));
    }
    var today = new DateOnly(2026, 11, 7);
    Console.WriteLine($"{tasks.Count} TaskRow objects; due before {today:yyyy-MM-dd}:");
    foreach (var t in tasks.Where(t => t.Due < today)) Console.WriteLine($"  {t}");
}
else if (mode == "add-bad")
{
    // A value the CHECK rule refuses: the database's error arrives as an exception.
    using var transaction = connection.BeginTransaction();
    using var insert = connection.CreateCommand();
    insert.Transaction = transaction;
    insert.CommandText = "INSERT INTO Tasks (Title, Priority) VALUES ($title, $priority);";
    insert.Parameters.AddWithValue("$title", text);
    insert.Parameters.AddWithValue("$priority", "Urgent");
    try
    {
        insert.ExecuteNonQuery();
        transaction.Commit();
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Refused. SqliteErrorCode {ex.SqliteErrorCode}: {ex.Message}");
    }
}

using var count = new SqliteCommand("SELECT COUNT(*) FROM Tasks;", connection);
Console.WriteLine($"Tasks in the table now: {count.ExecuteScalar()}");

// A small C# record for one row of the Tasks table.
record TaskRow(int Id, string Title, DateOnly? Due);
