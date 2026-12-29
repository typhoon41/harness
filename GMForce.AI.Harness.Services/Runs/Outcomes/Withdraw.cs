using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>Nobody wants the work any more.</summary>
public record Withdraw(string Reason) : StageOutcome(new Decision(Decision.Harness, "stop the run", Reason))
{
    private const string Lost = "The ticket is no longer flagged as ready.";

    /// <summary>
    /// Ends a run in silence only while nothing of it is in the base branch. A merged change that still needs work is a failure
    /// somebody has to hear about.
    /// </summary>
    /// <exception cref="RunFailedException">A part of the work is already merged.</exception>
    public static Withdraw Unflagged(TicketRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return run.State.Merged is [.., var merged]
            ? throw new RunFailedException($"{Lost} Its change is merged as commit {merged.Commit}, but it needs more work.\n\n{run.State.Feedback}".TrimEnd())
            : new Withdraw(Lost);
    }

    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Cancel(Reason, now);
}
