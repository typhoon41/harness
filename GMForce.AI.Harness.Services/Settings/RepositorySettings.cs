using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Settings;

public partial class RepositorySettings
{
    private const int MaximumTitleLength = 40;

    public Uri? Url { get; init; }
    public string BaseBranch { get; init; } = "";
    public string BranchPattern { get; init; } = "";
    public string AuthorName { get; init; } = "";

    public string AuthorEmail { get; init; } = "";

    public string CommitPattern { get; init; } = "";
    public IReadOnlyList<string> ForbiddenCommitTexts { get; init; } = [];
    public IReadOnlyList<string> ProtectedPaths { get; init; } = [];
    public IReadOnlyList<string> SetupCommands { get; init; } = [];
    public IReadOnlyList<string> VerificationCommands { get; init; } = [];

    [SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "Branch names are lower case.")]
    public string BranchFor(TicketIdentity ticket)
    {
        var title = Separators.Replace(ticket.Title.ToLowerInvariant(), "-");
        var shortTitle = title[..Math.Min(title.Length, MaximumTitleLength)].Trim('-');
        return BranchPattern
            .Replace("{id}", Separators.Replace(ticket.Id, "-"), StringComparison.Ordinal)
            .Replace("{title}", shortTitle, StringComparison.Ordinal)
            .TrimEnd('-', '/');
    }

    public ChangeRules Rules() => new(CommitPattern, ForbiddenCommitTexts, ProtectedPaths);

    [GeneratedRegex("[^A-Za-z0-9]+")]
    private static partial Regex Separators { get; }
}
