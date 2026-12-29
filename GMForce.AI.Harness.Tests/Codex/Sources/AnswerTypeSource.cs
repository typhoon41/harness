using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Codex.Sources;

/// <summary>Every form in which the harness asks an agent for an answer.</summary>
internal static class AnswerTypeSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row<PickupReport>();
            yield return Row<Estimate>();
            yield return Row<ImplementationReport>();
            yield return Row<ReviewReport>();
            yield return Row<TestReport>();
        }
    }

    private static TestCaseData Row<TAnswer>() => new TestCaseData(typeof(TAnswer)).SetArgDisplayNames(typeof(TAnswer).Name);
}
