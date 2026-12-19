using System.Text.Json;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Services.Settings;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Claude;

/// <summary>Installs and updates the required plugins. Without their skills and hooks no ticket may be implemented.</summary>
public partial class ClaudePluginCheck(
    AgentProcesses processes,
    ClaudeCommandLine commandLine,
    HarnessSettings settings,
    WorkplaceSettings workplace,
    ILogger<ClaudePluginCheck> logger) : IStartupCheck
{
    public async Task Verify(CancellationToken cancellationToken)
    {
        foreach (var marketplace in settings.Claude.Marketplaces)
        {
            await Attempt(["plugin", "marketplace", "add", marketplace], cancellationToken);
        }
        foreach (var plugin in settings.Claude.RequiredPlugins)
        {
            await Attempt(["plugin", "install", plugin, "--scope", "user"], cancellationToken);
            await Attempt(["plugin", "update", plugin, "--scope", "user"], cancellationToken);
        }
        var enabled = await Enabled(cancellationToken);
        if (settings.Claude.RequiredPlugins.Where(plugin => !enabled.Contains(plugin)).ToArray() is { Length: > 0 } missing)
        {
            throw new InvalidOperationException($"These Claude plugins are required but not available: {string.Join(", ", missing)}.");
        }
        LogReady(string.Join(", ", enabled));
    }

    // A marketplace that cannot be reached is no problem as long as the plugin is already installed.
    private async Task Attempt(IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        var outcome = await processes.Capture(commandLine.Maintenance(workplace.AgentFolder, arguments), cancellationToken);
        if (!outcome.Succeeded)
        {
            LogFailedAttempt(string.Join(" ", arguments), outcome.Output.Trim());
        }
    }

    private async Task<IReadOnlyList<string>> Enabled(CancellationToken cancellationToken)
    {
        var outcome = await processes.Capture(commandLine.Maintenance(workplace.AgentFolder, "plugin", "list", "--json"), cancellationToken);
        return outcome.Succeeded
            ? [.. JsonSerializer.Deserialize<InstalledPlugin[]>(outcome.Output, JsonSerializerOptions.Web)?
                .Where(plugin => plugin.Enabled).Select(plugin => plugin.Id) ?? []]
            : throw new InvalidOperationException($"Claude Code could not list its plugins: {outcome.Output}");
    }

    [LoggerMessage(LogLevel.Information, "Claude plugins ready: {Plugins}")]
    private partial void LogReady(string plugins);

    [LoggerMessage(LogLevel.Warning, "'claude {Arguments}' failed: {Output}")]
    private partial void LogFailedAttempt(string arguments, string output);
}
