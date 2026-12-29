namespace GMForce.AI.Harness.Domain.Models;

/// <summary>What a build server reports about a commit.</summary>
/// <param name="Name">Exactly as the page of a pull request shows it.</param>
/// <param name="HasSucceeded">False as well when it was skipped.</param>
/// <param name="HasFailed">False as well when it was skipped or is not finished.</param>
/// <param name="Summary">What it says about its result. Can be empty.</param>
public record CommitCheck(string Name, bool IsFinished, bool HasSucceeded, bool HasFailed, string Summary, string Address);
