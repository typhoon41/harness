using GMForce.AI.Harness.Domain.Models;
using GMForce.NDDD.Persistance;

namespace GMForce.AI.Harness.Infrastructure.Persistence.UsagePauses;

/// <summary>There is one allowance, so there is one row.</summary>
public record UsagePauseDto : EntityDto
{
    public static readonly Guid OnlyId = new("5b0c1a54-3f0e-4d0c-9a37-6c1f9b1f7d10");

    public long? ResumesAt { get; private set; }
    public int Attempts { get; private set; }

    public static UsagePauseDto MapFrom(UsagePause pause)
    {
        var result = new UsagePauseDto { Id = OnlyId };
        result.Update(pause);
        return result;
    }

    public void Update(UsagePause pause)
    {
        ResumesAt = pause.ResumesAt?.ToUnixTimeMilliseconds();
        Attempts = pause.Attempts;
    }

    public UsagePause MapToUsagePause() =>
        new(ResumesAt is { } milliseconds ? DateTimeOffset.FromUnixTimeMilliseconds(milliseconds) : null, Attempts);
}
