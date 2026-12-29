using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The ticket's author has to answer something first.</summary>
public record SendBack(string Decider, string Summary, IReadOnlyList<MissingDetail> Missing, Notice Notice) : StageOutcome(
    new Decision(Decider, "send the ticket back", $"{Summary} Missing: {string.Join(" ", Missing.Select(detail => detail.What))}"))
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now)
    {
        run.SendBack(Summary, Missing, now);
        run.Owe(Notice);
    }
}
