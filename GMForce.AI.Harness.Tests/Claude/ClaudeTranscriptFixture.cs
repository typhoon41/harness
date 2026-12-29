using System.Globalization;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Claude;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Claude.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Claude;

internal sealed class ClaudeTranscriptFixture
{
    [TestCaseSource(typeof(TranscriptSource), nameof(TranscriptSource.Cases))]
    public void ReadOutcome(TranscriptData data)
    {
        var transcript = new ClaudeTranscript(new AnswerSchema(typeof(ReadinessVerdict)));
        _ = data.Lines.Select(transcript.Add).ToArray();

        var outcome = Describe(transcript.Outcome());

        outcome.ShouldEqual(data.Expected);
    }

    [Test]
    public void TellWhatClaudeIsDoing()
    {
        var transcript = new ClaudeTranscript(new AnswerSchema(typeof(ReadinessVerdict)));

        var activity = transcript.Add(
            """{"type":"assistant","message":{"content":[{"type":"text","text":"First line\nSecond"},{"type":"tool_use","name":"Bash","input":{}}]}}""");

        activity.ShouldEqual("Uses Bash");
    }

    [Test]
    public void DescribeEveryAnswerField()
    {
        var schema = new AnswerSchema(typeof(ReadinessVerdict)).Text();

        Assert.That(schema, Does.Contain("\"required\":[\"ready\",\"summary\",\"missing\"]")
            .And.Contain("\"additionalProperties\":false").And.Contain("Every missing detail."));
    }

    private static string Describe(AgentOutcome outcome)
    {
        if (outcome is AgentAnswer answer)
        {
            return string.Create(CultureInfo.InvariantCulture, $"Answer {((ReadinessVerdict)answer.Content).Summary} {answer.SessionCost}");
        }
        return outcome is UsageSpent spent
            ? $"Spent {spent.ResetsAt?.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture) ?? "unknown"}"
            : $"Failure {(outcome is AgentFailure failure ? failure.Reason : "")}";
    }
}
