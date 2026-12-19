using System.Collections.Concurrent;
using GMForce.AI.Harness.Domain.Contracts;

namespace GMForce.AI.Harness.Infrastructure.Claude;

public class RunActivity : IRunActivity
{
    private const int LongestActivity = 200;
    private readonly ConcurrentDictionary<Guid, string> _activities = new();

    public void Report(Guid runId, string activity) =>
        _activities[runId] = activity.Length <= LongestActivity ? activity : $"{activity[..LongestActivity]}...";

    public string? Latest(Guid runId) => _activities.GetValueOrDefault(runId);

    public void Forget(Guid runId) => _activities.TryRemove(runId, out _);
}
