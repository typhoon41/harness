using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.AzureBoards;

internal sealed class AzureBoardsTicketSourceFixture
{
    [Test]
    public async Task PutMostUrgentTicketFirst()
    {
        using var boards = new FakedBoards((4, ""), (5, "3"), (6, "1"), (7, "3"));

        var tickets = await boards.Tickets().Flagged(TestContext.CurrentContext.CancellationToken);

        tickets.Select(ticket => $"{ticket.Identity.Id}: {ticket.Priority}").ToArray().ShouldEqual(["6: 1", "5: 3", "7: 3", "4: "]);
    }
}
