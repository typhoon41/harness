using GMForce.AI.Harness.Domain.Models;
using GMForce.NDDD.Persistance;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

/// <summary>The columns are only what queries need. The run itself is stored as one JSON document.</summary>
public record TicketRunDto : EntityDto
{
    public string Tracker { get; private set; } = "";
    public string TicketId { get; private set; } = "";
    public long CreatedAt { get; private set; }
    public bool IsFinished { get; private set; }
    public string State { get; private set; } = "";

    public static TicketRunDto MapFrom(TicketRun run)
    {
        var result = new TicketRunDto { Id = run.Id };
        result.Update(run);
        return result;
    }

    public void Update(TicketRun run)
    {
        Tracker = run.State.Ticket.Tracker;
        TicketId = run.State.Ticket.Id;
        CreatedAt = run.State.CreatedAt.ToUnixTimeMilliseconds();
        IsFinished = run.IsFinished;
        State = RunDocument.Write(run.State);
    }

    public TicketRun MapToTicketRun() =>
        new(Id, RunDocument.Read(State) ?? throw new InvalidOperationException($"Run {Id} is stored without a state."));
}
