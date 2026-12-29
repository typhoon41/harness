using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Usage;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>Asks the agent that compares tickets, in a worktree of its own that shows the current base branch.</summary>
public partial class PickupAgent(
    IWorkspace workspace,
    PatientAgent agent,
    AgentCatalogue catalogue,
    IAgentActivity activity,
    TimeProvider clock,
    ILogger<PickupAgent> logger)
{
    private const string Branch = "harness-pickup";

    // The harness reads no answers meanwhile, so a hanging agent must not keep it for as long as a coding agent may work.
    private static readonly TimeSpan LongestWait = TimeSpan.FromMinutes(5);

    // There is never more than one comparison at a time, so all of them share one worktree.
    private static readonly Guid WorktreeId = new("5b0f2c3e-6d1a-4c57-9b0e-3f1d8a7c2e94");

    /// <summary>Returns null when the usage allowance is spent. An agent that fails has chosen nothing.</summary>
    public async Task<PickupAnswer?> Ask(string question, CancellationToken cancellationToken)
    {
        using var labels = RunLabels.Begin(logger, TicketChooser.StageName, TicketChooser.StageName);
        var profile = catalogue.ProfileFor(TicketChooser.StageName, catalogue.DefaultFor(TicketChooser.StageName));
        LogComparison(profile.Name);
        await workspace.Remove(WorktreeId, Branch, cancellationToken);
        var worktree = await workspace.Prepare(WorktreeId, Branch, cancellationToken);
        var request = new AgentRequest(WorktreeId, worktree.Folder, AgentSession.Create(), profile, question, typeof(PickupReport));
        using var deadline = new CancellationTokenSource(LongestWait, clock);
        using var either = CancellationTokenSource.CreateLinkedTokenSource(deadline.Token, cancellationToken);
        try
        {
            return await agent.TryAsk(request, either.Token) is { } answer
                ? new PickupAnswer(profile.Name, (PickupReport)answer.Content, answer.SessionCost)
                : null;
        }
        catch (AgentFailedException exception)
        {
            return Failed(profile, exception.Message);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Failed(profile, $"It did not answer within {LongestWait}.");
        }
        finally
        {
            activity.Forget(WorktreeId);
        }
    }

    private static PickupAnswer Failed(AgentProfile profile, string reason) => new(profile.Name, new PickupReport("", reason, []), 0);

    [LoggerMessage(LogLevel.Information, "{Name} compares the tickets with the work in progress")]
    private partial void LogComparison(string name);
}
