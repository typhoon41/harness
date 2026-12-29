namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Head">The commit that was checked, and the only one that may be pushed.</param>
/// <param name="Uncommitted">Paths left uncommitted in the worktree.</param>
public record ChangeSet(string Head, IReadOnlyList<Commit> Commits, IReadOnlyList<string> Paths, IReadOnlyList<string> Uncommitted)
{
    /// <param name="reference">What every commit has to mention.</param>
    /// <param name="published">The commit people have already seen, or null.</param>
    public IReadOnlyList<string> Violations(ChangeRules rules, string reference, string? published = null) =>
        [
            .. Incomplete(),
            .. Rewritten(published),
            .. Commits.SelectMany(commit => Violations(commit, rules, reference)),
            .. rules.ProtectedAmong(Paths).Select(path => $"'{path}' is protected and must not be changed.")
        ];

    private IEnumerable<string> Incomplete()
    {
        if (Commits.Count == 0)
        {
            yield return "There are no commits on the branch.";
        }

        if (Uncommitted.Count > 0)
        {
            yield return $"These files are not committed: {string.Join(", ", Uncommitted)}.";
        }
    }

    private IEnumerable<string> Rewritten(string? published)
    {
        if (published is not null && Commits.All(commit => commit.Id != published))
        {
            yield return $"The published commit {published} is gone from the branch. Restore it and add commits after it.";
        }
    }

    private static IEnumerable<string> Violations(Commit commit, ChangeRules rules, string reference)
    {
        var name = $"Commit {commit.Id[..Math.Min(commit.Id.Length, 8)]} ('{commit.Subject}')";
        if (!rules.AcceptsTitle(commit.Subject))
        {
            yield return $"{name} does not follow the commit convention.";
        }

        if (!commit.Mentions(reference))
        {
            yield return $"{name} has no '{reference}' line in its body.";
        }

        if (rules.ForbiddenTextIn($"{commit.Subject}\n{commit.Body}") is { } forbidden)
        {
            yield return $"{name} contains the forbidden text '{forbidden}'.";
        }
    }
}
