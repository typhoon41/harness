using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class AgentOutcomes
{
    public static MissingDetail Gap => new("Which colour?", "Somebody guesses.", "Blue.");

    public static AgentOutcome Ready => Estimated(true, "Clear.");

    public static AgentOutcome NotReady => Estimated(false, "Unclear.", Gap);

    public static AgentOutcome ReadyWithGaps => Estimated(true, "Nearly clear.", Gap);

    public static AgentOutcome RefusedWithoutReason => Estimated(false, "No.");

    public static AgentOutcome Finished => Report("feat: add a button");

    public static AgentOutcome Blocked => new AgentAnswer(new ImplementationReport(false, "Stopped.", "", "", [Gap]), 1m);

    public static AgentOutcome GivenUp => new AgentAnswer(new ImplementationReport(false, "Too hard.", "", "", []), 1m);

    public static AgentOutcome Broken => new AgentFailure("The agent ended without an answer.");

    /// <summary>Finds the ticket ready and proposes these agents.</summary>
    public static AgentOutcome Choosing(params IReadOnlyList<AgentChoice> choices) =>
        new AgentAnswer(new Estimate(true, "Clear.", [], 2, "One button.", ["src/button.ts"], choices), 0.1m);

    public static AgentOutcome Report(string title) =>
        new AgentAnswer(new ImplementationReport(true, "Done.", title, "Adds a button.", []), 1m);

    public static AgentOutcome Spent(DateTimeOffset? resetsAt) => new UsageSpent(resetsAt);

    private static AgentAnswer Estimated(bool ready, string summary, params IReadOnlyList<MissingDetail> missing) =>
        new(new Estimate(ready, summary, missing, 2, "One button.", ["src/button.ts"],
            [new AgentChoice("Coding", "haiku", "One button needs no more.")]), 0.1m);
}
