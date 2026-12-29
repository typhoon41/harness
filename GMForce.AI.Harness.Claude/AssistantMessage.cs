using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Agents;

namespace GMForce.AI.Harness.Claude;

/// <summary>What Claude says or does in one message.</summary>
public class AssistantMessage(JsonElement message)
{
    private const string SkillTool = "Skill";

    /// <summary>What Claude is doing, when the message tells.</summary>
    public string? Activity() => Blocks().Select(Describe).LastOrDefault(activity => activity is not null);

    public IEnumerable<string> LoadedSkills() => Blocks()
        .Where(block => block.TextOf("type") == "tool_use" && block.TextOf("name") == SkillTool)
        .Select(block => block.Find("input")?.TextOf("skill"))
        .OfType<string>();

    private static string? Describe(JsonElement block) => block.TextOf("type") switch
    {
        "tool_use" => $"Uses {block.TextOf("name")}",
        "text" => block.TextOf("text")?.Split('\n')[0],
        _ => null
    };

    private IEnumerable<JsonElement> Blocks() => message.Find("message")?.ItemsOf("content") ?? [];
}
