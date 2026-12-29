using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>Nothing happens to the run before a person has answered.</summary>
/// <param name="Notices">What tells people about the question.</param>
public record AskHuman(string Decider, Question Question, IReadOnlyList<Notice> Notices) : StageOutcome(
    new Decision(Decider, "wait for a person", Question.Reason))
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now)
    {
        run.Ask(Question);
        foreach (var notice in Notices)
        {
            run.Owe(notice);
        }
    }
}
