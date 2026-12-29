using System.Text.Json;

namespace GMForce.AI.Harness.Claude;

/// <summary>What Claude says or does in one message.</summary>
public class AssistantMessage(JsonElement message)
{
    private const string SkillTool = "Skill";

    /// <summary>What Claude is doing, when the message tells.</summary>
    public string? Activity() => Blocks().Select(Describe).LastOrDefault(activity => activity is not null);

    public IEnumerable<string> LoadedSkills() => Blocks()
        .Where(block => Text(block, "type") == "tool_use" && Text(block, "name") == SkillTool && block.TryGetProperty("input", out _))
        .Select(block => Text(block.GetProperty("input"), "skill"))
        .OfType<string>();

    private static string? Describe(JsonElement block) => Text(block, "type") switch
    {
        "tool_use" => $"Uses {Text(block, "name")}",
        "text" => Text(block, "text")?.Split('\n')[0],
        _ => null
    };

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private IEnumerable<JsonElement> Blocks() =>
        message.TryGetProperty("message", out var body) && body.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array
            ? content.EnumerateArray()
            : [];
}
