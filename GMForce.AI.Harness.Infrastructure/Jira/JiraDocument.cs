using System.Text.Json.Nodes;
using Markdig;
using Markdig.Syntax;

namespace GMForce.AI.Harness.Infrastructure.Jira;

/// <summary>
/// Turns Markdown into the document format of Jira's comments. Jira refuses a whole comment for one block in a place it does
/// not allow, so inside lists and quotes everything but paragraphs, lists and code becomes a paragraph.
/// </summary>
public static class JiraDocument
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().DisableHtml().UseAutoLinks().Build();

    public static JsonObject From(string markdown) => new()
    {
        ["version"] = 1,
        ["type"] = "doc",
        ["content"] = new JsonArray([.. Markdown.Parse(markdown, Pipeline).Select(Outer)])
    };

    private static JsonNode Outer(Block block) => block switch
    {
        HeadingBlock heading when heading.Inline?.FirstChild is not null =>
            Node("heading", JiraText.Of(heading.Inline), new JsonObject { ["level"] = heading.Level }),
        QuoteBlock quote when quote.Count > 0 => Node("blockquote", [.. quote.SelectMany(Inner)]),
        ThematicBreakBlock => new JsonObject { ["type"] = "rule" },
        _ => Inner(block).FirstOrDefault() ?? Paragraph([])
    };

    private static IEnumerable<JsonNode> Inner(Block block) => block switch
    {
        ListBlock list => [Node(list.IsOrdered ? "orderedList" : "bulletList", [.. list.OfType<ListItemBlock>().Select(Item)])],
        CodeBlock code => [Node("codeBlock", JiraText.Plain(code.Lines.ToString()))],
        LeafBlock leaf => [Paragraph(JiraText.Of(leaf.Inline))],
        ContainerBlock container => container.SelectMany(Inner),
        _ => []
    };

    /// <summary>An item has to start with a paragraph.</summary>
    private static JsonNode Item(ListItemBlock item)
    {
        JsonNode[] content = [.. item.SelectMany(Inner)];
        return Node("listItem", content is [var first, ..] && first["type"]?.ToString() == "paragraph" ? content : [Paragraph([]), .. content]);
    }

    private static JsonObject Paragraph(JsonNode[] content) => Node("paragraph", content);

    private static JsonObject Node(string type, JsonNode[] content, JsonObject? attributes = null)
    {
        var result = new JsonObject { ["type"] = type, ["content"] = new JsonArray(content) };
        if (attributes is not null)
        {
            result["attrs"] = attributes;
        }
        return result;
    }
}
