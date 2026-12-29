namespace GMForce.AI.Harness.Tests.Codex.Sources;

internal static class CodexSkillSource
{
    /// <summary>A session that reads one rule of a plugin twice, one of the repository, and a file that is no rule.</summary>
    public static IEnumerable<string> Lines =>
    [
        Runs("cat /home/reader/.codex/plugins/cache/toolkit/conventions/2.4.1/skills/dotnet/SKILL.md"),
        Runs("sed -n 1,80p .claude/skills/csharp/SKILL.md && git log --oneline"),
        Runs("cat README.md"),
        Runs("cat ~/.codex/plugins/cache/toolkit/conventions/2.4.1/skills/dotnet/SKILL.md")
    ];

    private static string Runs(string command) =>
        $$$"""{"type":"item.started","item":{"id":"item_1","type":"command_execution","command":"/bin/bash -lc '{{{command}}}'"}}""";
}
