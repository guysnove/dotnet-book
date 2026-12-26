using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EfLab.Data;

public class CafeContext : DbContext
{
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();

    // Counts the SQL commands this context sends (for the case study).
    public static int CommandCount;
    public static bool ShowSql;

    private readonly bool _sensitiveLogging;
    public CafeContext(bool sensitiveLogging = false) => _sensitiveLogging = sensitiveLogging;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=cafe.db");
        if (_sensitiveLogging) options.EnableSensitiveDataLogging();   // logs values
        options.LogTo(message =>
        {
            if (message.Contains("Executed DbCommand"))
            {
                CommandCount++;
                if (ShowSql) Console.WriteLine(Tidy(message));
            }
        }, LogLevel.Information);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<MenuItem>(m =>
        {
            m.Property(x => x.Name).IsRequired().HasMaxLength(60);
            m.HasIndex(x => x.Name).IsUnique();
            m.ToTable(t => t.HasCheckConstraint("CK_MenuItems_Price", "PriceCents > 0"));
        });
        model.Entity<OrderLine>()
             .ToTable(t => t.HasCheckConstraint("CK_OrderLines_Quantity", "Quantity > 0"));
    }

    // Keeps only the SQL part of EF's log message, without timing details.
    private static string Tidy(string message)
    {
        var lines = message.Split('\n').Select(l => l.TrimEnd()).ToList();
        int i = lines.FindIndex(l => l.Contains("Executed DbCommand"));
        var head = lines[i];
        int p = head.IndexOf("[Parameters=");
        int c = head.IndexOf(", CommandType");
        string parameters = p >= 0 && c > p ? head[(p + 12)..c] : "";
        var sql = string.Join("\n", lines.Skip(i + 1).Select(l => l.Trim()).Where(l => l.Length > 0));
        string shown = "SQL> " + sql.Replace("\n", "\n     ");
        return parameters.Length > 1 ? shown + $"\n     parameters: {parameters}" : shown;
    }
}
