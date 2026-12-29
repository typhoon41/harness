using GMForce.AI.Harness.Infrastructure.Logging;

namespace GMForce.AI.Harness.Tests.Codex.Sources;

/// <summary>Lines in the form Codex 0.167 prints them.</summary>
internal static class CodexLineSource
{
    private const string Usage = """{"type":"turn.completed","usage":{"input_tokens":10}}""";
    private const string Search = """{"type":"item.completed","item":{"type":"web_search","query":"yarp"}}""";

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("text", new CodexLineData(
                """{"type":"item.completed","item":{"type":"agent_message","text":"I read it."}}""", SessionEntry.Text("I read it.")));
            yield return Row("thinking", new CodexLineData(
                """{"type":"item.completed","item":{"type":"reasoning","text":"Which file?"}}""", SessionEntry.Thinking("Which file?")));
            yield return Row("command", new CodexLineData(
                """{"type":"item.started","item":{"type":"command_execution","command":"git diff"}}""", SessionEntry.ToolCall("git diff")));
            yield return Row("command that worked", new CodexLineData(
                """{"type":"item.completed","item":{"type":"command_execution","aggregated_output":"+ one","exit_code":0}}""",
                SessionEntry.ToolResult("+ one", false)));
            yield return Row("command that failed", new CodexLineData(
                """{"type":"item.completed","item":{"type":"command_execution","aggregated_output":"Permission denied","exit_code":1}}""",
                SessionEntry.ToolResult("Permission denied", true)));
            yield return Row("other item", new CodexLineData(Search, new SessionEntry("item.completed", Search)));
            yield return Row("other event", new CodexLineData(Usage, new SessionEntry("turn.completed", Usage)));
            yield return Row("no event", new CodexLineData("Killed", SessionEntry.Output("Killed")));
        }
    }

    private static TestCaseData Row(string name, CodexLineData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
