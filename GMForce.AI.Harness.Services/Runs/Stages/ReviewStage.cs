using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Runs.Reviews;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Lets agents judge the published change. Whether a person is needed is settled before anything else.</summary>
public class ReviewStage(
    ITicketSource tickets,
    IWorkspace workspace,
    ReviewPanel panel,
    Escalation escalation,
    HumanGate gate,
    ReviewText texts,
    RunNotices notices,
    StageChain chain) : EstimatedStage(tickets)
{
    public const string StageName = "Review";

    public override string Name => StageName;

    protected override async Task<StageOutcome> WorkOnEstimated(TicketRun run, Ticket ticket, CancellationToken cancellationToken)
    {
        var worktree = await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
        var round = await panel.Judge(run, ticket, worktree, cancellationToken);
        run.Review(round);
        run.Owe(notices.Described(run));
        if (escalation.ReasonFor(run) is { } reason)
        {
            return gate.Ask(run, Decision.Harness, reason, chain.After(Name)[0]);
        }

        return round.IsBlocking()
            ? new Rework(CodingStage.StageName, texts.Findings(round), "The reviewers found something that must change, and nobody needs a person.")
            : new Advance(new Decision(Decision.Harness, "the change is accepted", "No reviewer found anything that must change."));
    }
}
