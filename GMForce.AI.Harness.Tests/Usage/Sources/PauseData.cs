using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Usage.Sources;

/// <param name="ResetsAfter">Minutes until the reset Claude reported, or null when it reported none.</param>
/// <param name="ExpectedMinutes">How long the new pause lasts.</param>
internal sealed record PauseData(UsagePause Before, double? ResetsAfter, double ExpectedMinutes, int ExpectedAttempts)
{
    public DateTimeOffset? ResetsAt() => ResetsAfter is { } minutes ? PauseSource.Now.AddMinutes(minutes) : null;

    public UsagePause Expected() => new(PauseSource.Now.AddMinutes(ExpectedMinutes), ExpectedAttempts);
}
