using Autofac.Core;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.Jira;

public class JiraConnection : ITrackerConnection
{
    public const string TrackerName = "Jira";

    public string Name => TrackerName;

    public bool SeparatesLabels(char character) => char.IsWhiteSpace(character);

    public IModule Connect(SettingsReader settings) => new JiraModule(settings);
}
