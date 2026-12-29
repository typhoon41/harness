using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class AgentOutcomes
{
    public static MissingDetail Gap => new("Which colour?", "Somebody guesses.", "Blue.");

    public static AgentOutcome Ready => new AgentAnswer(new ReadinessVerdict(true, "Clear.", []), 0.1m);

    public static AgentOutcome NotReady => new AgentAnswer(new ReadinessVerdict(false, "Unclear.", [Gap]), 0.1m);

    public static AgentOutcome ReadyWithGaps => new AgentAnswer(new ReadinessVerdict(true, "Nearly clear.", [Gap]), 0.1m);

    public static AgentOutcome RefusedWithoutReason => new AgentAnswer(new ReadinessVerdict(false, "No.", []), 0.1m);

    public static AgentOutcome Finished => Report("feat: add a button");

    public static AgentOutcome Blocked => new AgentAnswer(new ImplementationReport(false, "Stopped.", "", "", [Gap]), 1m);

    public static AgentOutcome GivenUp => new AgentAnswer(new ImplementationReport(false, "Too hard.", "", "", []), 1m);

    public static AgentOutcome Broken => new AgentFailure("The agent ended without an answer.");

    public static AgentOutcome Report(string title) =>
        new AgentAnswer(new ImplementationReport(true, "Done.", title, "Adds a button.", []), 1m);

    public static AgentOutcome Spent(DateTimeOffset? resetsAt) => new UsageSpent(resetsAt);
}
