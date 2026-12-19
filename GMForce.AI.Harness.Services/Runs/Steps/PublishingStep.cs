using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Steps;

public class PublishingStep(
    FlagGuard flag,
    IWorkspace workspace,
    IPullRequestPublisher pullRequests,
    RunNotices notices,
    TimeProvider clock) : IRunStep
{
    public bool Accepts(RunStatus status) => status == RunStatus.Publishing;

    public async Task Execute(TicketRun run, CancellationToken cancellationToken)
    {
        if (await flag.Confirm(run, cancellationToken) is null)
        {
            return;
        }

        if (run.State is not { PullRequest: { } pullRequest, CheckedCommit: { } commit })
        {
            throw new InvalidOperationException($"Run {run.Id} is publishing without a checked change.");
        }

        await workspace.Push(run.State.Branch, commit, cancellationToken);
        var address = await pullRequests.Open(run.State.Branch, pullRequest.Title, pullRequest.Body(run.State.Ticket.Reference), cancellationToken);
        run.Complete(address, notices.Completed(address), clock.GetUtcNow());
    }
}
