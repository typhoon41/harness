using GMForce.AI.Harness.Domain.Enumerations;

namespace GMForce.AI.Harness.Domain.Models;

public record TicketRunState(TicketIdentity Ticket, string Branch, RunStatus Status, DateTimeOffset CreatedAt)
{
    public DateTimeOffset? StartedAt { get; init; }
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>The ticket text that passed the readiness check.</summary>
    public string? Fingerprint { get; init; }

    public Guid? SessionId { get; init; }
    public int RepairRounds { get; init; }

    /// <summary>What the last round left wrong, for Claude to repair in the next one.</summary>
    public string? Problems { get; init; }

    public decimal EarlierCost { get; init; }

    /// <summary>Claude reports the total of the whole session, so each answer replaces the value before it.</summary>
    public decimal SessionCost { get; init; }

    public string? Reason { get; init; }
    public IReadOnlyList<MissingDetail> Missing { get; init; } = [];
    public PullRequestDraft? PullRequest { get; init; }
    public string? CheckedCommit { get; init; }
    public Uri? PullRequestUrl { get; init; }
    public Notice? Notice { get; init; }
}
