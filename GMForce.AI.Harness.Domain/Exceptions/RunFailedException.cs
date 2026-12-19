namespace GMForce.AI.Harness.Domain.Exceptions;

/// <summary>Ends a run with a reason that is safe to show on the ticket.</summary>
public class RunFailedException(string reason) : Exception(reason);
