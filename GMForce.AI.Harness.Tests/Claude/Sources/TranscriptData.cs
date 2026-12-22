namespace GMForce.AI.Harness.Tests.Claude.Sources;

/// <param name="Expected">The outcome as text: its kind and what it carries.</param>
internal sealed record TranscriptData(string Expected, params IReadOnlyList<string> Lines);
