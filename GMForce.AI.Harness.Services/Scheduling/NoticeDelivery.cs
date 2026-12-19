using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs;

namespace GMForce.AI.Harness.Services.Scheduling;

/// <summary>Posts owed comments. A crash in between repeats the delivery, which the ticket source recognises by its key.</summary>
public class NoticeDelivery(ITicketSource tickets, ITicketRunRetrievalRepository runs, RunJournal journal)
{
    public async Task DeliverAll(CancellationToken cancellationToken)
    {
        foreach (var run in await runs.OwingNotice(cancellationToken))
        {
            if (run.State.Notice is { IsDelivered: false } notice)
            {
                await Deliver(run, notice, cancellationToken);
            }
        }
    }

    private async Task Deliver(TicketRun run, Notice notice, CancellationToken cancellationToken)
    {
        // A retried run owes a second notice, so the key also names the attempt's end.
        var key = $"{run.Id:N}-{run.State.FinishedAt?.ToUnixTimeSeconds()}";
        await tickets.Comment(run.State.Ticket.Id, key, notice.Text, cancellationToken);
        if (notice.RemovesFlag)
        {
            await tickets.RemoveFlag(run.State.Ticket.Id, cancellationToken);
        }

        run.Deliver();
        await journal.Save(run, cancellationToken);
    }
}
