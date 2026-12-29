using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record TestReport(
    [property: Description("Your verdict in two or three sentences.")] string Summary,
    [property: Description("Every case you really tried, each with what you saw. Empty when you could try nothing.")] IReadOnlyList<string> Tried,
    [property: Description("Everything that does not work as the ticket wants. Empty when all of it does.")] IReadOnlyList<TestFailure> Failures,
    [property: Description("Why a person has to decide or test. Empty when nobody is needed.")] string HumanReason,
    [property: Description("Another agent for a stage, only when the one chosen so far does not fit. Usually empty.")]
    IReadOnlyList<AgentChoice> Choices)
{
    private const string NothingTried = "The agent could try nothing, so nobody knows whether the change works.";

    /// <summary>Returns null when the agents can go on alone. An agent that tried nothing has proved nothing.</summary>
    public string? WhyPerson()
    {
        if (!string.IsNullOrWhiteSpace(HumanReason))
        {
            return HumanReason;
        }

        return Tried.Count == 0 && Failures.Count == 0 ? $"{NothingTried} {Summary}" : null;
    }

    public string Verdict() => Failures.Count > 0 ? $"{Failures.Count} of the ticket's demands are not met" : "the change works";
}
