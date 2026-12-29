using FakeItEasy.Configuration;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class FakedWorkspace
{
    /// <summary>Every round of work leaves a valid change and every command succeeds, until a test tells it otherwise.</summary>
    public static IWorkspace Healthy()
    {
        var result = A.Fake<IWorkspace>();
        _ = A.CallTo(() => result.Prepare(A<Guid>._, A<string>._, A<CancellationToken>._))
            .ReturnsLazily((Guid runId, string branch, CancellationToken _) => new Worktree(runId, "worktree", branch, "mirror/main"));
        _ = A.CallTo(() => result.Execute(A<Worktree>._, A<string>._, A<CancellationToken>._))
            .ReturnsLazily((Worktree _, string command, CancellationToken _) => new CommandResult(command, true, $"Output of {command}"));
        _ = A.CallTo(() => result.Collect(A<Worktree>._, A<CancellationToken>._))
            .ReturnsLazily((Worktree worktree, CancellationToken _) => ChangeSets.ValidFor(worktree));
        return result;
    }

    /// <summary>The harness begins to merge the base branch in. Without an answer, there is nothing to merge.</summary>
    public static IReturnValueArgumentValidationConfiguration<Task<bool>> UpdateBegun(this IWorkspace workspace) =>
        A.CallTo(() => workspace.BeginUpdate(A<Worktree>._, A<CancellationToken>._));
}
