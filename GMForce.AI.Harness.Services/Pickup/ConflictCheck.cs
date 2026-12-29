using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>Lets an agent choose a ticket that does not get in the way of the work in progress.</summary>
public class ConflictCheck(ConflictPrompt prompt, PickupAgent agent, PickupMemory memory, DecisionLog decisions)
{
    // More would cost more to read than the comparison is worth. The others follow when these are taken.
    private const int MostCompared = 10;

    /// <summary>Returns null when every ticket has to wait. The same question is not asked twice.</summary>
    public async Task<PickedTicket?> Choose(IReadOnlyList<Ticket> candidates, IReadOnlyList<TicketRun> running, CancellationToken cancellationToken)
    {
        Ticket[] compared = [.. candidates.Take(MostCompared)];
        var question = await prompt.For(compared, running, cancellationToken);
        if (question == memory.Declined || await agent.Ask(question, cancellationToken) is not { } answer)
        {
            return null;
        }

        var result = Settle(compared, answer);
        memory.Declined = result is null ? question : null;
        return result;
    }

    /// <summary>Only a ticket from the list is taken, whatever the agent has named.</summary>
    private PickedTicket? Settle(IReadOnlyList<Ticket> candidates, PickupAnswer answer)
    {
        foreach (var skipped in answer.Report.Skipped)
        {
            if (Named(candidates, skipped.Ticket) is { } ticket)
            {
                decisions.Add(ticket.Identity, TicketChooser.StageName, new Decision(answer.Agent, "leave the ticket for later", skipped.Reason));
            }
        }

        if (Named(candidates, answer.Report.Ticket) is { } picked)
        {
            return PickedTicket.Of(candidates, picked, answer.Agent, answer.Report.Reason, answer.Cost);
        }

        decisions.Add(TicketChooser.StageName, new Decision(answer.Agent, "take no ticket now", answer.Report.Ticket.Length > 0
            ? $"It named '{answer.Report.Ticket}', which is none of the tickets it could choose from."
            : answer.Report.Reason));
        return null;
    }

    private static Ticket? Named(IReadOnlyList<Ticket> candidates, string reference) =>
        candidates.FirstOrDefault(ticket => ticket.Identity.Reference.Equals(reference.Trim('[', ']', ' '), StringComparison.OrdinalIgnoreCase));
}
