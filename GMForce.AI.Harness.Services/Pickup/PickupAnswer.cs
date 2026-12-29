using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Pickup;

/// <param name="Agent">Who answered.</param>
public record PickupAnswer(string Agent, PickupReport Report, decimal Cost);
