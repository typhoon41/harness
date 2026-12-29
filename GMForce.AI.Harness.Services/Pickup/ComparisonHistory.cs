using GMForce.AI.Harness.Domain.Contracts;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>Knows which comparisons ended without a ticket, so none is paid for again while nothing has changed.</summary>
public class ComparisonHistory(
    IDeclinedComparisonRetrievalRepository declined,
    IDeclinedComparisonModificationRepository changes,
    PickupMemory memory)
{
    /// <summary>Returns null when every comparison is known already.</summary>
    public async Task<Comparison?> FirstNewOf(IReadOnlyList<Comparison> comparisons, CancellationToken cancellationToken)
    {
        string[] known = [.. await declined.Fingerprints(cancellationToken), .. memory.Failed];
        return comparisons.FirstOrDefault(comparison => !known.Contains(comparison.Fingerprint));
    }

    /// <summary>A comparison that failed is forgotten at a restart, because somebody may have removed the cause.</summary>
    /// <param name="current">Every comparison that is possible now. What is known about others is out of date.</param>
    public async Task Add(Comparison comparison, PickupAnswer answer, IReadOnlyList<Comparison> current, CancellationToken cancellationToken)
    {
        string[] fingerprints = [.. current.Select(possible => possible.Fingerprint)];
        if (answer.IsFailure)
        {
            memory.Failed = [.. memory.Failed.Intersect(fingerprints), comparison.Fingerprint];
            return;
        }

        await changes.KeepOnly(fingerprints, cancellationToken);
        changes.Add(comparison.Fingerprint);
    }
}
