using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Enumerations;

/// <summary>A system tickets come from. Its name is what the settings call it.</summary>
public class Tracker : Enumeration<int>
{
    private readonly Func<char, bool> _separatesLabels;

    private Tracker(int value, string displayName, Func<char, bool> separatesLabels) : base(value, displayName) =>
        _separatesLabels = separatesLabels;

    public static Tracker AzureBoards { get; } = new(1, "AzureBoards", character => character is ';' or ',');
    public static Tracker Jira { get; } = new(2, "Jira", char.IsWhiteSpace);

    public static IReadOnlyList<Tracker> All => [AzureBoards, Jira];

    public static Tracker From(int value) => All.Single(tracker => tracker.Value == value);

    public static Tracker? Named(string name) =>
        All.SingleOrDefault(tracker => string.Equals(tracker.DisplayName, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>False for text the tracker would read as several labels or as none.</summary>
    public bool IsSingleLabel(string label) => !string.IsNullOrWhiteSpace(label) && !label.Any(_separatesLabels);
}
