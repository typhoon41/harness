namespace GMForce.AI.Harness.Tests.Settings.Sources;

/// <param name="Required">The settings of this tracker that the example file leaves open.</param>
internal sealed record TrackerSettingsData(string Source, IReadOnlyList<string> Required);
