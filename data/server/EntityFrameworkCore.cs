// A tiny stand-in for Entity Framework Core, so that your code can run inside this page.
// The "database" is kept in memory. It uses the same names, and gives the same answers for everything in these exercises.
// You don't need to read it, and you don't need to change it.
// One extra: Db.Sql is the list of the commands that went to the database, in short form. Db.Show = true prints them.
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Microsoft.Data.Sqlite { public class SqliteException(string message, int code) : Exception(message) { public int SqliteErrorCode => code; } }

namespace Microsoft.Extensions.DependencyInjection
{
    using Microsoft.EntityFrameworkCore;
    public static class EfServices
    {
        public static IServiceCollection AddDbContext<T>(this IServiceCollection s, Action<DbContextOptionsBuilder>? options = null) where T : DbContext { s.AddSingleton(new DbContextOptions<T>()); return s.AddScoped<T>(); }
    }
}

namespace Microsoft.EntityFrameworkCore.Metadata
{
    // What OnModelCreating said about one class.
    public class Table
    {
        internal Type Type = null!; internal string Name = ""; internal PropertyInfo Key = null!; internal PropertyInfo[] Columns = [];
        internal HashSet<string> NoCase = new(), Tokens = new(), Required = new(); internal List<string[]> Unique = new(); internal List<Link> Links = new();
        internal readonly List<object> Rows = new(); internal int Last;
    }
    // A foreign key: From.Key points to To. One = the property back to the parent, Many = the list in the parent.
    internal class Link { public Table From = null!, To = null!; public PropertyInfo Key = null!; public PropertyInfo? One, Many; public Microsoft.EntityFrameworkCore.DeleteBehavior? OnDelete; }
}

namespace Microsoft.EntityFrameworkCore.ChangeTracking
{
    public class PropertyEntry(EntityEntry entry, string name)
    {
        public object? OriginalValue { get => entry.Original[name]; set => entry.Original[name] = value; }
        public object? CurrentValue { get => entry.Entity.GetType().GetProperty(name)!.GetValue(entry.Entity); set => entry.Entity.GetType().GetProperty(name)!.SetValue(entry.Entity, value); }
        public bool IsModified => !Equals(OriginalValue, CurrentValue);
    }
    public class PropertyEntry<TValue>(EntityEntry entry, string name) : PropertyEntry(entry, name)
    {
        public new TValue OriginalValue { get => (TValue)base.OriginalValue!; set => base.OriginalValue = value; }
        public new TValue CurrentValue { get => (TValue)base.CurrentValue!; set => base.CurrentValue = value; }
    }
    public class EntityEntry
    {
        internal Table Table = null!; internal Dictionary<string, object?> Original = new(); internal bool All; private EntityState _state;
        public object Entity { get; internal set; } = null!;
        internal bool Changed => Table.Columns.Any(c => !Equals(Original[c.Name], c.GetValue(Entity)));
        public EntityState State { get => _state == EntityState.Unchanged && Changed ? EntityState.Modified : _state; set { _state = value; if (value == EntityState.Modified) All = true; } }
        public PropertyEntry Property(string name) => new(this, name);
        internal void Accept() { foreach (var c in Table.Columns) Original[c.Name] = c.GetValue(Entity); All = false; _state = EntityState.Unchanged; }
    }
    public class EntityEntry<T> : EntityEntry { public new T Entity => (T)base.Entity; public PropertyEntry<TValue> Property<TValue>(Expression<Func<T, TValue>> p) => new(this, ((MemberExpression)p.Body).Member.Name); }
    public class ChangeTracker(DbContext db)
    {
        public IEnumerable<EntityEntry> Entries() => db.Tracked.Values;
        public void Clear() => db.Tracked.Clear();
        public bool HasChanges() => db.Tracked.Values.Any(e => e.State != EntityState.Unchanged);
    }
}

namespace Microsoft.EntityFrameworkCore
{
    using Microsoft.Data.Sqlite;

    public enum EntityState { Detached, Unchanged, Deleted, Modified, Added }
    public enum DeleteBehavior { ClientSetNull, Restrict, SetNull, Cascade, NoAction }
    public class DbUpdateException(string message, Exception? inner = null) : Exception(message, inner);
    public class DbUpdateConcurrencyException(string message) : DbUpdateException(message);

    public static class Db
    {
        public static List<string> Sql { get; } = new();
        public static bool Show { get; set; }
        internal static void Log(string s) { Sql.Add(s); if (Show) Console.WriteLine("SQL> " + s); }
    }

    public class DbContextOptions { }
    public class DbContextOptions<T> : DbContextOptions { }
    public class DbContextOptionsBuilder { public DbContextOptionsBuilder UseSqlite(string? connection = null) => this; public DbContextOptionsBuilder UseInMemoryDatabase(string name) => this; }

