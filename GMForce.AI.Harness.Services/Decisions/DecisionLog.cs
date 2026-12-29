using GMForce.AI.Harness.Domain.Models;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Decisions;

/// <summary>Why each run went the way it did. One line per decision, in a log of its own.</summary>
public partial class DecisionLog(ILogger<DecisionLog> logger)
{
    private const string Name = "Decisions";

    private static readonly Func<ILogger, string, IDisposable?> LogScope = LoggerMessage.DefineScope<string>("{Log}");

    public void Add(TicketRun run, Decision decision)
    {
        using var scope = RunLabels.Begin(logger, run, Name);
        Write(decision);
    }

    /// <summary>For a decision about a ticket that has no run yet.</summary>
    public void Add(TicketIdentity ticket, string stage, Decision decision)
    {
        using var scope = RunLabels.Begin(logger, ticket, stage, Name);
        Write(decision);
    }

    /// <summary>For a decision of a stage about no single ticket.</summary>
    public void Add(string stage, Decision decision)
    {
        using var scope = RunLabels.Begin(logger, stage, Name);
        Write(decision);
    }

    /// <summary>For a decision about all runs. It still names the run whose work led to it.</summary>
    public void Add(Decision decision)
    {
        using var scope = LogScope(logger, Name);
        Write(decision);
    }

    private void Write(Decision decision) =>
        LogDecision(decision.Decider, decision.Choice, decision.Rejected.Count > 0 ? string.Join(", ", decision.Rejected) : "none", OneLine(decision.Reason));

    /// <summary>A second line in the file would have no labels.</summary>
    private static string OneLine(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    [LoggerMessage(LogLevel.Information, "{Decider}: {Choice} | instead of: {Rejected} | because: {Reason}")]
    private partial void LogDecision(string decider, string choice, string rejected, string reason);
}
