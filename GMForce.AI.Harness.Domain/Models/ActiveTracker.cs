namespace GMForce.AI.Harness.Domain.Models;

/// <summary>The one tracker the settings name. Runs of any other tracker wait.</summary>
public record ActiveTracker(string Name)
{
    public bool Owns(TicketRun run) => run.State.Ticket.Tracker == Name;
}
