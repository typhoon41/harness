using System.Diagnostics.CodeAnalysis;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Pickup;
using GMForce.AI.Harness.Services.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Scheduling;

public partial class Orchestrator(
    IServiceScopeFactory scopes,
    RunScheduler scheduler,
    OrchestratorCondition condition,
    HarnessSettings settings,
    TimeProvider clock,
    ILogger<Orchestrator> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Verify(stoppingToken);
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Poll(stoppingToken);
                await scheduler.Fill(stoppingToken);
                await scheduler.WaitForChange(settings.PollInterval, stoppingToken);
            }
        }
        finally
        {
            await scheduler.Drain();
        }
    }

    private async Task Verify(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        foreach (var check in scope.ServiceProvider.GetServices<IStartupCheck>())
        {
            await check.Verify(cancellationToken);
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "The tickets or pull requests can be unreachable for a while. The status page shows it and the next poll tries again.")]
    private async Task Poll(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<NoticeDelivery>().DeliverAll(cancellationToken);
            await scope.ServiceProvider.GetRequiredService<AnswerIntake>().TakeAnswers(cancellationToken);
            // Looking for a ticket can take a while, so whatever a person has released starts before it.
            await scheduler.Fill(cancellationToken);
            await scope.ServiceProvider.GetRequiredService<TicketPickup>().TakeNext(cancellationToken);
            condition.Succeed(clock.GetUtcNow());
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogPollFailure(exception);
            condition.Fail("The tickets or pull requests could not be read or updated. The harness log has the details.");
        }
    }

    [LoggerMessage(LogLevel.Error, "Polling the tickets and pull requests failed")]
    private partial void LogPollFailure(Exception exception);
}
