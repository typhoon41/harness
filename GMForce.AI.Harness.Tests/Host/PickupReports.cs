using System.Text.RegularExpressions;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>What the agent that compares tickets can answer.</summary>
internal static partial class PickupReports
{
    public static AgentOutcome TakingNone => Taking("", new SkippedTicket("AB#8", "It changes the same button."));

    /// <param name="reference">The ticket as the agent spells it.</param>
    public static AgentOutcome Taking(string reference, params IReadOnlyList<SkippedTicket> skipped) =>
        new AgentAnswer(new PickupReport(reference, "It touches nothing else.", skipped), 0.02m);

    public static AgentOutcome TakingFirstOf(AgentRequest request) => Taking(Offered.Match(request.Prompt).Groups[1].Value);

    [GeneratedRegex(@"^\[(.+)\], priority", RegexOptions.Multiline)]
    private static partial Regex Offered { get; }
}
