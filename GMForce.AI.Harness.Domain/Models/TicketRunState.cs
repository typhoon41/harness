using GMForce.AI.Harness.Domain.Conditions;

namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Stage">The name of the stage the run is in, or ended in.</param>
public record TicketRunState(TicketIdentity Ticket, string Branch, string Stage, RunCondition Condition, DateTimeOffset CreatedAt)
{
    public DateTimeOffset? StartedAt { get; init; }
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>Grows whenever the work goes back or a person has decided, so the logs tell the attempts apart.</summary>
    public int Round { get; init; } = 1;

    /// <summary>The ticket text that was estimated and found ready.</summary>
    public string? Fingerprint { get; init; }

    public int? Complexity { get; init; }
    public IReadOnlyList<string> LikelyPaths { get; init; } = [];

    /// <summary>Who does the later stages. A stage has several entries when several agents do it.</summary>
    public IReadOnlyList<AgentChoice> Choices { get; init; } = [];

    public Guid? SessionId { get; init; }

    /// <summary>Only this agent can continue the session.</summary>
    public string? SessionAgent { get; init; }

    /// <summary>The repairs since the last review, because only so many are allowed in a row.</summary>
    public int RepairRounds { get; init; }

    /// <summary>What the last round left wrong, for the agent to repair in the next one.</summary>
    public string? Problems { get; init; }

    /// <summary>What reviewers and people want changed. Null as soon as the agent has dealt with it.</summary>
    public string? Feedback { get; init; }

    public decimal EarlierCost { get; init; }

    /// <summary>An agent reports the total of the whole session, so each answer replaces the value before it.</summary>
    public decimal SessionCost { get; init; }

    public string? Reason { get; init; }
    public IReadOnlyList<MissingDetail> Missing { get; init; } = [];
    public PullRequestDraft? PullRequest { get; init; }
    public string? CheckedCommit { get; init; }

    /// <summary>Why the coding agent wants a person to decide about its finished change.</summary>
    public string? Concern { get; init; }

    /// <summary>People have seen this commit, so later ones are added to it and never replace it.</summary>
    public string? PublishedCommit { get; init; }

    public Uri? PullRequestUrl { get; init; }
    public ReviewHistory Reviews { get; init; } = ReviewHistory.None;

    /// <summary>The next review starts after this commit. Null when it has to look at the whole change.</summary>
    public string? ReviewedCommit { get; init; }

    /// <summary>What a person has to answer. Null when the run waits for nobody.</summary>
    public Question? Question { get; init; }

    /// <summary>What has to happen outside before the stage can go on. Null when it waits for nothing.</summary>
    public Wait? Wait { get; init; }

    /// <summary>Every change of this run that reached the base branch, oldest first. Later ones repair what a test has found.</summary>
    public IReadOnlyList<MergedChange> Merged { get; init; } = [];

    /// <summary>The changes that did not pass on the test environment since a person has last decided.</summary>
    public int FailedTests { get; init; }

    public IReadOnlyList<AgentChoice> ChoicesFor(string stage) => [.. Choices.Where(choice => choice.IsFor(stage))];
}
