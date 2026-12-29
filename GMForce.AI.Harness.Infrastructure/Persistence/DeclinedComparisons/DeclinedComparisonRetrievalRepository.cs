using GMForce.AI.Harness.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence.DeclinedComparisons;

public class DeclinedComparisonRetrievalRepository(HarnessContext context) : IDeclinedComparisonRetrievalRepository
{
    public async Task<IReadOnlyList<string>> Fingerprints(CancellationToken cancellationToken) =>
        await context.Set<DeclinedComparisonDto>().Select(comparison => comparison.Fingerprint).ToListAsync(cancellationToken);
}
