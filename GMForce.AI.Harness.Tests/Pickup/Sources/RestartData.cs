using GMForce.AI.Harness.Agents;

namespace GMForce.AI.Harness.Tests.Pickup.Sources;

/// <param name="Answer">What the agent answers before the restart.</param>
/// <param name="ExpectedQuestions">How often it is asked after the restart, while nothing has changed.</param>
internal sealed record RestartData(AgentOutcome Answer, int ExpectedQuestions);
