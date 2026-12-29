using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>What the coding agent is told. The reason for another round is put around the assignment, which stays the same.</summary>
public class CodingPrompt(ITemplateLibrary templates, AgentSelection selection, HarnessSettings settings)
{
    /// <param name="resumes">True when the agent has already worked on the ticket in the same session.</param>
    public string For(TicketRun run, Ticket ticket, bool resumes)
    {
        var assignment = Assignment(run, ticket);
        var feedback = Feedback(run);
        if (feedback is not null)
        {
            assignment = Again("rework", "feedback", feedback, run, assignment);
        }

        if (run.State.Problems is { } problems)
        {
            return Again("repair", "problems", problems, run, assignment);
        }

        return resumes && feedback is null
            ? templates.Render("resume", new Dictionary<string, string> { ["prompt"] = assignment })
            : assignment;
    }

    private string Assignment(TicketRun run, Ticket ticket) => templates.Render("implementation", new Dictionary<string, string>
    {
        ["ticket"] = ticket.Text(),
        ["reference"] = ticket.Identity.Reference,
        ["protected"] = string.Join(", ", settings.Repository.ProtectedPaths),
        ["agents"] = selection.Offer(run)
    });

    /// <summary>A published change without feedback belongs to an earlier text of the ticket.</summary>
    private string? Feedback(TicketRun run) =>
        run.State.Feedback ?? (run.IsPublished ? templates.Render("changed-ticket", new Dictionary<string, string>()) : null);

    private string Again(string template, string name, string reason, TicketRun run, string assignment) =>
        templates.Render(template, new Dictionary<string, string> { [name] = reason, ["history"] = History(run), ["prompt"] = assignment });

    private string History(TicketRun run)
    {
        if (run.State.PublishedCommit is { } commit)
        {
            return templates.Render("history-published", new Dictionary<string, string> { ["commit"] = commit });
        }

        return run.State.Merged is [.., var merged]
            ? templates.Render("history-merged", new Dictionary<string, string> { ["commit"] = merged.Commit })
            : templates.Render("history-unpublished", new Dictionary<string, string>());
    }
}
