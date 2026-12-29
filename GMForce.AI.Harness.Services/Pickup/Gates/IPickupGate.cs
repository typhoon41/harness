namespace GMForce.AI.Harness.Services.Pickup.Gates;

/// <summary>One rule that can keep the harness from taking another ticket.</summary>
public interface IPickupGate
{
    /// <summary>Returns the reason as a sentence, or null when this rule has nothing against another ticket.</summary>
    string? WhyClosed(Workload load);
}
