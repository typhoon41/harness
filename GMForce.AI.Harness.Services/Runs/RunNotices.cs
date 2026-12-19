using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs;

public class RunNotices(ITemplateLibrary templates)
{
    public Notice SentBack(string summary, IReadOnlyList<MissingDetail> missing) =>
        Notice.CommentAndUnflag(templates.Render("Comments/sent-back", new Dictionary<string, string>
        {
            ["summary"] = summary,
            ["missing"] = string.Join("\n", missing.Select(Render))
        }));

    public Notice Completed(Uri pullRequest) =>
        Notice.Comment(templates.Render("Comments/completed", new Dictionary<string, string> { ["url"] = pullRequest.AbsoluteUri }));

    public Notice Failed(string reason) =>
        Notice.Comment(templates.Render("Comments/failed", new Dictionary<string, string> { ["reason"] = reason }));

    public Notice Stopped() =>
        Notice.CommentAndUnflag(templates.Render("Comments/stopped", new Dictionary<string, string>()));

    private string Render(MissingDetail detail) => templates.Render("Comments/missing-detail", new Dictionary<string, string>
    {
        ["what"] = detail.What,
        ["why"] = detail.Why,
        ["suggestion"] = detail.Suggestion
    });
}
