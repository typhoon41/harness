using System.Globalization;
using System.Text.Json;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

/// <summary>A work item as Azure Boards returns it.</summary>
public class WorkItem(JsonElement content, AzureBoardsSettings settings, TicketSettings tickets)
{
    private const string TagsField = "System.Tags";
    private const string StateField = "System.State";
    private const string TitleField = "System.Title";
    private const string PriorityField = "Microsoft.VSTS.Common.Priority";

    public string Id { get; } = content.GetProperty("id").GetInt32().ToString(CultureInfo.InvariantCulture);

    public int Revision { get; } = content.GetProperty("rev").GetInt32();

    public bool HasTag() => Tags().Any(tickets.IsReadyLabel);

    public bool IsFlagged() => HasTag() && !settings.IgnoredStates.Contains(Field(StateField), StringComparer.OrdinalIgnoreCase);

    public string TagsWithoutFlag() => string.Join("; ", Tags().Where(tag => !tickets.IsReadyLabel(tag)));

    public Ticket ToTicket(CommentThread comments) => new(Identity(), IsFlagged(),
    [
        .. settings.TextFields.Select(field => new TicketSection(field.Split('.')[^1], PlainText.Of(Field(field))))
            .Where(section => section.Text.Length > 0),
        .. comments.Sections()
    ])
    {
        Priority = Field(PriorityField)
    };

    private TicketIdentity Identity() => new(Id, settings.ReferencePattern.Replace("{id}", Id, StringComparison.Ordinal), Field(TitleField),
        new Uri($"{settings.Url?.AbsoluteUri.TrimEnd('/')}/{Uri.EscapeDataString(settings.Project)}/_workitems/edit/{Id}"))
    {
        Tracker = AzureBoardsConnection.TrackerName
    };

    private string[] Tags() =>
        Field(TagsField).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private string Field(string name) =>
        content.GetProperty("fields").TryGetProperty(name, out var value) ? value.ToString() : "";
}
