using System.ComponentModel.DataAnnotations;

namespace MoreLab;

// One interface, two implementations.
public interface IGreeting
{
    string Hello(string name);
}
public class EnglishGreeting : IGreeting { public string Hello(string name) => $"Hello, {name}!"; }
public class FrenchGreeting : IGreeting { public string Hello(string name) => $"Bonjour, {name} !"; }

// A scoped service that tells us when the container disposes of it.
public class OrderSession : IDisposable
{
    private readonly ILogger<OrderSession> _logger;
    public string Id { get; } = Guid.NewGuid().ToString()[..8];

    public OrderSession(ILogger<OrderSession> logger)
    {
        _logger = logger;
        _logger.LogInformation("Session {Id} created", Id);
    }

    public void Dispose() => _logger.LogInformation("Session {Id} disposed", Id);
}

// Settings with a rule that involves two values.
public class OpeningHours
{
    [Range(0, 23)] public int Opens { get; set; }
    [Range(1, 24)] public int Closes { get; set; }
}
