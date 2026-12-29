namespace GMForce.AI.Harness.Tests.Codex.Sources;

internal static class CodexUserSource
{
    public const string Agent = "/home/agent";
    public const string Reader = "/home/reader";

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("reads only", new CodexUserData(Reader, "Read(./**)", "Bash(git diff *)"));
            yield return Row("edits files", new CodexUserData(Agent, "Read(./**)", "Edit(./**)"));
            yield return Row("writes files", new CodexUserData(Agent, "Write"));
            yield return Row("tool with a similar name", new CodexUserData(Reader, "EditorConfig"));
        }
    }

    private static TestCaseData Row(string name, CodexUserData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