    // ---- OnModelCreating ----
    public class ModelBuilder
    {
        internal Dictionary<Type, Table> Tables = new();
        public EntityTypeBuilder<T> Entity<T>() where T : class => new(this, Tables[typeof(T)]);
        public ModelBuilder Entity<T>(Action<EntityTypeBuilder<T>> build) where T : class { build(Entity<T>()); return this; }
    }
    public class EntityTypeBuilder<T>(ModelBuilder model, Table table) where T : class
    {
        static string Name(LambdaExpression e) => ((MemberExpression)(e.Body is UnaryExpression u ? u.Operand : e.Body)).Member.Name;
        public PropertyBuilder Property<TValue>(Expression<Func<T, TValue>> p) => new(table, Name(p));
        public IndexBuilder HasIndex(Expression<Func<T, object?>> p) => new(table, p.Body is NewExpression n ? n.Arguments.Select(a => ((MemberExpression)a).Member.Name).ToArray() : [Name(p)]);
        public LinkBuilder HasOne<TOne>(Expression<Func<T, TOne?>> p) where TOne : class => new(table.Links.First(l => l.One?.Name == Name(p)));
        public LinkBuilder HasMany<TMany>(Expression<Func<T, IEnumerable<TMany>?>> p) where TMany : class => new(model.Tables[typeof(TMany)].Links.First(l => l.Many?.Name == Name(p)));
        public EntityTypeBuilder<T> ToTable(string name) { table.Name = name; return this; }
    }
    public class PropertyBuilder(Table table, string name)
    {
        public PropertyBuilder IsRequired(bool required = true) { if (required) table.Required.Add(name); return this; }
        public PropertyBuilder HasMaxLength(int length) => this;
        public PropertyBuilder HasDefaultValue(object? value) => this;
        public PropertyBuilder UseCollation(string collation) { if (collation == "NOCASE") table.NoCase.Add(name); return this; }
        public PropertyBuilder IsConcurrencyToken() { table.Tokens.Add(name); return this; }
    }
    public class IndexBuilder(Table table, string[] names) { public IndexBuilder IsUnique() { table.Unique.Add(names); return this; } }
    public class LinkBuilder { readonly Link link; internal LinkBuilder(Link l) => link = l; public LinkBuilder WithMany(object? p = null) => this; public LinkBuilder WithMany<T, TMany>(Expression<Func<T, TMany>> p) => this; public LinkBuilder WithOne(object? p = null) => this; public LinkBuilder HasForeignKey(string p) => this; public LinkBuilder OnDelete(DeleteBehavior b) { link.OnDelete = b; return this; } }

    // ---- the context ----
    public class DatabaseFacade(DbContext db)
    {
        public Task<bool> EnsureCreatedAsync() => Task.FromResult(true);
        public Task<bool> EnsureDeletedAsync() { foreach (var t in db.Tables.Values) { t.Rows.Clear(); t.Last = 0; } return Task.FromResult(true); }
        public Task MigrateAsync() => Task.CompletedTask;
        public Task<Transaction> BeginTransactionAsync() => Task.FromResult(new Transaction(db));
    }
    public class Transaction : IAsyncDisposable, IDisposable
    {
        Action? _undo; internal Transaction(DbContext db) => _undo = db.Remember();
        public Task CommitAsync() { _undo = null; return Task.CompletedTask; }
        public Task RollbackAsync() { _undo?.Invoke(); _undo = null; return Task.CompletedTask; }
        public void Dispose() => _undo?.Invoke();
        public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
    }

