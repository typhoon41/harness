namespace GMForce.AI.Harness.StandIn.Boards;

internal sealed record PlayedWorkItem(int Id, string Title, string Tags, int Revision, IReadOnlyList<string> Comments)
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

    public object CommentsToResponse() => new
    {
        comments = Comments.Select(text => new { text, createdBy = new { displayName = "Somebody" } })
    };

    public object ToIssue() => new
    {
        key = $"{Board.JiraProject}-{Id}",
        names = new { description = "Description" },
        renderedFields = new { description = "<p>Please&nbsp;do this.</p>" },
        fields = new { summary = Title, status = new { name = "To Do" }, labels = Split() }
    };

    public object CommentsToIssue() => new
    {
        total = Comments.Count,
        comments = Comments.Select(renderedBody => new { renderedBody, author = new { displayName = "Somebody" } })
    };

    public PlayedWorkItem Without(string tag) => this with { Tags = string.Join("; ", Split().Where(other => other != tag)) };

    private string[] Split() => Tags.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
