using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The ticket's author has to answer something first.</summary>
public record SendBack(string Summary, IReadOnlyList<MissingDetail> Missing, Notice Notice) : StageOutcome
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now)
    {
        run.SendBack(Summary, Missing, now);
        run.Owe(Notice);
    }
}
