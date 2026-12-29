using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>What the harness is busy with at the moment it looks for another ticket.</summary>
/// <param name="Runs">Every unfinished run.</param>
/// <param name="PausedUntil">When the usage allowance opens again. Null while it is open.</param>
public record Workload(IReadOnlyList<TicketRun> Runs, DateTimeOffset? PausedUntil)
{
    /// <summary>Released runs that still wait for a free place are among them, so they come before every new ticket.</summary>
    public IReadOnlyList<TicketRun> InProgress => [.. Runs.Where(run => run.IsWorkable)];

    public int WaitingForPerson => Runs.Count(run => run.State.Condition.IsWaitingForHuman);
}
