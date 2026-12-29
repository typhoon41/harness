using Autofac.Core;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Claude;

public class ClaudeProvider : IAgentProvider
{
    public const string ProviderName = "Claude";

    public string Name => ProviderName;

    public IModule Connect(SettingsReader settings) => new ClaudeModule(settings);
}
