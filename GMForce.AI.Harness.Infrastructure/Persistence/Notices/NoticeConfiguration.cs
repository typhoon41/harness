using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GMForce.AI.Harness.Infrastructure.Persistence.Notices;

public class NoticeConfiguration : IEntityTypeConfiguration<NoticeDto>
{
    public void Configure(EntityTypeBuilder<NoticeDto> builder)
    {
        _ = builder.ToTable("Notices");
        _ = builder.HasKey(notice => notice.Id);
        _ = builder.Property(notice => notice.Id).ValueGeneratedNever();
        _ = builder.HasIndex(notice => notice.RunId);
    }
}
