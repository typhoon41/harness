using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Claude.Sources;

/// <summary>Lines in the form Claude Code 2.1 prints them.</summary>
internal static class TranscriptSource
{
    private const string Rejected =
        """{"type":"rate_limit_event","rate_limit_info":{"status":"rejected","resetsAt":1893499200,"rateLimitType":"five_hour"}}""";

    private const string Warning =
        """{"type":"rate_limit_event","rate_limit_info":{"status":"allowed_warning","resetsAt":1893499200}}""";

    private const string LimitReached =
        """{"type":"result","subtype":"success","is_error":true,"api_error":"usage_limit_reached","api_error_status":429,"result":"Limit reached"}""";

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("answer", new TranscriptData("Answer Clear. 0.25",
                """{"type":"system","subtype":"init"}""",
                """{"type":"result","subtype":"success","is_error":false,"total_cost_usd":0.25,"structured_output":{"what":"Clear.","why":"","suggestion":""}}"""));
            yield return Row("answer with the token", new TranscriptData($"Answer It is {LogContent.Mask}. 0",
                $$$"""{"type":"result","is_error":false,"structured_output":{"what":"It is {{{SettingsValues.Secret}}}.","why":"","suggestion":""}}"""));
            yield return Row("limit with reset", new TranscriptData("Spent 2030-01-01T12:00:00Z", Rejected, LimitReached));
            yield return Row("limit without reset", new TranscriptData("Spent unknown", LimitReached));
            yield return Row("warning is no reset", new TranscriptData("Spent unknown", Warning, LimitReached));
            yield return Row("overloaded service", new TranscriptData("Spent unknown",
                """{"type":"result","is_error":true,"api_error_status":529,"result":"Overloaded"}"""));
            yield return Row("other error", new TranscriptData("Failure Claude reported an error: Not logged in",
                """{"type":"result","is_error":true,"api_error":"no_credential","result":"Not logged in"}"""));
            yield return Row("answer without text", new TranscriptData("Failure Claude's answer does not have the requested form (success).",
                """{"type":"result","subtype":"success","is_error":false,"structured_output":{"what":"Clear."}}"""));
            yield return Row("answer in plain words", new TranscriptData("Failure Claude's answer does not have the requested form (success).",
                """{"type":"result","subtype":"success","is_error":false,"result":"It is ready."}"""));
            yield return Row("no answer", new TranscriptData("Failure Claude ended without an answer. Killed", "Killed"));
        }
    }

    private static TestCaseData Row(string name, TranscriptData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
