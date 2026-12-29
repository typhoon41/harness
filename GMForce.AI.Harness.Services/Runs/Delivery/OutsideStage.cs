using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Runs.Stages;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>
/// Needs nothing but answers from a page outside. A page that cannot be reached or refuses something is no reason to give up a
/// finished change, so the run waits and asks again.
/// </summary>
public abstract class OutsideStage(Patience patience) : IStage
{
    public abstract string Name { get; }

    public async Task<StageOutcome> Execute(TicketRun run, CancellationToken cancellationToken)
    {
        try
        {
            return await Look(run, cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException { InnerException: TimeoutException })
        {
            return patience.WaitFor(run, $"a better answer than this one: {exception.Message}");
        }
    }

    protected abstract Task<StageOutcome> Look(TicketRun run, CancellationToken cancellationToken);
}
