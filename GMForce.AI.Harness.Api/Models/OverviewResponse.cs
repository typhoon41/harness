using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Api.Models;

public record OverviewResponse(DateTimeOffset? LastPoll, string? Problem, DateTimeOffset? PausedUntil, IReadOnlyList<RunResponse> Runs)
{
    public static OverviewResponse From(Overview overview)
    {
        ArgumentNullException.ThrowIfNull(overview);
        return new OverviewResponse(overview.LastPoll, overview.Problem, overview.PausedUntil, [.. overview.Runs.Select(RunResponse.From)]);
    }
}
