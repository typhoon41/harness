namespace GMForce.AI.Harness.Tests.Settings.Sources;

/// <param name="Name">The setting that has the value.</param>
/// <param name="Source">The tracker the settings name.</param>
internal sealed record RefusedSettingData(string Name, string Value, string Source = "AzureBoards")
{
    /// <summary>What the message names: the setting, or the section or list it belongs to.</summary>
    public string Refused { get; init; } = Name;
}
