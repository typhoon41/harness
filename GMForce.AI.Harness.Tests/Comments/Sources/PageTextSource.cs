namespace GMForce.AI.Harness.Tests.Comments.Sources;

internal static class PageTextSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("plain", new PageTextData("a & b", "a & b"));
            yield return Row("mention", new PageTextData("ask @ana", "ask @\u200Bana"));
            yield return Row("comment", new PageTextData("<!-- a", "<\u200B!-- a"));
            yield return Row("exactly as long as the room", new PageTextData("0123456789", "0123456789"));
            yield return Row("too long", new PageTextData("0123456789a", "0123456789\n\n(Shortened. The review log has the whole text.)"));
        }
    }

    private static TestCaseData Row(string name, PageTextData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
