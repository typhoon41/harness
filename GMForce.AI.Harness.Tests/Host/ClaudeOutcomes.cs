using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class ClaudeOutcomes
{
    public static MissingDetail Gap => new("Which colour?", "Somebody guesses.", "Blue.");

    public static ClaudeOutcome Ready => new ClaudeAnswer(new ReadinessVerdict(true, "Clear.", []), 0.1m);

    public static ClaudeOutcome NotReady => new ClaudeAnswer(new ReadinessVerdict(false, "Unclear.", [Gap]), 0.1m);

    public static ClaudeOutcome ReadyWithGaps => new ClaudeAnswer(new ReadinessVerdict(true, "Nearly clear.", [Gap]), 0.1m);

    public static ClaudeOutcome RefusedWithoutReason => new ClaudeAnswer(new ReadinessVerdict(false, "No.", []), 0.1m);

    public static ClaudeOutcome Finished => Report("feat: add a button");

    public static ClaudeOutcome Blocked => new ClaudeAnswer(new ImplementationReport(false, "Stopped.", "", "", [Gap]), 1m);

    public static ClaudeOutcome GivenUp => new ClaudeAnswer(new ImplementationReport(false, "Too hard.", "", "", []), 1m);

    public static ClaudeOutcome Broken => new ClaudeFailure("Claude ended without an answer.");

    public static ClaudeOutcome Report(string title) =>
        new ClaudeAnswer(new ImplementationReport(true, "Done.", title, "Adds a button.", []), 1m);

    public static ClaudeOutcome Spent(DateTimeOffset? resetsAt) => new UsageSpent(resetsAt);
}
