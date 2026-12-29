namespace GMForce.AI.Harness.Tests.Settings.Sources;

/// <param name="Refused">Every setting the message names, in alphabetical order. Empty when the harness starts.</param>
internal sealed record DeliverySettingsData(IReadOnlyDictionary<string, string?> Settings, params IReadOnlyList<string> Refused);
