using System.Text.Json;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Processes;

namespace GMForce.AI.Harness.Claude;

/// <summary>Installs and updates the required plugins. Without their skills and hooks no ticket may be implemented.</summary>
public class ClaudePluginCheck(PluginSetup setup, ClaudeCommandLine commandLine, ProcessSettings settings, WorkplaceSettings workplace) : IStartupCheck
{
    public async Task Verify(CancellationToken cancellationToken)
    {
        foreach (var marketplace in settings.Marketplaces)
        {
            await setup.Attempt(Command("marketplace", "add", marketplace), cancellationToken);
        }

        foreach (var plugin in settings.Plugins)
        {
            await setup.Attempt(Command("install", plugin, "--scope", "user"), cancellationToken);
            await setup.Attempt(Command("update", plugin, "--scope", "user"), cancellationToken);
        }

        await setup.Require(ClaudeProvider.ProviderName, Command("list", "--json"), ReadEnabled, cancellationToken);
    }

    private AgentCommand Command(params IReadOnlyList<string> arguments) => commandLine.Maintenance(workplace.AgentFolder, ["plugin", .. arguments]);

    private static IEnumerable<string> ReadEnabled(string list) =>
        JsonSerializer.Deserialize<InstalledPlugin[]>(list, JsonSerializerOptions.Web)?.Where(plugin => plugin.Enabled).Select(plugin => plugin.Id) ?? [];
}
