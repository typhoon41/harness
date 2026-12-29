using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Runs.Stages;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>Takes a question back that nobody has to answer any more.</summary>
public class PointlessQuestion(ITicketSource tickets, IPullRequests pullRequests, StageChain chain, DecisionLog decisions)
{
    /// <summary>
    /// Returns true when the run goes on without an answer. A merged change is already where it can do harm, so a question about it
    /// stays, even when the ticket has lost its flag.
    /// </summary>
    public async Task<bool> TakeBack(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (run.IsMerged)
        {
            return false;
        }

        if (run.State.PullRequestUrl is { } address && !(await pullRequests.Look(address, cancellationToken)).IsOpen)
        {
            decisions.Add(run, new Decision(Decision.Person, "merge or close the pull request", "It is no longer open."));
            run.StopWaiting();
            run.Enter(chain.After(ReviewStage.StageName)[0]);
            return true;
        }

        if (await tickets.Find(run.State.Ticket.Id, cancellationToken) is { IsFlagged: true })
        {
            return false;
        }

        run.StopWaiting();
        return true;
    }
}
