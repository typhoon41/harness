using System.Diagnostics.CodeAnalysis;

namespace GMForce.AI.Harness.Domain.Claude;

[SuppressMessage("Performance", "CA1815:Override equals and operator equals on value types",
    Justification = "An outcome is matched, never compared.")]
public union ClaudeOutcome(ClaudeAnswer, UsageSpent, ClaudeFailure);
