namespace GMForce.AI.Harness.Domain.Contracts;

/// <summary>Remembers which comparisons of tickets with the work in progress ended without a ticket.</summary>
public interface IDeclinedComparisonRetrievalRepository
{
    Task<IReadOnlyList<string>> Fingerprints(CancellationToken cancellationToken);
}
