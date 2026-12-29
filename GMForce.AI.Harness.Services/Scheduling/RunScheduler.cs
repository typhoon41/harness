using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Scheduling;

/// <summary>
/// Keeps at most the configured number of runs going. Runs interrupted by a restart are continued like queued ones, and a run
/// that waits for a person leaves its place to another.
/// </summary>
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "The semaphore's wait handle is never used, and a run that ends during the shutdown still signals it.")]
public partial class RunScheduler(
    IServiceScopeFactory scopes,
    HarnessSettings settings,
    IAgentActivity activity,
    ILogger<RunScheduler> logger)
{
    private readonly ConcurrentDictionary<Guid, ActiveRun> _active = new();
    private readonly SemaphoreSlim _changed = new(0);

    public async Task Fill(CancellationToken shutdown)
    {
        await using var scope = scopes.CreateAsyncScope();
        var runs = await scope.ServiceProvider.GetRequiredService<ITicketRunRetrievalRepository>().Unfinished(shutdown);
        var next = runs.Where(run => run.IsWorkable && !_active.ContainsKey(run.Id)).Take(settings.MaximumParallelRuns - _active.Count);
        foreach (var run in next)
        {
            var active = new ActiveRun(shutdown);
            _active[run.Id] = active;
            active.Begin(started => Work(run.Id, started, shutdown));
        }
    }

    /// <summary>Waits for the interrupted runs to let go of their services before the host disposes them.</summary>
    public Task Drain() => Task.WhenAll(_active.Values.Select(active => active.Work));

    public async Task<bool> Stop(Guid runId)
    {
        if (!_active.TryGetValue(runId, out var active))
        {
            return false;
        }

        await active.Stop();
        return true;
    }

    public void Wake() => _changed.Release();

    public async Task WaitForChange(TimeSpan longest, CancellationToken cancellationToken)
    {
        _ = await _changed.WaitAsync(longest, cancellationToken);
        while (_changed.Wait(0, CancellationToken.None))
        {
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Nothing awaits this task. The run stays unfinished and the next poll picks it up again.")]
    private async Task Work(Guid runId, ActiveRun active, CancellationToken shutdown)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await Process(scope.ServiceProvider, runId, active, shutdown);
        }
        catch (OperationCanceledException) when (shutdown.IsCancellationRequested)
        {
            LogInterrupted(runId);
        }
        catch (Exception exception)
        {
            LogBroken(exception, runId);
        }
        finally
        {
            activity.Forget(runId);
            _ = _active.TryRemove(runId, out _);
            active.Dispose();
            Wake();
        }
    }

    private static async Task Process(IServiceProvider services, Guid runId, ActiveRun active, CancellationToken shutdown)
    {
        var run = await services.GetRequiredService<ITicketRunRetrievalRepository>().Find(runId, shutdown)
            ?? throw new InvalidOperationException($"Run {runId} does not exist.");
        var pipeline = services.GetRequiredService<RunPipeline>();
        try
        {
            await pipeline.Process(run, active.Token);
        }
        catch (OperationCanceledException) when (active.IsStopped && !run.IsFinished)
        {
            await pipeline.Stop(run, shutdown);
        }
    }

    [LoggerMessage(LogLevel.Information, "Run {RunId} is interrupted by the shutdown and continues after the next start")]
    private partial void LogInterrupted(Guid runId);

    [LoggerMessage(LogLevel.Error, "Run {RunId} broke outside its pipeline")]
    private partial void LogBroken(Exception exception, Guid runId);
}
