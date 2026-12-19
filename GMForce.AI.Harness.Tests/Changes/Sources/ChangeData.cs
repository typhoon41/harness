using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Changes.Sources;

public record ChangeData(ChangeSet Change, params IReadOnlyList<string> Expected);
