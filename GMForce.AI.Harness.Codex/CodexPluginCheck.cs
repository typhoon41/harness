using System.Text.Json;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Processes;

namespace GMForce.AI.Harness.Codex;

/// <summary>Installs and updates the required plugins for both users Codex runs as.</summary>
public class CodexPluginCheck(PluginSetup setup, CodexCommandLine commandLine, ProcessSettings settings, WorkplaceSettings workplace) : IStartupCheck
{
    public async Task Verify(CancellationToken cancellationToken)
    {
        await Verify(workplace.Agent(), cancellationToken);
        await Verify(workplace.Reader(), cancellationToken);
    }

    private async Task Verify(Account account, CancellationToken cancellationToken)
    {
        foreach (var marketplace in settings.Marketplaces)
        {
            await setup.Attempt(Command(account, "marketplace", "add", marketplace), cancellationToken);
        }

        await setup.Attempt(Command(account, "marketplace", "upgrade"), cancellationToken);
        foreach (var plugin in settings.Plugins)
        {
            await setup.Attempt(Command(account, "add", plugin, "--json"), cancellationToken);
        }

        await setup.Require(CodexProvider.ProviderName, Command(account, "list", "--json"), ReadEnabled, cancellationToken);
    }

    private AgentCommand Command(Account account, params IReadOnlyList<string> arguments) => commandLine.Maintenance(account, ["plugin", .. arguments]);

    private static IEnumerable<string> ReadEnabled(string list) =>
        AgentMessage.Parse(list)?.ItemsOf("installed")
            .Where(plugin => plugin.Find("enabled") is { ValueKind: JsonValueKind.True })
            .Select(plugin => plugin.TextOf("pluginId"))
            .OfType<string>() ?? [];
}
