namespace GMForce.AI.Harness.Infrastructure.Processes;

public record ProcessOutcome(int ExitCode, string Output)
{
    public bool Succeeded => ExitCode == 0;
}
