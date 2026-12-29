namespace GMForce.AI.Harness.Services.Pickup.Gates;

/// <summary>Tickets are taken one by one, because the next one can be compared only with work whose paths are known.</summary>
public class EstimateGate : IPickupGate
{
    public string? WhyClosed(Workload load) => load.InProgress.FirstOrDefault(run => !run.IsEstimated) is { } run
        ? $"{run.State.Ticket.Reference} is not estimated yet, so nobody knows what it touches."
        : null;
}
