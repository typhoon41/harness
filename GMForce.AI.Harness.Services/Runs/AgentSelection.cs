using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs;

/// <summary>Lets an agent propose who does which stage, and settles it: only agents the settings allow there are taken.</summary>
public class AgentSelection(AgentCatalogue catalogue, StageChain chain, DecisionLog decisions)
{
    /// <summary>The agent of the run's current stage.</summary>
    public AgentProfile For(TicketRun run) => AllFor(run)[0];

    /// <summary>Every agent of the run's current stage. The choice can be older than the settings.</summary>
    public IReadOnlyList<AgentProfile> AllFor(TicketRun run)
    {
        var stage = run.State.Stage;
        var chosen = run.State.ChoicesFor(stage);
        var allowed = Allowed(stage, chosen);
        if (allowed.Count == 0 && chosen.Count > 0)
        {
            var reason = $"The settings no longer allow {string.Join(" and ", chosen.Select(choice => choice.Agent))} here.";
            _ = Announce(run, Decision.Harness, [new AgentChoice(stage, catalogue.DefaultFor(stage), reason)]);
        }

        return allowed.Count > 0
            ? [.. allowed.Select(choice => catalogue.ProfileFor(stage, choice.Agent))]
            : [catalogue.ProfileFor(stage, catalogue.DefaultFor(stage))];
    }

    /// <summary>The agents of the later stages, as text for the agent that chooses.</summary>
    /// <param name="earlier">Earlier stages the work can go back to.</param>
    public string Offer(TicketRun run, params IReadOnlyList<string> earlier) =>
        string.Join("\n\n", OpenStages(run, earlier).Select(stage => Offer(stage, run.State.ChoicesFor(stage))));

    /// <summary>Returns who does each open stage, whether or not the proposals changed it.</summary>
    /// <param name="chooser">The agent that made the proposals.</param>
    public IReadOnlyList<AgentChoice> Settle(TicketRun run, string chooser, IReadOnlyList<AgentChoice> proposed,
        params IReadOnlyList<string> earlier) =>
        [.. OpenStages(run, earlier).SelectMany(stage => Settle(run, chooser, stage, [.. proposed.Where(choice => choice.IsFor(stage))]))];

    private string Offer(string stage, IReadOnlyList<AgentChoice> chosen)
    {
        var most = catalogue.MostAgentsFor(stage) is > 1 and var number ? $", up to {number} agents" : "";
        var current = chosen.Count > 0 ? $", so far {string.Join(" and ", chosen.Select(choice => choice.Agent))}" : "";
        var candidates = catalogue.CandidatesFor(stage).Select(candidate => $"- {candidate.Name}: {candidate.GoodFor}");
        return $"{stage}{most}{current}:\n{string.Join("\n", candidates)}";
    }

    private IReadOnlyList<AgentChoice> Settle(TicketRun run, string chooser, string stage, IReadOnlyList<AgentChoice> proposals)
    {
        var current = run.State.ChoicesFor(stage);
        var allowed = Allowed(stage, proposals);
        if (allowed.Count > 0)
        {
            return allowed.Select(choice => choice.Agent).SequenceEqual(current.Select(choice => choice.Agent))
                ? current
                : Announce(run, chooser, allowed);
        }

        return current.Count > 0
            ? current
            : Announce(run, Decision.Harness, [new AgentChoice(stage, catalogue.DefaultFor(stage), WhyDefault(chooser, proposals))]);
    }

    private static string WhyDefault(string chooser, IReadOnlyList<AgentChoice> proposals) => proposals is [var refused, ..]
        ? $"{chooser} wanted '{refused.Agent}', which the settings do not allow here."
        : $"{chooser} named nobody, so the first agent of the stage does it.";

    private IReadOnlyList<AgentChoice> Allowed(string stage, IReadOnlyList<AgentChoice> choices) =>
    [
        .. choices.Select(choice => choice with { Stage = stage, Agent = catalogue.Find(stage, choice.Agent) ?? "" })
            .Where(choice => choice.Agent.Length > 0)
            .DistinctBy(choice => choice.Agent)
            .Take(catalogue.MostAgentsFor(stage))
    ];

    private IReadOnlyList<AgentChoice> Announce(TicketRun run, string decider, IReadOnlyList<AgentChoice> choices)
    {
        string[] rejected =
        [
            .. catalogue.CandidatesFor(choices[0].Stage).Select(candidate => candidate.Name).Except(choices.Select(choice => choice.Agent))
        ];
        foreach (var choice in choices)
        {
            decisions.Add(run, new Decision(decider, $"{choice.Agent} does {choice.Stage}", choice.Reason) { Rejected = rejected });
        }

        return choices;
    }

    private IEnumerable<string> OpenStages(TicketRun run, IReadOnlyList<string> earlier) =>
        earlier.Concat(chain.After(run.State.Stage).Where(catalogue.HasAgentsFor));
}
