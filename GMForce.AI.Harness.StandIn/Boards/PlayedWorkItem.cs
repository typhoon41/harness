using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Boards;

/// <param name="Priority">From 1 for the most urgent to 3.</param>
/// <param name="Comments">What the harness has written.</param>
internal sealed record PlayedWorkItem(int Id, string Title, string Tags, int Priority, int Revision, IReadOnlyList<PlayedComment> Comments)
{
    private static readonly string[] JiraPriorities = ["Highest", "High", "Medium"];

    public object ToResponse() => new
    {
        id = Id,
        rev = Revision,
        fields = new Dictionary<string, object>
        {
            ["System.Title"] = Title,
            ["System.State"] = "New",
            ["System.Tags"] = Tags,
            ["System.Description"] = "<div>Please&nbsp;do this.</div>",
            ["Microsoft.VSTS.Common.Priority"] = Priority
        }
    };

    public object CommentsToResponse(DateTimeOffset now) => new
    {
        comments = Owner.Page(Comments, now).Select(comment => new
        {
            text = comment.Text,
            createdBy = new { displayName = "Somebody", uniqueName = Owner.Account }
        })
    };

    public object ToIssue() => new
    {
        key = $"{Board.JiraProject}-{Id}",
        names = new { description = "Description" },
        renderedFields = new { description = "<p>Please&nbsp;do this.</p>" },
        fields = new { summary = Title, status = new { name = "To Do" }, labels = Split(), priority = new { name = JiraPriorities[Priority - 1] } }
    };

    public object CommentsToIssue(DateTimeOffset now)
    {
        var page = Owner.Page(Comments, now);
        return new
        {
            total = page.Length,
            comments = page.Select(comment => new
            {
                renderedBody = comment.Text,
                author = new { displayName = "Somebody", accountId = Owner.Account }
            })
        };
    }

    public PlayedWorkItem Without(string tag) => this with { Tags = string.Join("; ", Split().Where(other => other != tag)) };

    private string[] Split() => Tags.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
