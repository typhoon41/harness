using FakeItEasy.Configuration;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Agents;

namespace GMForce.AI.Harness.Tests.Host;

internal static class FakedAgent
{
    /// <summary>The provider of every agent the stages of the example file name.</summary>
    private const string Provider = "Claude";

    /// <summary>All providers the example file mentions, without their real clients.</summary>
    public static IAgentProvider[] Providers => [ProviderCalled(Provider), ProviderCalled("Codex")];

    /// <summary>
    /// Takes the first ticket it may choose, finds every ticket ready, finishes every work, accepts every change and finds it working,
    /// until a test tells it otherwise.
    /// </summary>
    public static IAgentClient Willing()
    {
        var result = A.Fake<IAgentClient>();
        _ = A.CallTo(() => result.Provider).Returns(Provider);
        _ = result.Asked<PickupReport>().ReturnsLazily((AgentRequest request, CancellationToken _) => PickupReports.TakingFirstOf(request));
        _ = result.Asked<Estimate>().Returns(AgentOutcomes.Ready);
        _ = result.Asked<ImplementationReport>().Returns(AgentOutcomes.Finished);
        _ = result.Asked<ReviewReport>().Returns(ReviewReports.Accepting);
        _ = result.Asked<TestReport>().Returns(TestReports.Passing);
        return result;
    }

    public static IReturnValueArgumentValidationConfiguration<Task<AgentOutcome>> Asked<TAnswer>(this IAgentClient agent) =>
        A.CallTo(() => agent.Run(A<AgentRequest>.That.Matches(request => request.Answer == typeof(TAnswer)), A<CancellationToken>._));

    public static void AnswerOnce<TAnswer>(this IAgentClient agent, AgentOutcome outcome) =>
        _ = agent.Asked<TAnswer>().Returns(outcome).Once();

    public static AgentRequest[] Requests(this IAgentClient agent) =>
        [.. agent.CallsTo(nameof(IAgentClient.Run)).SelectMany(call => call.Arguments.OfType<AgentRequest>())];

    public static AgentRequest[] Pickups(this IAgentClient agent) =>
        [.. agent.Requests().Where(request => request.Answer == typeof(PickupReport))];

    public static AgentRequest[] Implementations(this IAgentClient agent) =>
        [.. agent.Requests().Where(request => request.Answer == typeof(ImplementationReport))];

    public static AgentRequest[] Reviews(this IAgentClient agent) =>
        [.. agent.Requests().Where(request => request.Answer == typeof(ReviewReport))];

    public static AgentRequest[] Tests(this IAgentClient agent) =>
        [.. agent.Requests().Where(request => request.Answer == typeof(TestReport))];

    private static IAgentProvider ProviderCalled(string name)
    {
        var result = A.Fake<IAgentProvider>();
        _ = A.CallTo(() => result.Name).Returns(name);
        return result;
    }
}
