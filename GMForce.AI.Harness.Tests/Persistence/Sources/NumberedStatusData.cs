namespace GMForce.AI.Harness.Tests.Persistence.Sources;

/// <param name="Expected">The tracker, the stage, the description and whether the run can be retried.</param>
internal sealed record NumberedStatusData(int Status, string Expected);
