using System.Text.Json.Nodes;
using Markdig.Syntax.Inlines;

namespace GMForce.AI.Harness.Infrastructure.Jira;

/// <summary>The text inside one block of a <see cref="JiraDocument"/>. Bold, code and the like are marks on pieces of text.</summary>
public static class JiraText
{
    private const string LinkMark = "link";

    public static JsonNode[] Of(ContainerInline? text) => text is null ? [] : [.. text.SelectMany(inline => Read(inline, []))];

    /// <summary>Jira refuses an empty piece of text.</summary>
    public static JsonNode[] Plain(string text) => text.Length == 0 ? [] : [Piece(text, [])];

    private static IEnumerable<JsonNode> Read(Inline inline, JsonObject[] marks) => inline switch
    {
        LiteralInline literal => Marked(literal.Content.ToString(), marks),
        // Jira allows no other mark but a link on code.
        CodeInline code => Marked(code.Content, [.. marks.Where(mark => mark["type"]?.ToString() == LinkMark), Mark("code")]),
        HtmlEntityInline entity => Marked(entity.Transcoded.ToString(), marks),
        AutolinkInline link => Marked(link.Url, [.. marks, .. LinkTo(link.Url)]),
        LineBreakInline { IsHard: true } => [new JsonObject { ["type"] = "hardBreak" }],
        LineBreakInline => Marked(" ", marks),
        LinkInline link => link.SelectMany(child => Read(child, [.. marks, .. LinkTo(link.Url)])),
        EmphasisInline emphasis => emphasis.SelectMany(child => Read(child, WithMark(marks, emphasis.DelimiterCount > 1 ? "strong" : "em"))),
        ContainerInline container => container.SelectMany(child => Read(child, marks)),
        _ => Marked(inline.ToString() ?? "", marks)
    };

    private static IEnumerable<JsonNode> Marked(string text, JsonObject[] marks) => text.Length == 0 ? [] : [Piece(text, marks)];

    private static JsonObject Piece(string text, JsonObject[] marks)
    {
        var result = new JsonObject { ["type"] = "text", ["text"] = text };
        if (marks.Length > 0)
        {
            result["marks"] = new JsonArray([.. marks.Select(mark => mark.DeepClone())]);
        }
        return result;
    }

    private static JsonObject[] WithMark(JsonObject[] marks, string type) =>
        marks.Any(mark => mark["type"]?.ToString() == type) ? marks : [.. marks, Mark(type)];

    private static JsonObject Mark(string type) => new() { ["type"] = type };

    private static JsonObject[] LinkTo(string? address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var link) && (link.Scheme == Uri.UriSchemeHttps || link.Scheme == Uri.UriSchemeHttp)
            ? [new JsonObject { ["type"] = LinkMark, ["attrs"] = new JsonObject { ["href"] = link.AbsoluteUri } }]
            : [];
}
