using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Boards;

/// <param name="Comments">What the harness has written.</param>
internal sealed record PlayedWorkItem(int Id, string Title, string Tags, int Revision, IReadOnlyList<PlayedComment> Comments)
{
    public object ToResponse() => new
    {
        id = Id,
        rev = Revision,
        fields = new Dictionary<string, string>
        {
            ["System.Title"] = Title,
            ["System.State"] = "New",
            ["System.Tags"] = Tags,
            ["System.Description"] = "<div>Please&nbsp;do this.</div>"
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
        fields = new { summary = Title, status = new { name = "To Do" }, labels = Split() }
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
