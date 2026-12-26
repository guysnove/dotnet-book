using Microsoft.Extensions.Diagnostics.HealthChecks;
using TaskFlow.Services;

namespace TaskFlow.HealthChecks;

// Practice B: "Healthy" when nothing is overdue, "Degraded" otherwise.
public class OverdueHealthCheck : IHealthCheck
{
    private readonly ITaskRepository _repository;
    private readonly TimeProvider _time;

    public OverdueHealthCheck(ITaskRepository repository, TimeProvider time)
    {
        _repository = repository;
        _time = time;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
                                                    CancellationToken cancellationToken = default)
    {
        var today = _time.Today();
        int overdue = _repository.GetAll().Count(t => t.IsOverdue(today));
        var result = overdue == 0
            ? HealthCheckResult.Healthy("No overdue tasks")
            : HealthCheckResult.Degraded($"{overdue} overdue task(s)");
        return Task.FromResult(result);
    }
}
