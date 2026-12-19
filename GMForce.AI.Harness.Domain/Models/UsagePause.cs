namespace GMForce.AI.Harness.Domain.Models;

/// <summary>The time until which no Claude run may start, because the usage allowance is spent.</summary>
/// <param name="Attempts">Pauses in a row that had to guess the reset time.</param>
public record UsagePause(DateTimeOffset? ResumesAt, int Attempts)
{
    // A run that starts in the very second of the reset can still be refused.
    private static readonly TimeSpan Margin = TimeSpan.FromSeconds(30);

    public static UsagePause None { get; } = new(null, 0);

    public bool IsActive(DateTimeOffset now) => ResumesAt > now;

    public UsagePause Begin(DateTimeOffset? resetsAt, DateTimeOffset now, RetryInterval interval)
    {
        if (resetsAt > now)
        {
            return IsActive(now) && ResumesAt >= resetsAt + Margin ? this : new UsagePause(resetsAt + Margin, 0);
        }

        // Parallel runs report the same spent allowance, which is one pause and not several attempts.
        return IsActive(now) ? this : new UsagePause(now + interval.After(Attempts), Attempts + 1);
    }
}
