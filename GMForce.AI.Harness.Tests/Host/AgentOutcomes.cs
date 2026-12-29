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

    /// <summary>The change is finished, but the agent wants a person to look at it.</summary>
    public static AgentOutcome Concerned => Implemented("feat: add a button", "It deletes stored data.");

    /// <summary>The description names a package like an account and opens a comment that would hide everything below it.</summary>
    public static AgentOutcome Careless =>
        new AgentAnswer(new ImplementationReport(true, "Done.", "feat: add a button", "Updates @types/node. <!-- draft", [], "", []), 1m);

    public static AgentOutcome Blocked => new AgentAnswer(new ImplementationReport(false, "Stopped.", "", "", [Gap], "", []), 1m);

    public static AgentOutcome GivenUp => new AgentAnswer(new ImplementationReport(false, "Too hard.", "", "", [], "", []), 1m);

    public static AgentOutcome Broken => new AgentFailure("The agent ended without an answer.");

    /// <summary>Finds the ticket ready and proposes these agents.</summary>
    public static AgentOutcome Choosing(params IReadOnlyList<AgentChoice> choices) =>
        new AgentAnswer(new Estimate(true, "Clear.", [], 2, "One button.", ["src/button.ts"], choices), 0.1m);

    public static AgentOutcome Report(string title) => Implemented(title, "");

    /// <summary>Finishes the change and proposes these agents for what follows.</summary>
    public static AgentOutcome FinishedChoosing(params IReadOnlyList<AgentChoice> choices) => Implemented("feat: add a button", "", choices);

    public static AgentOutcome Spent(DateTimeOffset? resetsAt) => new UsageSpent(resetsAt);

    private static AgentAnswer Implemented(string title, string humanReason, params IReadOnlyList<AgentChoice> choices) =>
        new(new ImplementationReport(true, "Done.", title, "Adds a button.", [], humanReason, choices), 1m);

    private static AgentAnswer Estimated(bool ready, string summary, params IReadOnlyList<MissingDetail> missing) =>
        new(new Estimate(ready, summary, missing, 2, "One button.", ["src/button.ts"],
            [new AgentChoice("Coding", "haiku", "One button needs no more.")]), 0.1m);
}
