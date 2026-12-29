using GMForce.AI.Harness.Agents.Settings;

namespace GMForce.AI.Harness.Agents;

/// <summary>Who decides when the agents of a stage must not decide alone.</summary>
public class HumanCatalogue(ProcessSettings settings)
{
    /// <summary>Empty when the settings name nobody for the stage.</summary>
    public IReadOnlyList<Person> WantedAt(string stage) => settings.Stages.TryGetValue(stage, out var configured)
        ? [.. configured.Humans.Select(name => new Person(name, settings.Humans[name].GitHub, settings.Humans[name].Tracker))]
        : [];
}
