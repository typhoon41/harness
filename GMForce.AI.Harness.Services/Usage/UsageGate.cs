using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;
using GMForce.NDDD.Contracts;

namespace GMForce.AI.Harness.Services.Usage;

/// <summary>Holds every agent back while the usage allowance is spent. The pause is stored, so it survives a restart.</summary>
public class UsageGate(
    IUsagePauseRetrievalRepository pauses,
    IUsagePauseModificationRepository changes,
    IUnitOfWork unitOfWork,
    HarnessSettings settings,
    TimeProvider clock) : IAllowance
{
    private static readonly TimeSpan LongestWait = TimeSpan.FromMinutes(1);

    public async Task WaitUntilOpen(CancellationToken cancellationToken)
    {
        // Another run can extend the pause, so it is read again at least once a minute.
        while (await pauses.Current(cancellationToken) is { ResumesAt: { } resumesAt } && resumesAt > clock.GetUtcNow())
        {
            var remaining = resumesAt - clock.GetUtcNow();
            await Task.Delay(remaining < LongestWait ? remaining : LongestWait, clock, cancellationToken);
        }
    }

    public async Task Close(DateTimeOffset? resetsAt, CancellationToken cancellationToken)
    {
        var current = await pauses.Current(cancellationToken);
        await Replace(current.Begin(resetsAt, clock.GetUtcNow(), settings.UsagePause.Interval()), cancellationToken);
    }

    public async Task Reopen(CancellationToken cancellationToken)
    {
        var current = await pauses.Current(cancellationToken);
        if (current.ResumesAt is not null && !current.IsActive(clock.GetUtcNow()))
        {
            await Replace(UsagePause.None, cancellationToken);
        }
    }

    private async Task Replace(UsagePause pause, CancellationToken cancellationToken)
    {
        await changes.Replace(pause, cancellationToken);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
