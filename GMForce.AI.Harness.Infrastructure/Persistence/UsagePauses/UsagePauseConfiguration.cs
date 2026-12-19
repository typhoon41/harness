using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GMForce.AI.Harness.Infrastructure.Persistence.UsagePauses;

public class UsagePauseConfiguration : IEntityTypeConfiguration<UsagePauseDto>
{
    public void Configure(EntityTypeBuilder<UsagePauseDto> builder)
    {
        _ = builder.ToTable("UsagePauses");
        _ = builder.HasKey(pause => pause.Id);
        _ = builder.Property(pause => pause.Id).ValueGeneratedNever();
    }
}
