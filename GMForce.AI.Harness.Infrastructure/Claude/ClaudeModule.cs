using Autofac;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Claude;

public class ClaudeModule(SettingsReader settings) : Module
{
    private readonly ClaudeCredential _credential = settings.Read(ClaudeCredential.Section, new ClaudeCredentialValidator());

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_credential);
        builder.SingleSelfRegistration<ClaudeCommandLine>();
        builder.SingleInterfaceRegistration<RunActivity>();
        builder.DefaultInterfaceRegistration<ClaudeClient>();
        builder.DefaultInterfaceRegistration<ClaudePluginCheck>();
    }
}
