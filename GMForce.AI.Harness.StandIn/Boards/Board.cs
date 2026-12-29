using System.Collections.Concurrent;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Boards;

internal sealed class Board(IConfiguration configuration, TimeProvider clock)
{
    public const string JiraProject = "PLAY";
    private const string Jira = "Jira";
    private readonly ConcurrentDictionary<int, PlayedWorkItem> _items = new(Rehearsal.All.ToDictionary(
        rehearsal => rehearsal.Id, rehearsal => new PlayedWorkItem(rehearsal.Id, rehearsal.Title, rehearsal.Tags, rehearsal.Priority, 1, [])));

    private bool IsJira => configuration["TicketSource"] == Jira;

    /// <summary>What the tracker under test calls the ticket.</summary>
    public string NameOf(Rehearsal rehearsal) => IsJira ? $"{JiraProject}-{rehearsal.Id}" : $"{rehearsal.Id}";

    /// <summary>How commits and pull requests have to mention the ticket.</summary>
    public string ReferenceTo(Rehearsal rehearsal) => IsJira ? NameOf(rehearsal) : $"AB#{rehearsal.Id}";

    /// <summary>Like the real tag search, this also finds longer tags that contain the words.</summary>
    public IEnumerable<PlayedWorkItem> Tagged(string words) =>
        _items.Values.Where(item => item.Tags.Contains(words, StringComparison.OrdinalIgnoreCase)).OrderBy(item => item.Id);

    public PlayedWorkItem? Find(int id) => _items.GetValueOrDefault(id);

    public void Comment(int id, string text)
    {
        var comment = new PlayedComment(clock.GetUtcNow(), text);
        Change(id, item => item with { Comments = [.. item.Comments, comment] });
    }

    public bool TryTag(int id, int revision, string tags)
    {
        if (Find(id)?.Revision != revision)
        {
            return false;
        }
        Change(id, item => item with { Tags = tags });
        return true;
    }

    public void Untag(int id, string tag) => Change(id, item => item.Without(tag));

    private void Change(int id, Func<PlayedWorkItem, PlayedWorkItem> change) =>
        _items.AddOrUpdate(id, _ => throw new KeyNotFoundException(), (_, item) => change(item) with { Revision = item.Revision + 1 });
}
