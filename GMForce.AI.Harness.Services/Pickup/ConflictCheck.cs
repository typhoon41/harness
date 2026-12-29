using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>Lets an agent choose a ticket that does not get in the way of the work in progress.</summary>
public class ConflictCheck(ConflictPrompt prompt, PickupAgent agent, PickupMemory memory, DecisionLog decisions)
{
    /// <summary>
    /// Returns null when no ticket was found that can be taken now. At most one question is asked, because nobody's answer is read
    /// meanwhile. The next look goes on with the less urgent tickets, and no question is asked twice.
    /// </summary>
    public async Task<PickedTicket?> Choose(IReadOnlyList<Ticket> candidates, IReadOnlyList<TicketRun> running, CancellationToken cancellationToken)
    {
        var comparisons = await prompt.For(candidates, running, cancellationToken);
        if (comparisons.FirstOrDefault(comparison => !memory.Declined.Contains(comparison.Fingerprint)) is not { } next
            || await agent.Ask(next.Question, cancellationToken) is not { } answer)
        {
            return null;
        }

        var result = Settle(next, answer);
        if (result is null)
        {
            memory.Declined = [.. comparisons.Select(comparison => comparison.Fingerprint).Intersect(memory.Declined), next.Fingerprint];
        }

        return result;
    }

    /// <summary>Only a ticket from the list is taken, whatever the agent has named.</summary>
    private PickedTicket? Settle(Comparison comparison, PickupAnswer answer)
    {
        foreach (var skipped in answer.Report.Skipped)
        {
            if (comparison.Named(skipped.Ticket) is { } ticket)
            {
                decisions.Add(ticket.Identity, TicketChooser.StageName, new Decision(answer.Agent, "leave the ticket for later", skipped.Reason));
            }
        }

        if (comparison.Named(answer.Report.Ticket) is { } picked)
        {
            return PickedTicket.Of(comparison.Tickets, picked, answer.Agent, answer.Report.Reason, answer.Cost);
        }

        decisions.Add(TicketChooser.StageName, new Decision(answer.Agent, "take no ticket now", answer.Report.Ticket.Length > 0
            ? $"It named '{answer.Report.Ticket}', which is none of the tickets it could choose from."
            : answer.Report.Reason)
        {
            Rejected = [.. comparison.Tickets.Select(ticket => ticket.Identity.Reference)]
        });
        return null;
    }
}
