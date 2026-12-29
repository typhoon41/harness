namespace GMForce.AI.Harness.Tests.Codex.Sources;

/// <param name="Expected">The outcome as text: its kind and what it carries.</param>
internal sealed record CodexTranscriptData(string Expected, params IReadOnlyList<string> Lines)
{
    /// <summary>What the gateway heard last from OpenAI.</summary>
    public bool IsRefused { get; init; }
}
