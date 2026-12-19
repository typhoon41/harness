using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Services.Usage;

namespace GMForce.AI.Harness.Services.Runs.Steps;

/// <summary>One Claude session per run: started once, then resumed for repairs and after interruptions.</summary>
public class ImplementationSession(
    IWorkspace workspace,
    PatientClaude claude,
    ITemplateLibrary templates,
    RunJournal journal,
    HarnessSettings settings)
{
    public async Task<ImplementationReport> Advance(TicketRun run, Ticket ticket, Worktree worktree, CancellationToken cancellationToken)
    {
        var session = run.State.SessionId is { } existing
            ? new ClaudeSession(existing, true)
            : await Start(run, worktree, cancellationToken);
        var request = new ClaudeRequest(worktree, session, settings.Claude.Implementation(settings.Models),
            Prompt(run, ticket, session), typeof(ImplementationReport));

        var answer = await claude.Ask(request, cancellationToken);
        run.Spend(answer.SessionCost);
        return (ImplementationReport)answer.Content;
    }

    private async Task<ClaudeSession> Start(TicketRun run, Worktree worktree, CancellationToken cancellationToken)
    {
        foreach (var command in settings.Repository.SetupCommands)
        {
            var result = await workspace.Execute(worktree, command, cancellationToken);
            if (!result.Succeeded)
            {
                throw new RunFailedException($"The setup command `{command}` failed. Its output is in the harness log.");
            }
        }

        var session = new ClaudeSession(Guid.NewGuid(), false);
        run.Work(session.Id);
        await journal.Save(run, cancellationToken);
        return session;
    }

    private string Prompt(TicketRun run, Ticket ticket, ClaudeSession session)
    {
        var assignment = templates.Render("implementation", new Dictionary<string, string>
        {
            ["ticket"] = ticket.Text(),
            ["reference"] = ticket.Identity.Reference,
            ["protected"] = string.Join(", ", settings.Repository.ProtectedPaths)
        });
        if (!session.Exists)
        {
            return assignment;
        }

        return run.State.Problems is { } problems
            ? templates.Render("repair", new Dictionary<string, string> { ["problems"] = problems, ["prompt"] = assignment })
            : templates.Render("resume", new Dictionary<string, string> { ["prompt"] = assignment });
    }
}
