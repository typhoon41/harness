using System.Net;
using System.Text.RegularExpressions;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

/// <summary>Azure Boards keeps long fields as HTML. A model reads the text as well without the markup.</summary>
public static partial class PlainText
{
    public static string Of(string html)
    {
        var withLinks = Links.Replace(html, "$2 ($1)");
        var withLines = LineEnds.Replace(ListItems.Replace(withLinks, "\n- "), "\n");
        var text = WebUtility.HtmlDecode(Tags.Replace(withLines, "")).Replace('\u00A0', ' ').ReplaceLineEndings("\n");
        return BlankLines.Replace(text, "\n\n").Trim();
    }

    [GeneratedRegex("""<a\s[^>]*href="([^"]*)"[^>]*>(.*?)</a>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex Links { get; }

    [GeneratedRegex("<li[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex ListItems { get; }

    [GeneratedRegex("<br[^>]*>|</(p|div|li|ul|ol|h[1-6]|tr|pre)>", RegexOptions.IgnoreCase)]
    private static partial Regex LineEnds { get; }

    [GeneratedRegex("</?[a-z][^>]*>|<!--.*?-->", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex Tags { get; }

    [GeneratedRegex(@"\n[ \t]*\n\s*\n")]
    private static partial Regex BlankLines { get; }
}
