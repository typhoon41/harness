namespace GMForce.AI.Harness.Domain.Models;

public record RetryInterval(TimeSpan First, TimeSpan Longest)
{
    public TimeSpan After(int attempts)
    {
        var next = First * Math.Pow(2, Math.Min(attempts, 16));
        return next < Longest ? next : Longest;
    }
}
