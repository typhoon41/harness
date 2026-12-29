using FakeItEasy.Configuration;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class FakedAgent
{
    /// <summary>Finds every ticket ready and finishes every work, until a test tells it otherwise.</summary>
    public static IAgentClient Willing()
    {
        var result = A.Fake<IAgentClient>();
        _ = result.Asked<ReadinessVerdict>().Returns(AgentOutcomes.Ready);
        _ = result.Asked<ImplementationReport>().Returns(AgentOutcomes.Finished);
        return result;
    }

    public static IReturnValueArgumentValidationConfiguration<Task<AgentOutcome>> Asked<TAnswer>(this IAgentClient agent) =>
        A.CallTo(() => agent.Run(A<AgentRequest>.That.Matches(request => request.Answer == typeof(TAnswer)), A<CancellationToken>._));

    public static void AnswerOnce<TAnswer>(this IAgentClient agent, AgentOutcome outcome) =>
        _ = agent.Asked<TAnswer>().Returns(outcome).Once();

    public static AgentRequest[] Requests(this IAgentClient agent) =>
        [.. agent.CallsTo(nameof(IAgentClient.Run)).SelectMany(call => call.Arguments.OfType<AgentRequest>())];

    public static AgentRequest[] Implementations(this IAgentClient agent) =>
        [.. agent.Requests().Where(request => request.Answer == typeof(ImplementationReport))];
}
