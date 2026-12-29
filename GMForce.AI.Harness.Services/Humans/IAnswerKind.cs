using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>Something a person can decide. Another decision is a new class with its own prefix.</summary>
public interface IAnswerKind
{
    /// <summary>What the answer starts with.</summary>
    string Prefix { get; }

    /// <summary>What the person does with it, after the name.</summary>
    string Meaning { get; }

    /// <summary>Where the run goes on.</summary>
    string StageAfter(Question question);
}
