using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs;

public class RunNotices(ITemplateLibrary templates, TimeProvider clock)
{
    public Notice SentBack(TicketRun run, string summary, IReadOnlyList<MissingDetail> missing) =>
        Notice.CommentAndUnflag(run, templates.Render("Comments/sent-back", new Dictionary<string, string>
        {
            ["summary"] = summary,
            ["missing"] = string.Join("\n", missing.Select(Render))
        }), clock.GetUtcNow());

    public Notice Completed(TicketRun run, Uri pullRequest) => Notice.Comment(run,
        templates.Render("Comments/completed", new Dictionary<string, string> { ["url"] = pullRequest.AbsoluteUri }), clock.GetUtcNow());

    public Notice Failed(TicketRun run, string reason) => Notice.Comment(run,
        templates.Render("Comments/failed", new Dictionary<string, string> { ["reason"] = reason }), clock.GetUtcNow());

    public Notice Stopped(TicketRun run) => Notice.CommentAndUnflag(run,
        templates.Render("Comments/stopped", new Dictionary<string, string>()), clock.GetUtcNow());

    private string Render(MissingDetail detail) => templates.Render("Comments/missing-detail", new Dictionary<string, string>
    {
        ["what"] = detail.What,
        ["why"] = detail.Why,
        ["suggestion"] = detail.Suggestion
    });
}
