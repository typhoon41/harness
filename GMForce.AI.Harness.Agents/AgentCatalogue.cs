using GMForce.AI.Harness.Agents.Settings;

namespace GMForce.AI.Harness.Agents;

/// <summary>Who may do which stage. Only names from the settings ever lead to an agent, whatever another agent proposes.</summary>
public class AgentCatalogue(ProcessSettings settings)
{
    /// <summary>False for a stage the harness does without a model.</summary>
    public bool HasAgentsFor(string stage) => settings.Stages.TryGetValue(stage, out var configured) && configured.Agents.Count > 0;

    public IReadOnlyList<AgentCandidate> CandidatesFor(string stage) =>
        [.. settings.Stages[stage].Agents.Select(name => new AgentCandidate(name, settings.Agents[name].GoodFor))];

    /// <summary>Returns the name as the settings spell it, or null when the stage has no such agent.</summary>
    public string? Find(string stage, string name) =>
        settings.Stages[stage].Agents.FirstOrDefault(candidate => candidate.Equals(name, StringComparison.OrdinalIgnoreCase));

    public string DefaultFor(string stage) => settings.Stages[stage].Agents[0];

    public int MostAgentsFor(string stage) => settings.Stages[stage].Reviewers;

    public int MaximumRoundsOf(string stage) => settings.Stages[stage].MaximumRounds;

    /// <param name="name">A name <see cref="Find"/> has returned.</param>
    public AgentProfile ProfileFor(string stage, string name)
    {
        var agent = settings.Agents[name];
        return new AgentProfile(name, agent.Provider, agent.Model, agent.Effort, settings.Stages[stage].Tools) { Price = agent.Price };
    }
}
