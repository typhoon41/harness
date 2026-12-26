namespace GMForce.AI.Harness.Tests.Persistence;

internal sealed record UpgradeOutcome(string[] Files, string[] StoredReferences, long CopiedRuns);
