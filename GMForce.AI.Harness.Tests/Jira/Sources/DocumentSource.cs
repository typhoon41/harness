namespace GMForce.AI.Harness.Tests.Jira.Sources;

internal static class DocumentSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("marks", "**bold** and `code`",
                """[{"type":"paragraph","content":[{"type":"text","text":"bold","marks":[{"type":"strong"}]},{"type":"text","text":" and "},{"type":"text","text":"code","marks":[{"type":"code"}]}]}]""");
            yield return Row("code in bold keeps one mark", "**`code`**",
                """[{"type":"paragraph","content":[{"type":"text","text":"code","marks":[{"type":"code"}]}]}]""");
            yield return Row("bare address", "https://example.com/1",
                """[{"type":"paragraph","content":[{"type":"text","text":"https://example.com/1","marks":[{"type":"link","attrs":{"href":"https://example.com/1"}}]}]}]""");
            yield return Row("address Jira would refuse", "[file](src/button.ts)",
                """[{"type":"paragraph","content":[{"type":"text","text":"file"}]}]""");
            yield return Row("nested list", "- one\n  - two",
                """[{"type":"bulletList","content":[{"type":"listItem","content":[{"type":"paragraph","content":[{"type":"text","text":"one"}]},{"type":"bulletList","content":[{"type":"listItem","content":[{"type":"paragraph","content":[{"type":"text","text":"two"}]}]}]}]}]}]""");
            yield return Row("heading in a list", "1. # one",
                """[{"type":"orderedList","content":[{"type":"listItem","content":[{"type":"paragraph","content":[{"type":"text","text":"one"}]}]}]}]""");
            yield return Row("command output", "```\na < b\n\nc\n```",
                """[{"type":"codeBlock","content":[{"type":"text","text":"a < b\n\nc"}]}]""");
            yield return Row("heading, rule and quote", "## Title\n\n---\n\n> said",
                """[{"type":"heading","content":[{"type":"text","text":"Title"}],"attrs":{"level":2}},{"type":"rule"},{"type":"blockquote","content":[{"type":"paragraph","content":[{"type":"text","text":"said"}]}]}]""");
            yield return Row("HTML stays text", "<b>x</b>",
                """[{"type":"paragraph","content":[{"type":"text","text":"<b>x</b>"}]}]""");
        }
    }

    private static TestCaseData Row(string name, string markdown, string expected) =>
        new TestCaseData(new DocumentData(markdown, expected)).SetArgDisplayNames(name);
}
