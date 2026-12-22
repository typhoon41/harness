using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Changes.Sources;

internal static class ChangeSource
{
    private const string Body = $"Why.\n\n{ChangeSets.Reference}";

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("valid", new ChangeData(ChangeSets.Valid));
            yield return Row("no commits", new ChangeData(ChangeSets.Empty, "There are no commits on the branch."));
            yield return Row("uncommitted file", new ChangeData(ChangeSets.Valid with { Uncommitted = ["?? a.cs"] },
                "These files are not committed: ?? a.cs."));
            yield return Row("unconventional title", new ChangeData(ChangeSets.Committed("Added a button", Body),
                "Commit 12345678 ('Added a button') does not follow the commit convention."));
            yield return Row("unknown type", new ChangeData(ChangeSets.Committed("feature: add", Body),
                "Commit 12345678 ('feature: add') does not follow the commit convention."));
            yield return Row("breaking change with scope", new ChangeData(ChangeSets.Committed("feat(page)!: add a button", Body)));
            yield return Row("no reference", new ChangeData(ChangeSets.Committed("feat: add", "Why."),
                $"Commit 12345678 ('feat: add') has no '{ChangeSets.Reference}' line in its body."));
            yield return Row("reference of another ticket", new ChangeData(ChangeSets.Committed("feat: add", $"{ChangeSets.Reference}1"),
                $"Commit 12345678 ('feat: add') has no '{ChangeSets.Reference}' line in its body."));
            yield return Row("forbidden text", new ChangeData(ChangeSets.Committed("feat: add", $"{Body}\nWRITTEN BY a tool"),
                "Commit 12345678 ('feat: add') contains the forbidden text 'written by'."));
            yield return Row("protected path", new ChangeData(ChangeSets.Protected,
                "'.github/workflows/build.yml' is protected and must not be changed."));
            yield return Row("protected path in other case", new ChangeData(ChangeSets.Valid with { Paths = [".GitHub/a.yml"] },
                "'.GitHub/a.yml' is protected and must not be changed."));
        }
    }

    private static TestCaseData Row(string name, ChangeData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
