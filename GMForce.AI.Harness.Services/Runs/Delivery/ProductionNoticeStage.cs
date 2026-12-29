using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Runs.Stages;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>Tells people that the ticket can go to production. The harness itself never brings anything there.</summary>
public class ProductionNoticeStage(HumanCatalogue humans, RunNotices notices) : IStage
{
    public const string StageName = "ProductionNotice";

    public string Name => StageName;

    public Task<StageOutcome> Execute(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        var wanted = humans.WantedAt(Name);
        foreach (var notice in notices.ReadyForProduction(run, wanted))
        {
            run.Owe(notice);
        }

        return Task.FromResult<StageOutcome>(new Advance(new Decision(Decision.Harness, "tell people that the ticket is ready for production",
            $"Every configured stage is passed. Told: {string.Join(", ", wanted.Select(person => person.Name))}.")));
    }
}
