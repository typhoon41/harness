namespace GMForce.AI.Harness.Tests.AzureBoards.Sources;

/// <param name="ExpectedTags">What is left once the flag is removed.</param>
public record WorkItemData(string Tags, string State, bool ExpectedFlagged, string ExpectedTags);
