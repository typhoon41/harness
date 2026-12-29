using GMForce.AI.Harness.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence.DeclinedComparisons;

public class DeclinedComparisonModificationRepository(HarnessContext context) : IDeclinedComparisonModificationRepository
{
    private DbSet<DeclinedComparisonDto> Comparisons => context.Set<DeclinedComparisonDto>();

    public void Add(string fingerprint) => Comparisons.Add(new DeclinedComparisonDto(fingerprint));

    public async Task KeepOnly(IReadOnlyCollection<string> fingerprints, CancellationToken cancellationToken) =>
        Comparisons.RemoveRange(await Comparisons.Where(stored => !fingerprints.Contains(stored.Fingerprint)).ToListAsync(cancellationToken));
}
