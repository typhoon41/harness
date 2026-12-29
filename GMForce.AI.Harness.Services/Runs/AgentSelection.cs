using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs;

/// <summary>Lets an agent propose who does the later stages, and settles it: only an agent the settings allow there is taken.</summary>
public class AgentSelection(AgentCatalogue catalogue, StageChain chain, DecisionLog decisions)
{
    /// <summary>The agent of the run's current stage. Its choice can be older than the settings.</summary>
    public AgentProfile For(TicketRun run)
    {
        var stage = run.State.Stage;
        var chosen = run.State.ChosenFor(stage);
        var result = catalogue.ProfileFor(stage, chosen);
        if (chosen is not null && catalogue.Find(stage, chosen) is null)
        {
            Announce(run, Decision.Harness, new AgentChoice(stage, result.Name, $"The settings no longer allow {chosen} here."));
        }

        return result;
    }

    /// <summary>The stages after this one with their agents, as text for the agent that chooses.</summary>
    public string Offer(string stage) => string.Join("\n\n", StagesAfter(stage).Select(later =>
        $"{later}:\n{string.Join("\n", catalogue.CandidatesFor(later).Select(candidate => $"- {candidate.Name}: {candidate.GoodFor}"))}"));

    /// <param name="chooser">The agent that made the proposals.</param>
    public IReadOnlyList<AgentChoice> Settle(TicketRun run, string chooser, IReadOnlyList<AgentChoice> proposed) =>
        [.. StagesAfter(run.State.Stage).Select(stage => Settle(run, chooser, stage, proposed.FirstOrDefault(choice => choice.IsFor(stage))))];

    private AgentChoice Settle(TicketRun run, string chooser, string stage, AgentChoice? proposal)
    {
        if (proposal is not null && catalogue.Find(stage, proposal.Agent) is { } name)
        {
            return Announce(run, chooser, proposal with { Stage = stage, Agent = name });
        }

        var reason = proposal is null
            ? $"{chooser} named nobody, so the first agent of the stage does it."
            : $"{chooser} wanted '{proposal.Agent}', which the settings do not allow here.";
        return Announce(run, Decision.Harness, new AgentChoice(stage, catalogue.DefaultFor(stage), reason));
    }

    private AgentChoice Announce(TicketRun run, string decider, AgentChoice choice)
    {
        decisions.Add(run, new Decision(decider, $"{choice.Agent} does {choice.Stage}", choice.Reason)
        {
            Rejected = [.. catalogue.CandidatesFor(choice.Stage).Select(candidate => candidate.Name).Where(name => name != choice.Agent)]
        });
        return choice;
    }

    private IEnumerable<string> StagesAfter(string stage) => chain.After(stage).Where(catalogue.HasAgentsFor);
}
