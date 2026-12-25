namespace GMForce.AI.Harness.Tests.Settings.Sources;

/// <param name="Name">The setting under <c>Harness</c> that has the value.</param>
/// <param name="Source">The tracker the settings name.</param>
internal sealed record RefusedSettingData(string Name, string Value, string Source = "AzureBoards");
