using Autofac;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Git;

public class WorkspaceModule(SettingsReader settings) : Module
{
    private readonly WorkplaceSettings _settings = settings.Read(WorkplaceSettings.Section, new WorkplaceSettingsValidator());

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        builder.SingleSelfRegistration<AgentStartInfo>();
        builder.SingleSelfRegistration<CommandLog>();
        builder.SingleSelfRegistration<AgentProcesses>();
        builder.SingleSelfRegistration<MirrorGit>();
        builder.SingleSelfRegistration<MirrorRepository>();
        builder.SingleSelfRegistration<AgentGit>();
        builder.SingleSelfRegistration<AgentRepository>();
        builder.SingleSelfRegistration<WorktreeHistory>();
        builder.DefaultInterfaceRegistration<GitWorkspace>();
    }
}
