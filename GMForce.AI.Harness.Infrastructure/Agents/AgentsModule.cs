using Autofac;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Services.Pickup;
using GMForce.AI.Harness.Services.Runs.Stages;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Services.Usage;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>Registers what <c>agents.json</c> says. The clients of the providers come from modules of their own.</summary>
public class AgentsModule : Module
{
    private static readonly KnownStages Stages =
        new([EstimationStage.StageName], [CodingStage.StageName, ReviewStage.StageName], [TicketChooser.StageName]);

    private readonly ProcessSettings _settings;

    /// <param name="providers">The names of the providers whose modules are registered.</param>
    public AgentsModule(SettingsReader settings, params IReadOnlyList<string> providers)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.RefuseMoved($"{HarnessSettings.Section}:Models", "Agents and Stages in agents.json");
        _settings = settings.Read(new ProcessSettingsValidator(providers, Stages));
    }

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        builder.SingleSelfRegistration<AgentCatalogue>();
        builder.SingleSelfRegistration<HumanCatalogue>();
        builder.SingleInterfaceRegistration<AgentActivity>();
        builder.DefaultInterfaceRegistration<UsageGate>();
        builder.RegisterSelfLifetimeScope<AgentClients>();
        builder.RegisterSelfLifetimeScope<PatientAgent>();
    }
}
