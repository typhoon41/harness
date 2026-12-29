namespace GMForce.AI.Harness.Services.Decisions;

/// <param name="Decider">An agent's name, or one of the constants.</param>
/// <param name="Choice">What happens now.</param>
public record Decision(string Decider, string Choice, string Reason)
{
    /// <summary>A rule in the code decided, without a model.</summary>
    public const string Harness = "harness";

    public const string Person = "person";

    /// <summary>The alternatives that were possible as well.</summary>
    public IReadOnlyList<string> Rejected { get; init; } = [];
}
