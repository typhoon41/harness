using System.Text.Json;
using System.Text.RegularExpressions;
using GMForce.AI.Harness.Infrastructure.Agents;

namespace GMForce.AI.Harness.Codex;

/// <summary>Something Codex says or does.</summary>
public partial class CodexItem(JsonElement item)
{
    /// <summary>What Codex says. Its last text is the answer.</summary>
    public string? Text => item.TextOf("type") == "agent_message" ? item.TextOf("text") : null;

    /// <summary>What Codex is doing, when the item tells.</summary>
    public string? Activity() => Command is null ? FirstLine() : "Uses a command";

    /// <summary>Codex loads a rule by reading its file, unlike Claude, which has a tool for it.</summary>
    public IEnumerable<string> LoadedSkills() => SkillFile().Matches(Command ?? "").Select(NameOf);

    private string? Command => item.TextOf("command");

    // The answer is JSON and says nothing to people.
    private string? FirstLine() => Text is { } text and not ['{', ..] ? text.Split('\n')[0] : null;

    private static string NameOf(Match file) => file.Groups["plugin"] is { Success: true } plugin
        ? $"{plugin.Value}:{file.Groups["skill"].Value}"
        : file.Groups["skill"].Value;

    [GeneratedRegex("""(?:plugins/cache/[^/\s]+/(?<plugin>[^/\s]+)/[^/\s]+/)?skills/(?<skill>[^/\s]+)/SKILL\.md""")]
    private static partial Regex SkillFile();
}
