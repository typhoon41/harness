using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>Decides which ticket comes next. An agent is asked only when there is something the ticket could conflict with.</summary>
public class TicketChooser(AgentCatalogue catalogue, ConflictCheck check)
{
    /// <summary>The name under which the settings say who compares tickets.</summary>
    public const string StageName = "Pickup";

    /// <summary>Returns null when every ticket has to wait.</summary>
    /// <param name="candidates">At least one, the most urgent first.</param>
    public async Task<PickedTicket?> Choose(IReadOnlyList<Ticket> candidates, IReadOnlyList<TicketRun> running, CancellationToken cancellationToken)
    {
        if (running.Count == 0)
        {
            return PickedTicket.MostUrgent(candidates, "It is the most urgent one, and nothing is in progress that it could conflict with.");
        }

        return catalogue.HasAgentsFor(StageName)
            ? await check.Choose(candidates, running, cancellationToken)
            : PickedTicket.MostUrgent(candidates, "It is the most urgent one, and the settings name no agent that looks for conflicts.");
    }
}
