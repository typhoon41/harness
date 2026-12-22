using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Usage.Sources;

internal static class PauseSource
{
    public static DateTimeOffset Now => new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("known reset", new PauseData(UsagePause.None, 60, 60.5, 0));
            yield return Row("known reset ends guessing", new PauseData(Pause(-1, 3), 60, 60.5, 0));
            yield return Row("later reset replaces earlier one", new PauseData(Pause(10, 0), 60, 60.5, 0));
            yield return Row("earlier reset keeps later one", new PauseData(Pause(90, 0), 60, 90, 0));
            yield return Row("first guess", new PauseData(UsagePause.None, null, 15, 1));
            yield return Row("second guess doubles", new PauseData(Pause(-1, 1), null, 30, 2));
            yield return Row("guess has a limit", new PauseData(Pause(-1, 5), null, 60, 6));
            yield return Row("reset in the past is a guess", new PauseData(UsagePause.None, -5, 15, 1));
            yield return Row("parallel reports are one pause", new PauseData(Pause(15, 1), null, 15, 1));
        }
    }

    private static UsagePause Pause(double minutes, int attempts) => new(Now.AddMinutes(minutes), attempts);

    private static TestCaseData Row(string name, PauseData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
