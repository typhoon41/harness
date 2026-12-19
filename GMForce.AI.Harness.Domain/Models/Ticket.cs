using System.Security.Cryptography;
using System.Text;

namespace GMForce.AI.Harness.Domain.Models;

/// <param name="IsFlagged">True only while somebody vouches for the ticket with the configured flag.</param>
public record Ticket(TicketIdentity Identity, bool IsFlagged, IReadOnlyList<TicketSection> Sections)
{
    public string Text()
    {
        var text = new StringBuilder().Append("# ").AppendLine(Identity.Title);
        foreach (var section in Sections)
        {
            _ = text.AppendLine().Append("## ").AppendLine(section.Name).AppendLine(section.Text.Trim());
        }

        return text.ToString();
    }

    public string Fingerprint() => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Text())));
}
