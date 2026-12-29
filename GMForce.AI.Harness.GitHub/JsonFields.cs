using System.Text.Json;

namespace GMForce.AI.Harness.GitHub;

internal static class JsonFields
{
    /// <summary>Empty for a field that is missing or null, because GitHub uses both for the same.</summary>
    public static string Text(this JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null ? value.ToString().Trim() : "";
}
