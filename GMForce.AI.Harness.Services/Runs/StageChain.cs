namespace GMForce.AI.Harness.Services.Runs;

/// <summary>The order in which a run passes its stages.</summary>
public class StageChain(IReadOnlyList<string> names)
{
    public string First => names[0];

    public string Last => names[^1];

    /// <summary>False for a stage that the settings have switched off since a run has entered it.</summary>
    public bool Includes(string stage) => names.Contains(stage);

    public IReadOnlyList<string> After(string stage) => [.. names.SkipWhile(name => name != stage).Skip(1)];
}
