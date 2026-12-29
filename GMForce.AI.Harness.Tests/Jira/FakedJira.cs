using System.Net;
using GMForce.AI.Harness.Infrastructure.Jira;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Jira;

/// <summary>A Jira site that knows the token and has an issue without comments.</summary>
internal sealed class FakedJira : IDisposable
{
    private readonly FakedSite _site = new("/rest/api/3/");

    public FakedJira()
    {
        Put("myself", new { });
        Put("issue/PROJ-7/comment", new { total = 0, comments = Array.Empty<object>() });
    }

    public string[] Changes => _site.Changes;

    public JiraTicketSource Tickets()
    {
        var client = new JiraClient(_site.Clients(), Issues.Settings, Issues.Tickets);
        return new JiraTicketSource(client, new IssueComments(client), Issues.Settings, Issues.Tickets);
    }

    public void Put(string address, object content) => _site.Put(address, content);

    public void RefuseToken() => _site.Refuse("myself", HttpStatusCode.Unauthorized);

    public void Dispose() => _site.Dispose();
}
