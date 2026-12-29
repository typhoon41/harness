using Autofac;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Claude;

public class ClaudeModule : Module
{
    private readonly ClaudeCredential _credential;

    public ClaudeModule(SettingsReader settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.RefuseMoved($"{ClaudeCredential.Section}:Marketplaces", "Marketplaces in agents.json");
        settings.RefuseMoved($"{ClaudeCredential.Section}:RequiredPlugins", "Plugins in agents.json");
        settings.RefuseMoved($"{ClaudeCredential.Section}:ReadinessTools", "Stages:Estimation:Tools in agents.json");
        settings.RefuseMoved($"{ClaudeCredential.Section}:ImplementationTools", "Stages:Coding:Tools in agents.json");
        _credential = settings.Read(ClaudeCredential.Section, new ClaudeCredentialValidator());
    }

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_credential);
        _ = builder.RegisterInstance(new LogContent(_credential.OAuthToken));
        builder.SingleSelfRegistration<SessionLog>();
        builder.SingleSelfRegistration<ClaudeCommandLine>();
        builder.DefaultInterfaceRegistration<ClaudeClient>();
        builder.DefaultInterfaceRegistration<ClaudePluginCheck>();
    }
}
