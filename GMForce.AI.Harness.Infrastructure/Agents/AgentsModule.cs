using Autofac;
using Autofac.Core;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Services.Pickup;
using GMForce.AI.Harness.Services.Runs.Stages;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Services.Usage;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>Registers what <c>agents.json</c> says. The settings of a provider nobody uses are not even read, so they may stay empty.</summary>
public class AgentsModule : Module
{
    private static readonly KnownStages Stages =
        new([EstimationStage.StageName], [CodingStage.StageName, ReviewStage.StageName], [TicketChooser.StageName]);

    private readonly ProcessSettings _settings;
    private readonly IModule[] _clients;

    public AgentsModule(SettingsReader settings, params IReadOnlyList<IAgentProvider> providers)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.RefuseMoved($"{HarnessSettings.Section}:Models", "Agents and Stages in agents.json");
        _settings = settings.Read(new ProcessSettingsValidator([.. providers.Select(provider => provider.Name)], Stages));
        _clients = [.. providers.Where(provider => _settings.Uses(provider.Name)).Select(provider => provider.Connect(settings))];
    }

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        _ = builder.Register(context => new LogContent(context.Resolve<IEnumerable<AgentSecret>>().Select(secret => secret.Value))).SingleInstance();
        builder.SingleSelfRegistration<AgentCatalogue>();
        builder.SingleSelfRegistration<HumanCatalogue>();
        builder.SingleSelfRegistration<SessionLog>();
        builder.SingleSelfRegistration<AgentSessions>();
        builder.SingleSelfRegistration<PluginSetup>();
        builder.SingleInterfaceRegistration<AgentActivity>();
        builder.DefaultInterfaceRegistration<UsageGate>();
        builder.RegisterSelfLifetimeScope<AgentClients>();
        builder.RegisterSelfLifetimeScope<PatientAgent>();
        foreach (var client in _clients)
        {
            _ = builder.RegisterModule(client);
        }
    }
}
