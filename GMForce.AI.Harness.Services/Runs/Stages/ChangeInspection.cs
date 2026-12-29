using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Everything a finished change is checked for before it may be pushed.</summary>
public class ChangeInspection(IWorkspace workspace, HarnessSettings settings)
{
    /// <summary>Returns the problems as text for the agent, or null when the change may be published.</summary>
    public async Task<string?> Problems(TicketRun run, ChangeSet changes, PullRequestDraft pullRequest, Worktree worktree,
        CancellationToken cancellationToken)
    {
        var rules = settings.Repository.Rules();
        string[] violations =
        [
            .. changes.Violations(rules, run.State.Ticket.Reference, run.State.PublishedCommit),
            .. pullRequest.Violations(rules)
        ];
        return violations.Length > 0
            ? string.Join("\n", violations.Select(violation => $"- {violation}"))
            : await FailedVerification(worktree, cancellationToken);
    }

    private async Task<string?> FailedVerification(Worktree worktree, CancellationToken cancellationToken)
    {
        foreach (var command in settings.Repository.VerificationCommands)
        {
            var result = await workspace.Execute(worktree, command, cancellationToken);
            if (!result.Succeeded)
            {
                return $"`{result.Command}` failed:\n\n```\n{result.Tail()}\n```";
            }
        }

        return null;
    }
}
