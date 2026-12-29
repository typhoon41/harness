using Autofac.Core;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Codex;

public class CodexProvider : IAgentProvider
{
    public const string ProviderName = "Codex";

    public string Name => ProviderName;

    public IModule Connect(SettingsReader settings) => new CodexModule(settings);
}
