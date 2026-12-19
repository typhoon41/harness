namespace GMForce.AI.Harness.Infrastructure.Configuration;

public class InvalidSettingsException(IReadOnlyList<string> problems)
    : Exception($"The settings are incomplete:\n{string.Join("\n", problems.Select(problem => $"- {problem}"))}");
