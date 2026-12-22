namespace GMForce.AI.Harness.Tests.Settings.Sources;

internal static class BranchNameSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("plain title", new BranchNameData("Add a button", "agent/7-add-a-button"));
            yield return Row("command characters", new BranchNameData("$(rm -rf /) `x`; --force", "agent/7-rm-rf-x-force"));
            yield return Row("path out of the folder", new BranchNameData("../../main", "agent/7-main"));
            yield return Row("long title", new BranchNameData("The quick brown fox jumps over the lazy dog again",
                "agent/7-the-quick-brown-fox-jumps-over-the-lazy"));
            yield return Row("no Latin letters", new BranchNameData("Додај дугме", "agent/7"));
        }
    }

    private static TestCaseData Row(string name, BranchNameData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
