using Autofac.Core;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>Whose agents the settings can name. Another one is a class like this, handed to the <see cref="AgentsModule"/>.</summary>
public interface IAgentProvider
{
    /// <summary>What <c>agents.json</c> calls the provider.</summary>
    string Name { get; }

    /// <summary>Reads the provider's own settings and returns what registers its client. Only asked when an agent uses the provider.</summary>
    IModule Connect(SettingsReader settings);
}
