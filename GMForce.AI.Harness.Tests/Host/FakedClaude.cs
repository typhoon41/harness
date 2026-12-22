using System.Collections.Concurrent;
using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Gives the queued outcomes in order, then ready verdicts and finished reports.</summary>
public class PlayedClaude : IClaudeClient
{
    private readonly ConcurrentQueue<ClaudeRequest> _requests = new();
    private int _running;

    public Queue<ClaudeOutcome> Verdicts { get; } = new();

    public Queue<ClaudeOutcome> Reports { get; } = new();

    /// <summary>Called while a request is being answered, for what happens to a ticket in the meantime.</summary>
    public Action<ClaudeRequest> Meanwhile { get; set; } = _ => { };

    /// <summary>Holds every request until it is completed.</summary>
    public Task Hold { get; set; } = Task.CompletedTask;

    public int MostAtOnce { get; private set; }

    public IReadOnlyList<ClaudeRequest> Requests => [.. _requests];

    public IReadOnlyList<ClaudeRequest> Implementations =>
        [.. _requests.Where(request => request.Answer == typeof(ImplementationReport))];

    public async Task<ClaudeOutcome> Run(ClaudeRequest request, CancellationToken cancellationToken)
    {
        _requests.Enqueue(request);
        MostAtOnce = Math.Max(MostAtOnce, Interlocked.Increment(ref _running));
        try
        {
            await Hold.WaitAsync(cancellationToken);
            Meanwhile(request);
            return request.Answer == typeof(ReadinessVerdict)
                ? Verdicts.TryDequeue(out var verdict) ? verdict : ClaudeOutcomes.Ready
                : Reports.TryDequeue(out var report) ? report : ClaudeOutcomes.Finished;
        }
        finally
        {
            _ = Interlocked.Decrement(ref _running);
        }
    }
}
