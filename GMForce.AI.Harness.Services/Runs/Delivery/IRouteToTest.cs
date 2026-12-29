namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>A way from the accepted change to the base branch. Another way is a new class.</summary>
public interface IRouteToTest
{
    /// <summary>What the settings call it.</summary>
    string Name { get; }

    /// <summary>True when no person sees the change before it is merged, so checks have to vouch for it.</summary>
    bool MergesUnseen { get; }

    /// <summary>The stages between the review and the deployment.</summary>
    IReadOnlyList<string> Stages { get; }
}
