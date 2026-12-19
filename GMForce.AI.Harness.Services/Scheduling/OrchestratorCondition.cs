namespace GMForce.AI.Harness.Services.Scheduling;

/// <summary>How the last look at the ticket source went, for the status page.</summary>
public class OrchestratorCondition
{
    public DateTimeOffset? LastPoll { get; private set; }

    public string? Problem { get; private set; }

    public void Succeed(DateTimeOffset now)
    {
        LastPoll = now;
        Problem = null;
    }

    public void Fail(string problem) => Problem = problem;
}
