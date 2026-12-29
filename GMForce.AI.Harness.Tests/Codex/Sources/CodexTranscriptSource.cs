using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Codex.Sources;

/// <summary>Lines in the form Codex 0.167 prints them.</summary>
internal static class CodexTranscriptSource
{
    private const string Started = """{"type":"thread.started","thread_id":"a-thread"}""";

    private const string Completed =
        """{"type":"turn.completed","usage":{"input_tokens":1000000,"cached_input_tokens":500000,"output_tokens":100000,"reasoning_output_tokens":10}}""";

    private const string Clear = """{\"what\":\"Clear.\",\"why\":\"\",\"suggestion\":\"\"}""";

    private const string QuotaExceeded = """{"type":"turn.failed","error":{"message":"Quota exceeded."}}""";

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("answer with its price", new CodexTranscriptData("Answer Clear. 10.5", Started, Says(Clear), Completed));
            yield return Row("last text is the answer", new CodexTranscriptData("Answer Clear. 10.5", Says("I look at it."), Says(Clear), Completed));
            yield return Row("answer after a refusal that passed",
                new CodexTranscriptData("Answer Clear. 10.5", """{"type":"error","message":"Reconnecting"}""", Says(Clear), Completed) { IsRefused = true });
            yield return Row("answer with the key", new CodexTranscriptData($"Answer It is {LogContent.Mask}. 10.5",
                Says($$"""{\"what\":\"It is {{SettingsValues.Secret}}.\",\"why\":\"\",\"suggestion\":\"\"}"""), Completed));
            yield return Row("budget spent", new CodexTranscriptData("Spent unknown", Started, QuotaExceeded) { IsRefused = true });
            yield return Row("other error", new CodexTranscriptData("Failure Codex ended without an answer. Bad key",
                """{"type":"error","message":"Bad key"}""", """{"type":"turn.failed","error":{"message":"Bad key"}}"""));
            yield return Row("answer in plain words",
                new CodexTranscriptData("Failure Codex's answer does not have the requested form.", Says("It is ready."), Completed));
            yield return Row("answer without a value",
                new CodexTranscriptData("Failure Codex's answer does not have the requested form.", Says("""{\"what\":\"Clear.\"}"""), Completed));
            yield return Row("no answer", new CodexTranscriptData("Failure Codex ended without an answer. Killed", "Killed"));
        }
    }

    /// <param name="text">Escaped for JSON.</param>
    private static string Says(string text) => $$$"""{"type":"item.completed","item":{"id":"item_1","type":"agent_message","text":"{{{text}}}"}}""";

    private static TestCaseData Row(string name, CodexTranscriptData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
