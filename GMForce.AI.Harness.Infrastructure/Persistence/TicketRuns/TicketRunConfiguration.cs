using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

public class TicketRunConfiguration : IEntityTypeConfiguration<TicketRunDto>
{
    public void Configure(EntityTypeBuilder<TicketRunDto> builder)
    {
        _ = builder.ToTable("TicketRuns");
        _ = builder.HasKey(run => run.Id);
        _ = builder.Property(run => run.Id).ValueGeneratedNever();
        _ = builder.HasIndex(run => new { run.TicketId, run.CreatedAt });
        _ = builder.HasIndex(run => run.IsFinished);
    }
}
