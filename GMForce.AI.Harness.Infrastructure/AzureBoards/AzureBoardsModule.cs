using Autofac;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

/// <summary>Everything about this ticket source. Another source brings its own module, and the host registers that one instead.</summary>
public class AzureBoardsModule(SettingsReader settings) : Module
{
    private readonly AzureBoardsSettings _settings = settings.Read(AzureBoardsSettings.Section, new AzureBoardsSettingsValidator());

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        builder.RegisterSelfLifetimeScope<AzureBoardsClient>();
        builder.RegisterSelfLifetimeScope<WorkItemComments>();
        builder.DefaultInterfaceRegistration<AzureBoardsTicketSource>();
    }
}
