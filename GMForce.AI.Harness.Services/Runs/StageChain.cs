namespace GMForce.AI.Harness.Services.Runs;

/// <summary>The order in which a run passes its stages.</summary>
public class StageChain(IReadOnlyList<string> names)
{
    public string First => names[0];

    public IReadOnlyList<string> After(string stage) => [.. names.SkipWhile(name => name != stage).Skip(1)];
}
