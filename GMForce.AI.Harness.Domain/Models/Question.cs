namespace GMForce.AI.Harness.Domain.Models;

/// <summary>What a person has to decide before the run goes on.</summary>
/// <param name="Key">The key of the comment that asks. Only what is written after that comment can answer it.</param>
/// <param name="ApprovedStage">The stage that follows when the person approves.</param>
public record Question(string Key, string Reason, string ApprovedStage);
