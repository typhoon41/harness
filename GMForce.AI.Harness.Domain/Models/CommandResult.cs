namespace GMForce.AI.Harness.Domain.Models;

public record CommandResult(string Command, bool Succeeded, string Output)
{
    private const int TailLength = 10_000;

    /// <summary>The end of the output, where build and test tools print their errors.</summary>
    public string Tail() => Output.Length <= TailLength ? Output : $"[...]\n{Output[^TailLength..]}";
}
