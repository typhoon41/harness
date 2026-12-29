namespace GMForce.AI.Harness.Tests.Claude.Sources;

internal static class SkillSource
{
    /// <summary>A session that loads one skill twice, another one once, and also uses a tool that is no skill.</summary>
    public static IEnumerable<string> Lines =>
    [
        """{"type":"assistant","message":{"content":[{"type":"tool_use","name":"Skill","input":{"skill":"conventions:dotnet"}}]}}""",
        """{"type":"assistant","message":{"content":[{"type":"tool_use","name":"Read","input":{"skill":"no skill"}}]}}""",
        """{"type":"assistant","message":{"content":[{"type":"text","text":"Skill"},{"type":"tool_use","name":"Skill","input":{"skill":"conventions:testing"}}]}}""",
        """{"type":"assistant","message":{"content":[{"type":"tool_use","name":"Skill","input":{"skill":"conventions:dotnet"}}]}}"""
    ];
}