    public abstract class DbContext : IDisposable, IAsyncDisposable
    {
        static readonly Dictionary<Type, Dictionary<Type, Table>> Databases = new();
        internal readonly Dictionary<Type, Table> Tables; internal readonly Dictionary<object, EntityEntry> Tracked = new(ReferenceEqualityComparer.Instance);
        public DatabaseFacade Database { get; } public ChangeTracker ChangeTracker { get; }
        protected DbContext(DbContextOptions options) : this() { }
        protected DbContext()
        {
            Database = new(this); ChangeTracker = new(this);
            var sets = GetType().GetProperties().Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)).ToList();
            if (!Databases.TryGetValue(GetType(), out var tables))
            {
                Databases[GetType()] = tables = new(); foreach (var s in sets) AddTable(tables, s.PropertyType.GetGenericArguments()[0], s.Name); foreach (var s in sets) tables[s.PropertyType.GetGenericArguments()[0]].Name = s.Name;
                foreach (var t in tables.Values)
                    foreach (var key in t.Columns.Where(c => c.Name.EndsWith("Id") && c != t.Key))
                    {
                        var one = t.Type.GetProperty(key.Name[..^2]); var parent = one is not null && tables.TryGetValue(one.PropertyType, out var p) ? p : tables.Values.FirstOrDefault(x => x.Type.Name + "Id" == key.Name); if (parent is null) continue;
                        t.Links.Add(new() { From = t, To = parent, Key = key, One = one, Many = parent.Type.GetProperties().FirstOrDefault(x => x.PropertyType == typeof(List<>).MakeGenericType(t.Type)) });
                    }
                Tables = tables; OnModelCreating(new ModelBuilder { Tables = tables });
            }
            Tables = tables; foreach (var s in sets.Where(s => s.CanWrite)) s.SetValue(this, Activator.CreateInstance(s.PropertyType, this));
        }
        static bool Column(PropertyInfo p) { var t = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType; return p.CanWrite && p.CanRead && (t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) || t == typeof(DateOnly) || t == typeof(DateTime) || t == typeof(DateTimeOffset) || t == typeof(TimeOnly) || t == typeof(Guid)); }
        static void AddTable(Dictionary<Type, Table> tables, Type type, string name)
        {
            if (tables.ContainsKey(type)) return; var columns = type.GetProperties().Where(Column).ToArray();
            tables[type] = new() { Type = type, Name = name, Columns = columns, Key = columns.FirstOrDefault(c => c.Name == "Id") ?? throw new InvalidOperationException($"The entity type '{type.Name}' requires a primary key to be defined."), Tokens = columns.Where(c => c.IsDefined(typeof(ConcurrencyCheckAttribute))).Select(c => c.Name).ToHashSet() };
            foreach (var p in type.GetProperties().Where(p => !Column(p))) { var t = p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(List<>) ? p.PropertyType.GetGenericArguments()[0] : p.PropertyType; if (t.IsClass && t != typeof(string) && t.GetProperty("Id") is not null) AddTable(tables, t, t.Name); }
        }
        protected virtual void OnModelCreating(ModelBuilder modelBuilder) { }
        protected virtual void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }
        public DbSet<T> Set<T>() where T : class => new(this);
        public void Dispose() { }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;

        public EntityEntry<T> Entry<T>(T entity) where T : class { if (!Tracked.TryGetValue(entity, out var e)) { e = Make(entity); e.State = EntityState.Detached; } return (EntityEntry<T>)e; }
        public EntityEntry<T> Add<T>(T entity) where T : class { Track(entity, EntityState.Added); return (EntityEntry<T>)Tracked[entity]; }
        public EntityEntry<T> Update<T>(T entity) where T : class { Track(entity, EntityState.Modified); return (EntityEntry<T>)Tracked[entity]; }
        public EntityEntry<T> Remove<T>(T entity) where T : class { Track(entity, EntityState.Deleted); return (EntityEntry<T>)Tracked[entity]; }
        EntityEntry Make(object entity) { var e = (EntityEntry)Activator.CreateInstance(typeof(EntityEntry<>).MakeGenericType(entity.GetType()))!; e.Entity = entity; e.Table = Tables[entity.GetType()]; e.Accept(); return e; }
        internal void Track(object entity, EntityState state)
        {
            var key = Tables[entity.GetType()].Key; if (!Tracked.TryGetValue(entity, out var e))
            {
                if (!Equals(key.GetValue(entity), 0) && Tracked.Values.Any(x => x.Entity.GetType() == entity.GetType() && Equals(key.GetValue(x.Entity), key.GetValue(entity)))) throw new InvalidOperationException($"The instance of entity type '{entity.GetType().Name}' cannot be tracked because another instance with the same key value for {{'Id'}} is already being tracked.");
                Tracked[entity] = e = Make(entity); if (state != EntityState.Unchanged) e.State = state;
            }
            else if (e.State == EntityState.Added && state == EntityState.Deleted) Tracked.Remove(entity);
            else if (state != EntityState.Unchanged && e.State != EntityState.Added) e.State = state;
        }

        // ---- SaveChanges ----
        internal Action Remember() { var old = Tables.Values.Select(t => (t, rows: t.Rows.Select(r => Copy(t, r)).ToList(), t.Last)).ToList(); return () => { foreach (var (t, rows, last) in old) { t.Rows.Clear(); t.Rows.AddRange(rows); t.Last = last; } }; }
        internal static object Copy(Table t, object row) { var o = Activator.CreateInstance(t.Type)!; foreach (var c in t.Columns) c.SetValue(o, c.GetValue(row)); return o; }
        static DbUpdateException Refused(string why) => new("An error occurred while saving the entity changes. See the inner exception for details.", new SqliteException($"SQLite Error 19: '{why}'.", 19));

        public int SaveChanges() => SaveChangesAsync().GetAwaiter().GetResult();
        public Task<int> SaveChangesAsync(CancellationToken token = default)
        {
            // New objects that hang on a tracked one are new rows too.
            for (bool more = true; more;)
            {
                more = false;
                foreach (var e in Tracked.Values.Where(e => e.State != EntityState.Deleted).ToList())
                {
                    foreach (var l in e.Table.Links.Where(l => l.One is not null)) if (l.One!.GetValue(e.Entity) is { } one && !Tracked.ContainsKey(one)) { bool isNew = Equals(l.To.Key.GetValue(one), 0); Track(one, isNew ? EntityState.Added : EntityState.Unchanged); more = true; }
                    foreach (var l in Tables.Values.SelectMany(t => t.Links).Where(l => l.To == e.Table && l.Many is not null)) foreach (var child in ((IEnumerable?)l.Many!.GetValue(e.Entity) ?? Array.Empty<object>()).Cast<object>()) if (!Tracked.ContainsKey(child)) { Track(child, EntityState.Added); more = true; }
                }
            }
            var undo = Remember(); int rows = 0; var keys = new List<(EntityEntry, object?)>();
            try
            {
                var waiting = Tracked.Values.Where(e => e.State == EntityState.Added).ToList();
                foreach (var l in Tables.Values.SelectMany(t => t.Links).Where(l => l.Many is not null)) foreach (var e in Tracked.Values.Where(e => e.Table == l.To).ToList()) foreach (var child in ((IEnumerable?)l.Many!.GetValue(e.Entity) ?? Array.Empty<object>()).Cast<object>()) if (l.One is not null && waiting.Any(w => ReferenceEquals(w.Entity, child))) l.One.SetValue(child, e.Entity); else if (l.One is null) l.Key.SetValue(child, l.To.Key.GetValue(e.Entity));
                while (waiting.Count > 0)
                {
                    var e = waiting.FirstOrDefault(w => !w.Table.Links.Any(l => l.One?.GetValue(w.Entity) is { } p && waiting.Any(x => ReferenceEquals(x.Entity, p)))) ?? waiting[0]; waiting.Remove(e); Fix(e);
                    keys.Add((e, e.Table.Key.GetValue(e.Entity))); if (Equals(e.Table.Key.GetValue(e.Entity), 0)) e.Table.Key.SetValue(e.Entity, ++e.Table.Last);
                    Db.Log($"INSERT INTO {e.Table.Name}"); Check(e.Table, e.Entity); e.Table.Rows.Add(Copy(e.Table, e.Entity)); rows++;
                    foreach (var l in Tables.Values.SelectMany(t => t.Links).Where(l => l.To == e.Table && l.Many is not null)) foreach (var child in ((IEnumerable?)l.Many!.GetValue(e.Entity) ?? Array.Empty<object>()).Cast<object>()) l.Key.SetValue(child, e.Table.Key.GetValue(e.Entity));
                }
                foreach (var e in Tracked.Values.Where(e => e.State == EntityState.Unchanged)) Fix(e);
                foreach (var e in Tracked.Values.Where(e => e.State == EntityState.Modified).ToList())
                {
                    var changed = e.Table.Columns.Where(c => c != e.Table.Key && (e.All || !Equals(e.Original[c.Name], c.GetValue(e.Entity)))).ToList(); var row = Row(e, "UPDATE " + e.Table.Name + " SET " + string.Join(", ", changed.Select(c => c.Name)));
                    foreach (var c in changed) c.SetValue(row, c.GetValue(e.Entity)); Check(e.Table, row); rows++;
                }
                foreach (var e in Tracked.Values.Where(e => e.State == EntityState.Deleted).ToList()) { var row = Row(e, "DELETE FROM " + e.Table.Name); rows += Delete(e.Table, row); }
            }
            catch { undo(); foreach (var (e, k) in keys) e.Table.Key.SetValue(e.Entity, k); throw; }
            foreach (var e in Tracked.Values.ToList()) if (e.State == EntityState.Deleted) Tracked.Remove(e.Entity); else e.Accept();
            return Task.FromResult(rows);
        }
        static void Fix(EntityEntry e) { foreach (var l in e.Table.Links) if (l.One?.GetValue(e.Entity) is { } p && (e.State == EntityState.Added || Equals(e.Original[l.Key.Name], l.Key.GetValue(e.Entity)))) l.Key.SetValue(e.Entity, l.To.Key.GetValue(p)); }
        static object Row(EntityEntry e, string sql)
        {
            var key = e.Table.Key.GetValue(e.Entity); Db.Log($"{sql} WHERE Id = {key}{string.Concat(e.Table.Tokens.Select(t => $" AND {t} = {e.Original[t]}"))}");
            return e.Table.Rows.FirstOrDefault(r => Equals(e.Table.Key.GetValue(r), key) && e.Table.Tokens.All(t => Equals(e.Table.Type.GetProperty(t)!.GetValue(r), e.Original[t]))) ?? throw new DbUpdateConcurrencyException("The database operation was expected to affect 1 row(s), but actually affected 0 row(s); data may have been modified or deleted since entities were loaded.");
        }
        void Check(Table t, object row)
        {
            foreach (var l in t.Links) { var v = l.Key.GetValue(row); if (v is not null && !l.To.Rows.Any(r => Equals(l.To.Key.GetValue(r), v))) throw Refused("FOREIGN KEY constraint failed"); }
            foreach (var c in t.Columns.Where(c => c.PropertyType == typeof(string) && c.GetValue(row) is null)) if (t.Required.Contains(c.Name) || new NullabilityInfoContext().Create(c).WriteState == NullabilityState.NotNull) throw Refused($"NOT NULL constraint failed: {t.Name}.{c.Name}");
            foreach (var u in t.Unique) if (t.Rows.Any(r => !Equals(t.Key.GetValue(r), t.Key.GetValue(row)) && u.All(n => { var p = t.Type.GetProperty(n)!; object? a = p.GetValue(r), b = p.GetValue(row); return a is not null && (t.NoCase.Contains(n) ? string.Equals((string?)a, (string?)b, StringComparison.OrdinalIgnoreCase) : Equals(a, b)); }))) throw Refused($"UNIQUE constraint failed: {string.Join(", ", u.Select(n => t.Name + "." + n))}");
        }
        internal int Delete(Table t, object row)
        {
            int n = 1; foreach (var l in Tables.Values.SelectMany(x => x.Links).Where(l => l.To == t).ToList())
                foreach (var child in l.From.Rows.Where(r => Equals(l.Key.GetValue(r), t.Key.GetValue(row))).ToList())
                    switch (l.OnDelete ?? (Nullable.GetUnderlyingType(l.Key.PropertyType) is null ? DeleteBehavior.Cascade : DeleteBehavior.Restrict)) { case DeleteBehavior.Cascade: Delete(l.From, child); break; case DeleteBehavior.SetNull: l.Key.SetValue(child, null); break; default: throw Refused("FOREIGN KEY constraint failed"); }
            t.Rows.Remove(row); return n;
        }

        // ---- queries ----
        // Copies of all the rows, connected to each other. A query runs on these.
        internal Dictionary<Type, IList> Graph()
        {
            var g = Tables.Values.ToDictionary(t => t.Type, t => { var l = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(t.Type))!; foreach (var r in t.Rows.OrderBy(r => t.Key.GetValue(r))) l.Add(Copy(t, r)); return l; });
            foreach (var l in Tables.Values.SelectMany(t => t.Links)) foreach (var child in g[l.From.Type]) { var parent = g[l.To.Type].Cast<object>().FirstOrDefault(p => Equals(l.To.Key.GetValue(p), l.Key.GetValue(child))); if (parent is null) continue; l.One?.SetValue(child, parent); if (l.Many is not null) { if (l.Many.GetValue(parent) is not IList list) l.Many.SetValue(parent, list = (IList)Activator.CreateInstance(l.Many.PropertyType)!); list.Add(child); } }
            return g;
        }
        internal object Load(object full, bool track, List<LambdaExpression[]> includes)
        {
            var t = Tables[full.GetType()]; object? mine = track ? Tracked.Values.FirstOrDefault(e => e.Table == t && Equals(t.Key.GetValue(e.Entity), t.Key.GetValue(full)))?.Entity : null;
            if (mine is null) { mine = Copy(t, full); if (track) Track(mine, EntityState.Unchanged); }
            foreach (var group in includes.GroupBy(i => Member(i[0]).Name))
            {
                var p = Member(group.First()[0]); var rest = group.Where(i => i.Length > 1).Select(i => i[1..]).ToList(); var value = group.First()[0].Compile().DynamicInvoke(full);
                if (value is IEnumerable many) { var list = (IList)Activator.CreateInstance(p.PropertyType)!; foreach (var x in many) { var c = Load(x, track, rest); list.Add(c); Tables[x.GetType()].Links.FirstOrDefault(l => l.Many?.Name == p.Name && l.To == t)?.One?.SetValue(c, mine); } p.SetValue(mine, list); }
                else p.SetValue(mine, value is null ? null : Load(value, track, rest));
            }
            return mine;
        }
        static PropertyInfo Member(LambdaExpression e) { var b = e.Body; while (b is not MemberExpression) b = b is MethodCallExpression m ? m.Arguments[0] : ((UnaryExpression)b).Operand; return (PropertyInfo)((MemberExpression)b).Member; }
    }

    public interface IIncludableQueryable<out T, out TProperty> : IQueryable<T> { }
    internal class Query<T>(DbContext db, Expression? e) : IOrderedQueryable<T>
    {
        internal DbContext Context => db; public Expression Expression => e ?? Expression.Constant(this); public Type ElementType => typeof(T); public IQueryProvider Provider => new Runner(db);
        public IEnumerator<T> GetEnumerator() => Provider.Execute<IEnumerable<T>>(Expression).GetEnumerator(); IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
    internal class Included<T, TProperty>(DbContext db, Expression e) : Query<T>(db, e), IIncludableQueryable<T, TProperty>;
    public class DbSet<T> : IQueryable<T> where T : class
    {
        readonly DbContext db; public DbSet(DbContext context) => db = context;
        public Expression Expression => Expression.Constant(this, typeof(IQueryable<T>)); public Type ElementType => typeof(T); public IQueryProvider Provider => new Runner(db);
        public IEnumerator<T> GetEnumerator() => Provider.Execute<IEnumerable<T>>(Expression).GetEnumerator(); IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public EntityEntry<T> Add(T entity) => db.Add(entity);
        public void AddRange(params T[] entities) { foreach (var e in entities) db.Add(e); }
        public void AddRange(IEnumerable<T> entities) { foreach (var e in entities) db.Add(e); }
        public EntityEntry<T> Update(T entity) => db.Update(entity);
        public EntityEntry<T> Remove(T entity) => db.Remove(entity);
        public void RemoveRange(IEnumerable<T> entities) { foreach (var e in entities.ToList()) db.Remove(e); }
        public ValueTask<T?> FindAsync(params object?[] key) => ValueTask.FromResult(Find(key));
        public T? Find(params object?[] key)
        {
            var t = db.Tables[typeof(T)]; var known = db.Tracked.Values.FirstOrDefault(e => e.Table == t && Equals(t.Key.GetValue(e.Entity), key[0])); if (known is not null) return known.State == EntityState.Deleted ? null : (T)known.Entity;
            var x = Expression.Parameter(typeof(T)); return this.FirstOrDefault(Expression.Lambda<Func<T, bool>>(Expression.Equal(Expression.Property(x, t.Key), Expression.Constant(key[0])), x));
        }
    }

    internal class Runner(DbContext db) : IQueryProvider
    {
        public IQueryable CreateQuery(Expression e) => throw new NotSupportedException();
        public IQueryable<T> CreateQuery<T>(Expression e) => new Query<T>(db, e);
        public object? Execute(Expression e) => Execute<object>(e);
        public T Execute<T>(Expression e)
        {
            var w = new Rewriter(db); var body = w.Visit(e); var data = Array.Empty<object>().AsQueryable().Provider;
            string kind = e is MethodCallExpression m ? m.Method.Name : ""; Db.Log($"SELECT{(kind is "Count" ? " COUNT(*)" : kind is "Any" or "All" ? " EXISTS" : kind is "Sum" or "Max" or "Min" or "Average" ? " " + kind.ToUpper() : "")} FROM {w.First}{(w.Joined.Count > 0 ? " JOIN " + string.Join(", ", w.Joined.Distinct()) : "")}{(w.Where ? " WHERE …" : "")}{(w.Group ? " GROUP BY …" : "")}");
            if (typeof(IEnumerable).IsAssignableFrom(typeof(T)) && typeof(T) != typeof(string) && typeof(T).IsGenericType)
            {
                var item = typeof(T).GetGenericArguments()[0]; var rows = (IEnumerable)typeof(Queryable).GetMethods().First(x => x.Name == "AsQueryable" && x.IsGenericMethod).MakeGenericMethod(item).Invoke(null, [Array.CreateInstance(item, 0)])!;
                var query = (IEnumerable)typeof(IQueryProvider).GetMethods().First(x => x.Name == "CreateQuery" && x.IsGenericMethod).MakeGenericMethod(item).Invoke(((IQueryable)rows).Provider, [body])!; var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(item))!;
                foreach (var x in query) list.Add(Finish(x, w)); return (T)list;
            }
            return (T)Finish(data.Execute<T>(body), w)!;
        }
        object? Finish(object? x, Rewriter w) => x is not null && db.Tables.ContainsKey(x.GetType()) ? db.Load(x, w.Track, w.Includes) : x;
    }

    // Puts the rows in place of the DbSet, and collects Include and AsNoTracking.
    internal class Rewriter(DbContext db) : ExpressionVisitor
    {
        readonly Dictionary<Type, IList> graph = db.Graph(); internal bool Track = true, Where, Group; internal string First = "?"; internal List<string> Joined = new(); internal List<LambdaExpression[]> Includes = new(); int inside, select;
        Expression Rows(Type t) { string name = db.Tables[t].Name; if (inside == 0 && First == "?") First = name; else Joined.Add(name); return Expression.Constant(typeof(Queryable).GetMethods().First(x => x.Name == "AsQueryable" && x.IsGenericMethod).MakeGenericMethod(t).Invoke(null, [graph[t]]), typeof(IQueryable<>).MakeGenericType(t)); }
        static bool IsSet(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(DbSet<>);
        protected override Expression VisitConstant(ConstantExpression c) => c.Value is not null && IsSet(c.Value.GetType()) ? Rows(c.Value.GetType().GetGenericArguments()[0]) : c;
        protected override Expression VisitMember(MemberExpression m)
        {
            if (IsSet(m.Type)) return Rows(m.Type.GetGenericArguments()[0]);
            if (typeof(IQueryable).IsAssignableFrom(m.Type) && Expression.Lambda(m).Compile().DynamicInvoke() is IQueryable q && q.Provider is Runner) return Visit(q.Expression);
            if (m.Member is PropertyInfo p && m.Expression is not null && db.Tables.TryGetValue(p.DeclaringType!, out var t)) { var l = db.Tables.Values.SelectMany(x => x.Links).FirstOrDefault(l => l.One == p || l.Many == p); if (l is not null) Joined.Add((l.One == p ? l.To : l.From).Name); else if (!p.CanWrite && select == 0) throw Untranslatable(m); }
            return base.VisitMember(m);
        }
        static InvalidOperationException Untranslatable(Expression e) => new($"The LINQ expression '{e}' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable', 'AsAsyncEnumerable', 'ToList', or 'ToListAsync'.");
        protected override Expression VisitLambda<T>(Expression<T> node) { inside++; try { return base.VisitLambda(node); } finally { inside--; } }
        protected override Expression VisitMethodCall(MethodCallExpression m)
        {
            var on = m.Method.DeclaringType!;
            if (on == typeof(EntityFrameworkQueryableExtensions))
            {
                var inner = Visit(m.Arguments[0]);
                if (m.Method.Name == "AsNoTracking") Track = false;
                else if (m.Method.Name == "Include") Includes.Add([(LambdaExpression)((UnaryExpression)m.Arguments[1]).Operand]);
                else if (m.Method.Name == "ThenInclude") Includes.Add([.. Includes[^1], (LambdaExpression)((UnaryExpression)m.Arguments[1]).Operand]);
                if (m.Method.Name.Contains("Include")) foreach (var t in db.Tables.Values) if (t.Type == (m.Method.GetGenericArguments()[^1] is { IsGenericType: true } g ? g.GetGenericArguments()[0] : m.Method.GetGenericArguments()[^1])) Joined.Add(t.Name);
                return inner;
            }
            if (inside == 0 && m.Method.Name is "Where" || inside == 0 && m.Arguments.Count > 1 && m.Method.Name is "Count" or "Any" or "First" or "FirstOrDefault" or "Single" or "SingleOrDefault") Where = true; if (m.Method.Name == "GroupBy") Group = true;
            bool data = m.Object is not null || m.Arguments.Count > 0; string? home = on.Assembly.GetName().Name;
            if (data && select == 0 && inside > 0 && home != typeof(DbContext).Assembly.GetName().Name && !(home == "System.Private.CoreLib" || home!.StartsWith("System.") || home == "mscorlib") && new Uses().In(m)) throw Untranslatable(m);
            bool isSelect = on == typeof(Queryable) && m.Method.Name == "Select" && inside == 0; if (!isSelect) return base.VisitMethodCall(m);
            var source = Visit(m.Arguments[0]); select++; try { return Expression.Call(null, m.Method, source, Visit(m.Arguments[1])); } finally { select--; }
        }
        sealed class Uses : ExpressionVisitor { bool found; public bool In(Expression e) { Visit(e); return found; } protected override Expression VisitParameter(ParameterExpression p) { found = true; return p; } }
        protected override Expression VisitBinary(BinaryExpression b)
        {
            bool NoCase(Expression e) => e is MemberExpression { Member: PropertyInfo p } && db.Tables.TryGetValue(p.DeclaringType!, out var t) && t.NoCase.Contains(p.Name);
            if (b.NodeType is ExpressionType.Equal or ExpressionType.NotEqual && b.Left.Type == typeof(string) && (NoCase(b.Left) || NoCase(b.Right))) { Expression same = Expression.Call(typeof(string).GetMethod("Equals", [typeof(string), typeof(string), typeof(StringComparison)])!, Visit(b.Left), Visit(b.Right), Expression.Constant(StringComparison.OrdinalIgnoreCase)); return b.NodeType == ExpressionType.Equal ? same : Expression.Not(same); }
            return base.VisitBinary(b);
        }
    }

    public class UpdateSettersBuilder<T>
    {
        internal List<(PropertyInfo Property, Delegate Value)> Set = new();
        public UpdateSettersBuilder<T> SetProperty<TValue>(Expression<Func<T, TValue>> p, TValue value) { Set.Add(((PropertyInfo)((MemberExpression)p.Body).Member, (Func<T, TValue>)(_ => value))); return this; }
        public UpdateSettersBuilder<T> SetProperty<TValue>(Expression<Func<T, TValue>> p, Expression<Func<T, TValue>> value) { Set.Add(((PropertyInfo)((MemberExpression)p.Body).Member, value.Compile())); return this; }
    }

    public static class EntityFrameworkQueryableExtensions
    {
        static MethodInfo Me(string name, int generic) => typeof(EntityFrameworkQueryableExtensions).GetMethods().First(m => m.Name == name && m.GetGenericArguments().Length == generic);
        static DbContext Of<T>(IQueryable<T> q) { var e = q.Expression; while (e is MethodCallExpression m) e = m.Arguments[0]; return (DbContext)((ConstantExpression)e).Value!.GetType().GetField("db", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(((ConstantExpression)e).Value)!; }
        public static IQueryable<T> AsNoTracking<T>(this IQueryable<T> q) where T : class => new Query<T>(Of(q), Expression.Call(null, Me("AsNoTracking", 1).MakeGenericMethod(typeof(T)), q.Expression));
        public static IIncludableQueryable<T, TProperty> Include<T, TProperty>(this IQueryable<T> q, Expression<Func<T, TProperty>> p) where T : class => new Included<T, TProperty>(Of(q), Expression.Call(null, Me("Include", 2).MakeGenericMethod(typeof(T), typeof(TProperty)), q.Expression, Expression.Quote(p)));
        public static IIncludableQueryable<T, TProperty> ThenInclude<T, TPrevious, TProperty>(this IIncludableQueryable<T, IEnumerable<TPrevious>?> q, Expression<Func<TPrevious, TProperty>> p) where T : class => new Included<T, TProperty>(Of(q), Expression.Call(null, typeof(EntityFrameworkQueryableExtensions).GetMethods().First(m => m.Name == "ThenInclude").MakeGenericMethod(typeof(T), typeof(TPrevious), typeof(TProperty)), q.Expression, Expression.Quote(p)));

        public static Task<List<T>> ToListAsync<T>(this IQueryable<T> q, CancellationToken token = default) => Task.FromResult(q.ToList());
        public static Task<T[]> ToArrayAsync<T>(this IQueryable<T> q) => Task.FromResult(q.ToArray());
        public static Task<Dictionary<TKey, T>> ToDictionaryAsync<T, TKey>(this IQueryable<T> q, Func<T, TKey> key) where TKey : notnull => Task.FromResult(q.ToList().ToDictionary(key));
        public static Task<T> FirstAsync<T>(this IQueryable<T> q) => Task.FromResult(q.First());
        public static Task<T> FirstAsync<T>(this IQueryable<T> q, Expression<Func<T, bool>> p) => Task.FromResult(q.First(p));
        public static Task<T?> FirstOrDefaultAsync<T>(this IQueryable<T> q) => Task.FromResult(q.FirstOrDefault());
        public static Task<T?> FirstOrDefaultAsync<T>(this IQueryable<T> q, Expression<Func<T, bool>> p) => Task.FromResult(q.FirstOrDefault(p));
        public static Task<T> SingleAsync<T>(this IQueryable<T> q) => Task.FromResult(q.Single());
        public static Task<T> SingleAsync<T>(this IQueryable<T> q, Expression<Func<T, bool>> p) => Task.FromResult(q.Single(p));
        public static Task<T?> SingleOrDefaultAsync<T>(this IQueryable<T> q) => Task.FromResult(q.SingleOrDefault());
        public static Task<T?> SingleOrDefaultAsync<T>(this IQueryable<T> q, Expression<Func<T, bool>> p) => Task.FromResult(q.SingleOrDefault(p));
        public static Task<int> CountAsync<T>(this IQueryable<T> q) => Task.FromResult(q.Count());
        public static Task<int> CountAsync<T>(this IQueryable<T> q, Expression<Func<T, bool>> p) => Task.FromResult(q.Count(p));
        public static Task<bool> AnyAsync<T>(this IQueryable<T> q) => Task.FromResult(q.Any());
        public static Task<bool> AnyAsync<T>(this IQueryable<T> q, Expression<Func<T, bool>> p) => Task.FromResult(q.Any(p));
        public static Task<int> SumAsync<T>(this IQueryable<T> q, Expression<Func<T, int>> p) => Task.FromResult(q.Sum(p));
        public static Task<TValue?> MaxAsync<T, TValue>(this IQueryable<T> q, Expression<Func<T, TValue>> p) => Task.FromResult(q.Max(p));

        static (DbContext, Table, List<object>) Hits<T>(IQueryable<T> q) where T : class { var db = Of(q); int n = Db.Sql.Count; bool show = Db.Show; Db.Show = false; var t = db.Tables[typeof(T)]; var ids = q.AsNoTracking().ToList().Select(x => t.Key.GetValue(x)).ToHashSet(); Db.Show = show; Db.Sql.RemoveRange(n, Db.Sql.Count - n); return (db, t, t.Rows.Where(r => ids.Contains(t.Key.GetValue(r))).ToList()); }
        public static Task<int> ExecuteDeleteAsync<T>(this IQueryable<T> q) where T : class { var (db, t, rows) = Hits(q); Db.Log($"DELETE FROM {t.Name} WHERE …"); var undo = db.Remember(); try { foreach (var r in rows) if (t.Rows.Contains(r)) db.Delete(t, r); } catch (DbUpdateException e) { undo(); throw e.InnerException!; } return Task.FromResult(rows.Count); }
        public static Task<int> ExecuteUpdateAsync<T>(this IQueryable<T> q, Action<UpdateSettersBuilder<T>> set) where T : class
        {
            var b = new UpdateSettersBuilder<T>(); set(b); var (_, t, rows) = Hits(q); Db.Log($"UPDATE {t.Name} SET {string.Join(", ", b.Set.Select(s => s.Property.Name))} WHERE …");
            foreach (var r in rows) { var values = b.Set.Select(s => (s.Property, Value: s.Value.DynamicInvoke(r))).ToList(); foreach (var (p, v) in values) p.SetValue(r, v); }
            return Task.FromResult(rows.Count);
        }
    }
}
