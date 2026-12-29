using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Stages;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>What the testing agent is told, and what it said, for other agents and for people.</summary>
public class TestText(ITemplateLibrary templates, AgentSelection selection, TestingSettings settings)
{
    public string Prompt(TicketRun run, Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(ticket);
        return templates.Render("testing", new Dictionary<string, string>
        {
            ["url"] = settings.Url?.AbsoluteUri ?? "",
            ["change"] = run.State.PullRequest is { } draft ? $"{draft.Title}\n\n{draft.Description}" : "",
            ["reference"] = run.State.Ticket.Reference,
            ["agents"] = selection.Offer(run, CodingStage.StageName),
            ["ticket"] = ticket.Text()
        });
    }

    public string Failures(TestReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var failures = report.Failures.Select(failure => templates.Render("Comments/test-failure", new Dictionary<string, string>
        {
            ["expected"] = failure.Expected,
            ["actual"] = failure.Actual,
            ["steps"] = failure.Steps
        }));
        return string.Join("\n\n", [report.Summary, .. failures.Select(failure => failure.Trim())]);
    }
}
