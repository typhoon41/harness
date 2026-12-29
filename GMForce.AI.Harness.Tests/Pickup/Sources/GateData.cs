namespace GMForce.AI.Harness.Tests.Pickup.Sources;

/// <param name="Looks">How many runs are in progress and how many wait for a person, at each look for a ticket since the start.</param>
/// <param name="Expected">Whether a ticket may be taken at each look.</param>
internal sealed record GateData(IReadOnlyList<(int InProgress, int Waiting)> Looks, IReadOnlyList<bool> Expected);
