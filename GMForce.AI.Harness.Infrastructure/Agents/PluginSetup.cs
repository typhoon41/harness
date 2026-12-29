using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Processes;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>Installs plugins with the program of a provider. Without their rules no agent may start.</summary>
public partial class PluginSetup(AgentProcesses processes, ProcessSettings settings, ILogger<PluginSetup> logger)
{
    /// <remarks>A marketplace that cannot be reached is no problem as long as the plugin is already installed, so a failure is only logged.</remarks>
    public async Task Attempt(AgentCommand command, CancellationToken cancellationToken)
    {
        var outcome = await processes.Capture(command, cancellationToken);
        if (!outcome.Succeeded)
        {
            LogFailedAttempt(string.Join(" ", command.Words), outcome.Output.Trim());
        }
    }

    /// <param name="list">Prints the installed plugins.</param>
    /// <param name="read">Finds the names of the enabled ones in it.</param>
    public async Task Require(string provider, AgentCommand list, Func<string, IEnumerable<string>> read, CancellationToken cancellationToken)
    {
        var outcome = await processes.Capture(list, cancellationToken);
        if (!outcome.Succeeded)
        {
            throw new InvalidOperationException($"{provider} could not list its plugins: {outcome.Output}");
        }

        string[] enabled = [.. read(outcome.Output)];
        if (settings.Plugins.Except(enabled).ToArray() is { Length: > 0 } missing)
        {
            throw new InvalidOperationException($"These plugins are required but not available to {provider}: {string.Join(", ", missing)}.");
        }

        LogReady(provider, string.Join(", ", enabled));
    }

    [LoggerMessage(LogLevel.Information, "Plugins ready for {Provider}: {Plugins}")]
    private partial void LogReady(string provider, string plugins);

    [LoggerMessage(LogLevel.Warning, "'{Command}' failed: {Output}")]
    private partial void LogFailedAttempt(string command, string output);
}
