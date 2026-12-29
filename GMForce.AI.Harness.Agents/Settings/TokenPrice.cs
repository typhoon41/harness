namespace GMForce.AI.Harness.Agents.Settings;

/// <summary>What a million tokens cost in US dollars, for a provider that reports tokens but no costs.</summary>
public record TokenPrice
{
    private const decimal Unit = 1_000_000;

    public decimal Input { get; init; }
    public decimal CachedInput { get; init; }
    public decimal Output { get; init; }

    /// <param name="input">All tokens the model has read, the cached ones included.</param>
    public decimal CostOf(long input, long cachedInput, long output) =>
        ((input - cachedInput) * Input + cachedInput * CachedInput + output * Output) / Unit;
}
