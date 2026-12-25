using Autofac;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Jira;

public class JiraModule(SettingsReader settings) : Module
{
    private readonly JiraSettings _settings = settings.Read(JiraSettings.Section, new JiraSettingsValidator());

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        builder.RegisterSelfLifetimeScope<JiraClient>();
        builder.RegisterSelfLifetimeScope<IssueComments>();
        builder.DefaultInterfaceRegistration<JiraTicketSource>();
    }
}
