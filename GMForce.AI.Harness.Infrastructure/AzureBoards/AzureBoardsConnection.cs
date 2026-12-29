using Autofac.Core;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

public class AzureBoardsConnection : ITrackerConnection
{
    public const string TrackerName = "AzureBoards";

    public string Name => TrackerName;

    public bool SeparatesLabels(char character) => character is ';' or ',';

    public IModule Connect(SettingsReader settings) => new AzureBoardsModule(settings);
}
