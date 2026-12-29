using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.AzureBoards;
using GMForce.AI.Harness.Infrastructure.Tickets;
using GMForce.AI.Harness.Tests.AzureBoards.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.AzureBoards;

internal sealed class WorkItemFixture
{
    private static readonly AzureBoardsSettings Settings = new()
    {
        Url = new Uri("https://boards.example/organisation"),
        Project = "Some project",
        ReferencePattern = "AB#{id}",
        IgnoredStates = ["Closed"],
        TextFields = ["System.Description"]
    };

    [TestCaseSource(typeof(WorkItemSource), nameof(WorkItemSource.Cases))]
    public void ReadFlag(WorkItemData data)
    {
        var item = Item(data.Tags, data.State, "");

        (item.IsFlagged(), item.TagsWithoutFlag()).ShouldEqual((data.ExpectedFlagged, data.ExpectedTags));
    }

    [Test]
    public void TurnIntoTicket()
    {
        var item = Item("agent ready", "New", """<div>Use&nbsp;blue:</div><ul><li>one<li>two &lt;b&gt;</ul><a href="https://example.com">here</a>""");

        var ticket = item.ToTicket(new CommentThread([new TicketComment("Somebody", "somebody", "<p>Agreed.</p>")]));

        ticket.Text().ReplaceLineEndings("\n").ShouldEqual(
            "# Add a button\n\n## Description\nUse blue:\n\n- one\n- two <b>\nhere (https://example.com)\n\n## Comment by Somebody\nAgreed.\n");
    }

    private static WorkItem Item(string tags, string state, string description) => new(JsonSerializer.SerializeToElement(new
    {
        id = 7,
        rev = 3,
        fields = new Dictionary<string, string>
        {
            ["System.Title"] = "Add a button",
            ["System.Tags"] = tags,
            ["System.State"] = state,
            ["System.Description"] = description
        }
    }), Settings, new TicketSettings { ReadyLabel = "agent ready" });
}
