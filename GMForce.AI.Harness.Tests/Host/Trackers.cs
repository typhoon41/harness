using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class Trackers
{
    public static ActiveTracker AzureBoards => new("AzureBoards");

    public static ActiveTracker Jira => new("Jira");
}
