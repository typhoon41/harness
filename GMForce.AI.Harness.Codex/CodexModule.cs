using Autofac;
using GMForce.AI.Harness.Codex.Gateway;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Codex;

public class CodexModule : Module
{
    private readonly CodexSettings _settings;

    public CodexModule(SettingsReader settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _settings = settings.Read(CodexSettings.Section, new CodexSettingsValidator());
    }

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        _ = builder.RegisterInstance(new AgentSecret(_settings.ApiKey));
        builder.SingleSelfRegistration<GatewayPasses>();
        builder.SingleInterfaceRegistration<OpenAiGateway>();
        builder.SingleSelfRegistration<CodexThreads>();
        builder.SingleSelfRegistration<SchemaFiles>();
        builder.SingleSelfRegistration<CodexCommandLine>();
        builder.DefaultInterfaceRegistration<CodexClient>();
        builder.DefaultInterfaceRegistration<CodexPluginCheck>();
    }
}
