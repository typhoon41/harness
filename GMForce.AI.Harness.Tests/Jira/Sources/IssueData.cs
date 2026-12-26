namespace GMForce.AI.Harness.Tests.Jira.Sources;

/// <param name="ExpectedLabels">The spellings of the ready label that have to be removed.</param>
internal sealed record IssueData(IReadOnlyList<string> Labels, string Status, bool ExpectedFlagged, IReadOnlyList<string> ExpectedLabels);
