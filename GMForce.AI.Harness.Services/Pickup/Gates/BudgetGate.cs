namespace GMForce.AI.Harness.Services.Pickup.Gates;

public class BudgetGate : IPickupGate
{
    public string? WhyClosed(Workload load) =>
        load.PausedUntil is { } resumesAt ? $"The usage allowance is spent until {resumesAt:u}." : null;
}
