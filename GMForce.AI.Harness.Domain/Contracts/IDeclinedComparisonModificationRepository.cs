namespace GMForce.AI.Harness.Domain.Contracts;

public interface IDeclinedComparisonModificationRepository
{
    void Add(string fingerprint);

    /// <summary>Removes every other comparison, because its tickets or the work in progress have changed.</summary>
    Task KeepOnly(IReadOnlyCollection<string> fingerprints, CancellationToken cancellationToken);
}
