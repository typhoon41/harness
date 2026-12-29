using System.Security.Cryptography;
using System.Text;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>Tickets an agent compares with the work in progress at one go.</summary>
/// <param name="Tickets">The most urgent one first.</param>
/// <param name="Question">What the agent is asked.</param>
public record Comparison(IReadOnlyList<Ticket> Tickets, string Question)
{
    /// <summary>The same as long as neither these tickets nor the work in progress change.</summary>
    public string Fingerprint { get; } = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Question)));

    /// <summary>An agent can name anything, also a ticket that is not in the list.</summary>
    public Ticket? Named(string reference) =>
        Tickets.FirstOrDefault(ticket => ticket.Identity.Reference.Equals(reference.Trim('[', ']', ' '), StringComparison.OrdinalIgnoreCase));
}
