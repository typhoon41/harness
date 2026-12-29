using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Pickup;

/// <param name="Agent">Who answered.</param>
public record PickupAnswer(string Agent, PickupReport Report, decimal Cost)
{
    public bool IsFailure { get; private init; }

    public static PickupAnswer Failed(string agent, string reason) => new(agent, new PickupReport("", reason, []), 0) { IsFailure = true };
}
