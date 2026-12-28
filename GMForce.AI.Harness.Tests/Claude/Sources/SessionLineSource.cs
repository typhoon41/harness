namespace GMForce.AI.Harness.Tests.Claude.Sources;

/// <summary>Lines in the form Claude Code 2.1 prints them.</summary>
internal static class SessionLineSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("text and tool call", new SessionLineData(
                """{"type":"assistant","message":{"content":[{"type":"text","text":"I build it.\nThen I test."},{"type":"tool_use","name":"Bash","input":{"command":"dotnet build"}}]}}""",
                "[Text 1/1] I build it.\nThen I test.", """[ToolCall 1/1] Bash {"command":"dotnet build"}"""));
            yield return Row("thinking", new SessionLineData(
                """{"type":"assistant","message":{"content":[{"type":"thinking","thinking":"Which file?"}]}}""", "[Thinking 1/1] Which file?"));
            yield return Row("tool result", new SessionLineData(
                """{"type":"user","message":{"content":[{"type":"tool_result","content":"Build succeeded."}]}}""", "[ToolResult 1/1] Build succeeded."));
            yield return Row("tool result in blocks", new SessionLineData(
                """{"type":"user","message":{"content":[{"type":"tool_result","content":[{"type":"text","text":"One"},{"type":"text","text":"Two"}]}]}}""",
                "[ToolResult 1/1] One\nTwo"));
            yield return Row("tool result with a picture", new SessionLineData(
                """{"type":"user","message":{"content":[{"type":"tool_result","content":[{"type":"image"}]}]}}""", """[ToolResult 1/1] [{"type":"image"}]"""));
            yield return Row("refused tool", new SessionLineData(
                """{"type":"user","message":{"content":[{"type":"tool_result","is_error":true,"content":"Not allowed"}]}}""", "[ToolError 1/1] Not allowed"));
            yield return Row("unknown block", new SessionLineData(
                """{"type":"assistant","message":{"content":[{"type":"new_block","value":1}]}}""", """[new_block 1/1] {"type":"new_block","value":1}"""));
            yield return Row("result with cost", new SessionLineData(
                """{"type":"result","total_cost_usd":0.25}""", """[result 1/1] {"type":"result","total_cost_usd":0.25}"""));
            yield return Row("message in plain words", new SessionLineData(
                """{"type":"user","message":{"content":"Go on"}}""", """[user 1/1] {"type":"user","message":{"content":"Go on"}}"""));
            yield return Row("no message", new SessionLineData("Killed", "[Output 1/1] Killed"));
            yield return Row("secret", new SessionLineData(
                """{"type":"user","message":{"content":[{"type":"tool_result","content":"TOKEN=a-secret-value;"}]}}""", "[ToolResult 1/1] TOKEN=***;"));
        }
    }

    private static TestCaseData Row(string name, SessionLineData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
