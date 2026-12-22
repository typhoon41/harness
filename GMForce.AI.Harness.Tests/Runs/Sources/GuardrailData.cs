using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Runs.Sources;

/// <param name="Arrange">What differs from a ticket that simply passes.</param>
internal sealed record GuardrailData(Action<RehearsedHarness> Arrange, HandledTicket Expected);
