using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Humans.Sources;

/// <param name="Arrange">Makes the harness ask.</param>
/// <param name="ExpectedMessages">On how many pages people read about it.</param>
internal sealed record QuestionData(Action<RehearsedHarness> Arrange, int ExpectedMessages);
