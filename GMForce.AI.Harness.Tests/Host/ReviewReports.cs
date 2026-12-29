using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>What a reviewer can answer.</summary>
internal static class ReviewReports
{
    public static Finding Mistake => new("src/button.ts:3", "The button does nothing.", "The ticket wants it to save.", "Call the service.", true);

    public static Finding Taste => new("", "The name could be shorter.", "It is read often.", "Call it Save.", false);

    public static AgentOutcome Accepting => Answer("It is fine.", "", Taste);

    public static AgentOutcome Refusing => Answer("It does not work.", "", Mistake);

    public static AgentOutcome AskingForPerson => Because("Two colours are possible.");

    /// <summary>Accepts the change, but wants a person to decide for this reason.</summary>
    public static AgentOutcome Because(string humanReason) => Answer("It is fine.", humanReason);

    public static AgentOutcome Choosing(params IReadOnlyList<AgentChoice> choices) =>
        new AgentAnswer(new ReviewReport("It does not work.", [Mistake], "", choices), 0.5m);

    private static AgentAnswer Answer(string summary, string humanReason, params IReadOnlyList<Finding> findings) =>
        new(new ReviewReport(summary, findings, humanReason, []), 0.5m);
}
