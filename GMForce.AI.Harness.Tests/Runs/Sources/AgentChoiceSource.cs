using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Runs.Sources;

/// <summary>What an estimate can propose, against the example settings: there <c>sonnet</c> comes first for the work.</summary>
internal static class AgentChoiceSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("the proposed agent works", new AgentChoiceData("haiku", For("Coding", "haiku")));
            yield return Row("spelling does not matter", new AgentChoiceData("opus", For("coding", "Opus")));
            yield return Row("an unknown agent never works", new AgentChoiceData("sonnet", For("Coding", "gpt")));
            yield return Row("a missing proposal means the first agent", new AgentChoiceData("sonnet"));
            yield return Row("a proposal for another stage is ignored", new AgentChoiceData("sonnet", For("Deployment", "opus")));
            yield return Row("the first proposal counts", new AgentChoiceData("haiku", For("Coding", "haiku"), For("Coding", "fable")));
        }
    }

    private static AgentChoice For(string stage, string agent) => new(stage, agent, "Good enough.");

    private static TestCaseData Row(string name, AgentChoiceData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
