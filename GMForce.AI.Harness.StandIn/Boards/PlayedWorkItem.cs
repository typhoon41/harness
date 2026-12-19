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
}
