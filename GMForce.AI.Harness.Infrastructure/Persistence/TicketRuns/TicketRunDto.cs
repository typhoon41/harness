using System.Text.Json;
using GMForce.AI.Harness.Domain.Models;
using GMForce.NDDD.Persistance;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

/// <summary>The columns are only what queries need. The run itself is stored as one JSON document.</summary>
public record TicketRunDto : EntityDto
{
    private static readonly JsonSerializerOptions Options = new() { Converters = { new RunStatusConverter(), new TrackerConverter() } };

    public int Tracker { get; private set; }
    public string TicketId { get; private set; } = "";
    public long CreatedAt { get; private set; }
    public bool IsFinished { get; private set; }
    public bool OwesNotice { get; private set; }
    public string State { get; private set; } = "";

    public static TicketRunDto MapFrom(TicketRun run)
    {
        var result = new TicketRunDto { Id = run.Id };
        result.Update(run);
        return result;
    }

    public void Update(TicketRun run)
    {
        Tracker = run.State.Ticket.Tracker.Value;
        TicketId = run.State.Ticket.Id;
        CreatedAt = run.State.CreatedAt.ToUnixTimeMilliseconds();
        IsFinished = run.IsFinished;
        OwesNotice = run.State.Notice is { IsDelivered: false };
        State = JsonSerializer.Serialize(run.State, Options);
    }

    public TicketRun MapToTicketRun() => new(Id, JsonSerializer.Deserialize<TicketRunState>(State, Options)
        ?? throw new InvalidOperationException($"Run {Id} is stored without a state."));
}
