using System.Text.Json;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>Reads the messages an agent's program prints, each of them as one line of JSON.</summary>
public static class AgentMessage
{
    /// <summary>Returns null for a line that is no message, such as an error of the shell.</summary>
    public static JsonElement? Parse(string line)
    {
        try
        {
            var element = JsonElement.Parse(line);
            return element.ValueKind == JsonValueKind.Object ? element : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Returns null when there is no such property.</summary>
    public static JsonElement? Find(this JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) ? value : null;

    public static string? TextOf(this JsonElement element, string name) =>
        element.Find(name) is { ValueKind: JsonValueKind.String } value ? value.GetString() : null;

    public static long NumberOf(this JsonElement element, string name) =>
        element.Find(name) is { ValueKind: JsonValueKind.Number } value ? value.GetInt64() : 0;

    /// <summary>Returns nothing when there is no such list.</summary>
    public static IEnumerable<JsonElement> ItemsOf(this JsonElement element, string name) =>
        element.Find(name) is { ValueKind: JsonValueKind.Array } value ? value.EnumerateArray() : [];
}
