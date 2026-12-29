using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GMForce.AI.Harness.Infrastructure.Persistence.DeclinedComparisons;

public class DeclinedComparisonConfiguration : IEntityTypeConfiguration<DeclinedComparisonDto>
{
    public void Configure(EntityTypeBuilder<DeclinedComparisonDto> builder)
    {
        _ = builder.ToTable("DeclinedComparisons");
        _ = builder.HasKey(comparison => comparison.Fingerprint);
    }
}
