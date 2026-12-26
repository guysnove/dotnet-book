namespace ArchLab.Services;

// Three tiny services. Each object gets a random id when it's created,
// so we can see when DI creates a new object and when it reuses one.
public class TransientThing { public string Id { get; } = Guid.NewGuid().ToString()[..8]; }
public class ScopedThing    { public string Id { get; } = Guid.NewGuid().ToString()[..8]; }
public class SingletonThing { public string Id { get; } = Guid.NewGuid().ToString()[..8]; }

// A service that asks for all three, so one request can get them twice.
public class Reporter
{
    public Reporter(TransientThing t, ScopedThing s, SingletonThing g)
    {
        Transient = t.Id; Scoped = s.Id; Singleton = g.Id;
    }
    public string Transient { get; }
    public string Scoped { get; }
    public string Singleton { get; }
}
