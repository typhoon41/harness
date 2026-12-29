namespace GMForce.AI.Harness.Domain.Conditions;

/// <summary>What is happening to a run. Each condition answers for itself, so nobody has to ask which one it is.</summary>
public abstract record RunCondition
{
    public virtual bool IsFinished => false;

    /// <summary>True when somebody may still want to look at the files the agent left.</summary>
    public virtual bool KeepsWorktree => !IsFinished;

    /// <summary>True while nothing can happen before a person answers. The run then takes no working slot.</summary>
    public virtual bool IsWaitingForHuman => false;

    public virtual bool CanRetry => false;

    /// <summary>True when the ticket gets a new run once it is flagged again.</summary>
    public virtual bool AllowsNewRun => false;

    /// <param name="stage">The stage the run is in.</param>
    public abstract string Describe(string stage);
}
