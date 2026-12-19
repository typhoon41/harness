using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Enumerations;

public class RunStatus : Enumeration<int>
{
    private RunStatus(int value, string displayName, bool isFinished) : base(value, displayName) => IsFinished = isFinished;

    public static RunStatus Queued { get; } = new(1, "Queued", false);
    public static RunStatus Checking { get; } = new(2, "Checking", false);
    public static RunStatus Implementing { get; } = new(3, "Implementing", false);
    public static RunStatus Publishing { get; } = new(4, "Publishing", false);
    public static RunStatus SentBack { get; } = new(5, "Sent back", true);
    public static RunStatus Failed { get; } = new(6, "Failed", true);
    public static RunStatus Completed { get; } = new(7, "Completed", true);
    public static RunStatus Cancelled { get; } = new(8, "Cancelled", true);

    public static IReadOnlyList<RunStatus> All => [Queued, Checking, Implementing, Publishing, SentBack, Failed, Completed, Cancelled];

    public bool IsFinished { get; }

    public static RunStatus From(int value) => All.Single(status => status.Value == value);
}
