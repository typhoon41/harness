using FakeItEasy.Configuration;
using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class FakedClaude
{
    /// <summary>Finds every ticket ready and finishes every work, until a test tells it otherwise.</summary>
    public static IClaudeClient Willing()
    {
        var result = A.Fake<IClaudeClient>();
        _ = result.Asked<ReadinessVerdict>().Returns(ClaudeOutcomes.Ready);
        _ = result.Asked<ImplementationReport>().Returns(ClaudeOutcomes.Finished);
        return result;
    }

    public static IReturnValueArgumentValidationConfiguration<Task<ClaudeOutcome>> Asked<TAnswer>(this IClaudeClient claude) =>
        A.CallTo(() => claude.Run(A<ClaudeRequest>.That.Matches(request => request.Answer == typeof(TAnswer)), A<CancellationToken>._));

    public static void AnswerOnce<TAnswer>(this IClaudeClient claude, ClaudeOutcome outcome) =>
        _ = claude.Asked<TAnswer>().Returns(outcome).Once();

    public static ClaudeRequest[] Requests(this IClaudeClient claude) =>
        [.. claude.CallsTo(nameof(IClaudeClient.Run)).SelectMany(call => call.Arguments.OfType<ClaudeRequest>())];

    public static ClaudeRequest[] Implementations(this IClaudeClient claude) =>
        [.. claude.Requests().Where(request => request.Answer == typeof(ImplementationReport))];
}
