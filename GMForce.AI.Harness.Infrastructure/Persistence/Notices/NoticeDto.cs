using GMForce.AI.Harness.Domain.Models;
using GMForce.NDDD.Persistance;

namespace GMForce.AI.Harness.Infrastructure.Persistence.Notices;

public record NoticeDto : EntityDto
{
    public string Key { get; private set; } = "";
    public Guid RunId { get; private set; }
    public string Tracker { get; private set; } = "";
    public string TicketId { get; private set; } = "";
    public string Channel { get; private set; } = "";
    public string Text { get; private set; } = "";
    public bool RemovesFlag { get; private set; }

    public static NoticeDto MapFrom(Notice notice) => new()
    {
        Id = notice.Id,
        Key = notice.Key,
        RunId = notice.RunId,
        Tracker = notice.Tracker,
        TicketId = notice.TicketId,
        Channel = notice.Channel,
        Text = notice.Text,
        RemovesFlag = notice.RemovesFlag
    };

    public Notice MapToNotice() => new(Id, Key, RunId, Tracker, TicketId, Channel, Text, RemovesFlag);
}
