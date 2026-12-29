using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Settings;
using GMForce.NDDD.Contracts;

namespace GMForce.AI.Harness.Services.Usage;

/// <summary>
/// Holds every agent back while the usage allowance is spent. The pause is stored, so it survives a restart. Reviewers of one run
/// share this gate, and their database context allows only one of them at a time.
/// </summary>
public sealed class UsageGate(
    IUsagePauseRetrievalRepository pauses,
    IUsagePauseModificationRepository changes,
    IUnitOfWork unitOfWork,
    HarnessSettings settings,
    DecisionLog decisions,
    TimeProvider clock) : IAllowance, IDisposable
{
    private static readonly TimeSpan LongestWait = TimeSpan.FromMinutes(1);
    private readonly SemaphoreSlim _reading = new(1, 1);

    public async Task WaitUntilOpen(CancellationToken cancellationToken)
    {
        // Another run can extend the pause, so it is read again at least once a minute.
        while (await Alone(() => pauses.Current(cancellationToken), cancellationToken) is { ResumesAt: { } resumesAt }
            && resumesAt > clock.GetUtcNow())
        {
            var remaining = resumesAt - clock.GetUtcNow();
            await Task.Delay(remaining < LongestWait ? remaining : LongestWait, clock, cancellationToken);
        }
    }

    public Task Close(DateTimeOffset? resetsAt, CancellationToken cancellationToken) => Alone(async () =>
    {
        var current = await pauses.Current(cancellationToken);
        var pause = current.Begin(resetsAt, clock.GetUtcNow(), settings.UsagePause.Interval());
        if (pause != current)
        {
            decisions.Add(new Decision(Decision.Harness, $"every agent waits until {pause.ResumesAt:u}", resetsAt is null
                ? "The usage allowance is spent, and nobody said until when."
                : "The usage allowance is spent until its reset."));
        }

        return await Replace(pause, cancellationToken);
    }, cancellationToken);

    public Task Reopen(CancellationToken cancellationToken) => Alone(async () =>
    {
        var current = await pauses.Current(cancellationToken);
        if (current.ResumesAt is null || current.IsActive(clock.GetUtcNow()))
        {
            return current;
        }

        decisions.Add(new Decision(Decision.Harness, "every agent continues", "The usage allowance is open again."));
        return await Replace(UsagePause.None, cancellationToken);
    }, cancellationToken);

    public void Dispose() => _reading.Dispose();

    private async Task<UsagePause> Replace(UsagePause pause, CancellationToken cancellationToken)
    {
        await changes.Replace(pause, cancellationToken);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken);
        return pause;
    }

    private async Task<UsagePause> Alone(Func<Task<UsagePause>> work, CancellationToken cancellationToken)
    {
        await _reading.WaitAsync(cancellationToken);
        try
        {
            return await work();
        }
        finally
        {
            _ = _reading.Release();
        }
    }
}
