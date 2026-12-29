using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Services.Usage;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>
/// One session per coding agent: started once, then resumed for repairs, for rework and after interruptions, so the agent never
/// has to read the same code twice. Another agent cannot continue it and starts its own.
/// </summary>
public class CodingSession(IWorkspace workspace, PatientAgent agent, CodingPrompt prompt, RunJournal journal, HarnessSettings settings)
{
    public async Task<ImplementationReport> Advance(TicketRun run, Ticket ticket, Worktree worktree, AgentProfile coder,
        CancellationToken cancellationToken)
    {
        var session = run.State is { SessionId: { } existing, SessionAgent: { } owner } && owner == coder.Name
            ? new AgentSession(existing, true)
            : await Start(run, worktree, coder, cancellationToken);
        var request = new AgentRequest(run.Id, worktree.Folder, session, coder, prompt.For(run, ticket, session.Exists), typeof(ImplementationReport));

        var answer = await agent.Ask(request, cancellationToken);
        run.Spend(answer.SessionCost);
        return (ImplementationReport)answer.Content;
    }

    private async Task<AgentSession> Start(TicketRun run, Worktree worktree, AgentProfile coder, CancellationToken cancellationToken)
    {
        if (run.State.SessionId is null)
        {
            await SetUp(worktree, cancellationToken);
        }

        var session = AgentSession.Create();
        run.Work(session.Id, coder.Name);
        await journal.Save(run, cancellationToken);
        return session;
    }

    private async Task SetUp(Worktree worktree, CancellationToken cancellationToken)
    {
        foreach (var command in settings.Repository.SetupCommands)
        {
            var result = await workspace.Execute(worktree, command, cancellationToken);
            if (!result.Succeeded)
            {
                throw new RunFailedException($"The setup command `{command}` failed. Its output is in the harness log.");
            }
        }
    }
}
