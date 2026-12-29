namespace GMForce.AI.Harness.Tests.Delivery.Sources;

/// <param name="Waited">How long the run has waited when it looks again.</param>
internal sealed record ThoroughLookData(TimeSpan Waited, bool Expected);
