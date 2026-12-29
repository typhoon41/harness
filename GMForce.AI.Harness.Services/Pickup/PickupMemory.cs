namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>What the last look for a ticket came to, so that nothing is logged or paid for again while nothing has changed.</summary>
public class PickupMemory
{
    /// <summary>Why no ticket could be taken. Empty when one could.</summary>
    public string WhyClosed { get; set; } = "";

    /// <summary>The fingerprints of the comparisons that ended without a ticket.</summary>
    public IReadOnlyList<string> Declined { get; set; } = [];
}
