namespace GMForce.AI.Harness.Tests.Jira.Sources;

/// <param name="Expected">The content of the document, without the document around it.</param>
internal sealed record DocumentData(string Markdown, string Expected);
