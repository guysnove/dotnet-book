namespace ArchLab.Services;

// A hosted service: the host starts it with the app, and it runs in the background,
// with no request involved.
public class QueueWatcher : BackgroundService
{
    private readonly ILogger<QueueWatcher> _logger;

    public QueueWatcher(ILogger<QueueWatcher> logger) => _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int round = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            round++;
            _logger.LogInformation("Queue checked (round {Round})", round);
            try { await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken); }
            catch (TaskCanceledException) { break; }     // the app is stopping
        }
        _logger.LogInformation("Queue watcher stopped after {Rounds} rounds", round);
    }
}

// A mistake on purpose (see Program.cs): a singleton that asks for a scoped service.
public class Basket { public string Id { get; } = Guid.NewGuid().ToString()[..8]; }
public class MenuCache
{
    public MenuCache(Basket basket) => BasketId = basket.Id;
    public string BasketId { get; }
}
