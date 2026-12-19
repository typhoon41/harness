using System.Text.RegularExpressions;
using Microsoft.Extensions.FileSystemGlobbing;

namespace GMForce.AI.Harness.Domain.Models;

/// <summary>What a change must satisfy before it may leave the harness.</summary>
public class ChangeRules(string titlePattern, IReadOnlyList<string> forbiddenTexts, IReadOnlyList<string> protectedPaths)
{
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(1);

    private readonly Regex _title = new(titlePattern, RegexOptions.CultureInvariant, MatchTimeout);

    public bool AcceptsTitle(string title) => _title.IsMatch(title);

    public string? ForbiddenTextIn(string text) =>
        forbiddenTexts.FirstOrDefault(forbidden => text.Contains(forbidden, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<string> ProtectedAmong(IEnumerable<string> paths)
    {
        var matcher = new Matcher(StringComparison.OrdinalIgnoreCase);
        matcher.AddIncludePatterns(protectedPaths);
        return paths.Where(path => matcher.Match(path).HasMatches);
    }
}
