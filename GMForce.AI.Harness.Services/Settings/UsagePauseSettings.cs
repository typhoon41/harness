using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Settings;

public class UsagePauseSettings
{
    public TimeSpan FirstRetry { get; init; }
    public TimeSpan LongestRetry { get; init; }

    public RetryInterval Interval() => new(FirstRetry, LongestRetry);
}
