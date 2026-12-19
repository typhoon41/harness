namespace GMForce.AI.Harness.Domain.Contracts;

public interface IPullRequestPublisher
{
    /// <summary>Opens a pull request for the branch, or returns the address of the one already open.</summary>
    Task<Uri> Open(string branch, string title, string body, CancellationToken cancellationToken);
}
