using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <param name="Commit">The commit the build server has deployed, or tried to.</param>
public record ReportedDeployment(string Commit, CommitCheck Check);
