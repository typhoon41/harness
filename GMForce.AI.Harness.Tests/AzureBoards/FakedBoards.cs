using System.Globalization;
using GMForce.AI.Harness.Infrastructure.AzureBoards;
using GMForce.AI.Harness.Infrastructure.Tickets;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.AzureBoards;

/// <summary>A project on Azure Boards with these work items, in the order of their creation and without comments.</summary>
internal sealed class FakedBoards : IDisposable
{
    private static readonly AzureBoardsSettings Settings = new()
    {
        Url = new Uri("https://boards.example/organisation"),
        Project = "Project",
        ReferencePattern = "AB#{id}",
        TextFields = ["System.Description"]
    };

    private readonly FakedSite _site = new("/organisation/Project/_apis/wit/");

    /// <param name="priorities">The priority of each flagged work item by its number. Empty for one without a priority.</param>
    public FakedBoards(params IReadOnlyList<(int Id, string Priority)> priorities)
    {
        _site.Put("POST wiql", new { workItems = priorities.Select(item => new { id = item.Id }) });
        _site.Put("workItems/", new { comments = Array.Empty<object>() });
        foreach (var (id, priority) in priorities)
        {
            _site.Put($"workitems/{id}?", new { id, rev = 1, fields = Fields(priority) });
        }
    }

    public AzureBoardsTicketSource Tickets()
    {
        var tickets = new TicketSettings { Source = "AzureBoards", ReadyLabel = "Agent-Ready", Token = "a-token" };
        var client = new AzureBoardsClient(_site.Clients(), Settings, tickets);
        return new AzureBoardsTicketSource(client, new WorkItemComments(client), Settings, tickets);
    }

    public void Dispose() => _site.Dispose();

    /// <remarks>Azure Boards leaves out a field without a value.</remarks>
    private static Dictionary<string, object> Fields(string priority)
    {
        var result = new Dictionary<string, object> { ["System.Title"] = "Add a button", ["System.Tags"] = "Agent-Ready" };
        if (priority.Length > 0)
        {
            result["Microsoft.VSTS.Common.Priority"] = int.Parse(priority, CultureInfo.InvariantCulture);
        }

        return result;
    }
}
