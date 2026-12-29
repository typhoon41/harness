using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Reviews;

/// <summary>What it takes to have a change reviewed by two agents: a setting that allows it, and an estimate that wants it.</summary>
internal static class ReviewSettings
{
    public static KeyValuePair<string, string?> TwoReviewers => new("Stages:Review:Reviewers", "2");

    public static AgentOutcome BothReviewers => AgentOutcomes.Choosing(
        new AgentChoice("Review", "opus", "It is risky."), new AgentChoice("Review", "haiku", "A second look is cheap."));
}
