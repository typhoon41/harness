using GMForce.AI.Harness.Domain.Conditions;

namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Stage">The name of the stage the run is in, or ended in.</param>
public record TicketRunState(TicketIdentity Ticket, string Branch, string Stage, RunCondition Condition, DateTimeOffset CreatedAt)
{
    public DateTimeOffset? StartedAt { get; init; }
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>The ticket text that was estimated and found ready.</summary>
    public string? Fingerprint { get; init; }

    public int? Complexity { get; init; }
    public IReadOnlyList<string> LikelyPaths { get; init; } = [];

    /// <summary>Who does the later stages.</summary>
    public IReadOnlyList<AgentChoice> Choices { get; init; } = [];

    public Guid? SessionId { get; init; }
    public int RepairRounds { get; init; }

    public int Round => RepairRounds + 1;

    /// <summary>What the last round left wrong, for the agent to repair in the next one.</summary>
    public string? Problems { get; init; }

    public decimal EarlierCost { get; init; }

    /// <summary>An agent reports the total of the whole session, so each answer replaces the value before it.</summary>
    public decimal SessionCost { get; init; }

    public string? Reason { get; init; }
    public IReadOnlyList<MissingDetail> Missing { get; init; } = [];
    public PullRequestDraft? PullRequest { get; init; }
    public string? CheckedCommit { get; init; }
    public Uri? PullRequestUrl { get; init; }

    public string? ChosenFor(string stage) => Choices.FirstOrDefault(choice => choice.IsFor(stage))?.Agent;
}
