using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Pickup.Gates;

/// <summary>A run that waits for a person takes no place.</summary>
public class PlaceGate(HarnessSettings settings) : IPickupGate
{
    public string? WhyClosed(Workload load) => load.InProgress.Count >= settings.MaximumParallelRuns
        ? $"No place is free, because at most {settings.MaximumParallelRuns} tickets are in progress at the same time."
        : null;
}
