using GMForce.AI.Harness.Infrastructure.Processes;

namespace GMForce.AI.Harness.Infrastructure.Git;

/// <summary>Runs git as the agent. It never sees a token.</summary>
public class AgentGit(AgentProcesses processes)
{
    public async Task<string> Run(Guid runId, string folder, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        var outcome = await Try(runId, folder, arguments, cancellationToken);
        return outcome.Succeeded
            ? outcome.Output
            : throw new InvalidOperationException($"git {arguments[0]} ended with {outcome.ExitCode}: {outcome.Output}");
    }

    public Task<ProcessOutcome> Try(Guid runId, string folder, IReadOnlyList<string> arguments, CancellationToken cancellationToken) =>
        processes.Capture(Command(runId, folder, arguments), cancellationToken);

    /// <summary>For output that is no text.</summary>
    public async Task Copy(Guid runId, string folder, IReadOnlyList<string> arguments, Stream destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        var exitCode = await processes.Copy(Command(runId, folder, arguments), destination, cancellationToken);
        if (exitCode != 0)
        {
            throw new InvalidOperationException($"git {arguments[0]} ended with {exitCode}.");
        }
    }

    private static AgentCommand Command(Guid runId, string folder, IReadOnlyList<string> arguments) => new(runId, folder, ["git", .. arguments]);
}
