using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Runs.Stages;
using GMForce.AI.Harness.Services.Usage;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>Lets an agent try the ticket's demands on the test environment. The ticket may lose its flag by now, because it is merged.</summary>
public partial class TestingStage(
    ITicketSource tickets,
    IWorkspace workspace,
    PatientAgent agent,
    AgentSelection selection,
    AgentCatalogue catalogue,
    TestText texts,
    HumanGate gate,
    StageChain chain,
    ILogger<TestingStage> logger) : IStage
{
    public const string StageName = "Testing";

    public string Name => StageName;

    public async Task<StageOutcome> Execute(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (await tickets.Find(run.State.Ticket.Id, cancellationToken) is not { } ticket)
        {
            return new Withdraw("The ticket no longer exists, so nobody knows what to test.");
        }

        var tester = selection.For(run);
        var worktree = await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
        var request = new AgentRequest(run.Id, worktree.Folder, AgentSession.Create(), tester, texts.Prompt(run, ticket), typeof(TestReport));
        var answer = await agent.Ask(request, cancellationToken);
        run.Pay(answer.SessionCost);
        var report = (TestReport)answer.Content;
        LogReport(tester.Name, string.Join("\n", report.Tried), texts.Failures(report));
        run.Choose(selection.Settle(run, tester.Name, report.Choices, CodingStage.StageName));
        return Judge(run, tester.Name, report);
    }

    private StageOutcome Judge(TicketRun run, string tester, TestReport report)
    {
        if (report.WhyPerson() is { } reason)
        {
            return Ask(run, tester, reason, report);
        }

        if (report.Failures.Count == 0)
        {
            return new Advance(new Decision(tester, report.Verdict(), report.Summary));
        }

        run.FailTest();
        return run.State.FailedTests >= catalogue.MaximumRoundsOf(Name)
            ? Ask(run, tester, $"The change still fails after {run.State.FailedTests} attempts.", report)
            : new Rework(CodingStage.StageName, texts.Failures(report), $"{tester} says that {report.Verdict()}.");
    }

    private AskHuman Ask(TicketRun run, string tester, string reason, TestReport report) =>
        gate.Ask(run, tester, $"**{tester}**, who tested the change: {reason}\n\n{texts.Failures(report)}", chain.After(Name)[0]);

    [LoggerMessage(LogLevel.Information, "{Agent} tried:\n{Tried}\nIt says: {Failures}")]
    private partial void LogReport(string agent, string tried, string failures);
}
