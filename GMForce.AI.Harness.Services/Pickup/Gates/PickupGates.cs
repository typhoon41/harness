using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Pickup.Gates;

/// <summary>Asks every rule, so the decision log shows all reasons at once.</summary>
public class PickupGates(IEnumerable<IPickupGate> gates, PickupMemory memory, DecisionLog decisions)
{
    public bool AreOpen(Workload load)
    {
        var reason = string.Join(" ", gates.Select(gate => gate.WhyClosed(load)).OfType<string>());
        if (reason.Length > 0 && reason != memory.WhyClosed)
        {
            decisions.Add(TicketChooser.StageName, new Decision(Decision.Harness, "take no other ticket for now", reason));
        }

        memory.WhyClosed = reason;
        return reason.Length == 0;
    }
}
