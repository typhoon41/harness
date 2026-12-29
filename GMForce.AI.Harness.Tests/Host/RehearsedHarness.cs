using System.Collections.Concurrent;
using Autofac.Extensions.DependencyInjection;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Persistence;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Pickup;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Scheduling;
using GMForce.NDDD.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>The real services and a real SQLite database, between a faked board, agent, repository and pull request page.</summary>
internal sealed class RehearsedHarness : IAsyncDisposable
{
    private readonly DirectoryInfo _folder;
    private readonly bool _ownsFolder;
    private readonly AutofacServiceProvider _services;

    public RehearsedHarness(params IEnumerable<KeyValuePair<string, string?>> settings)
        : this(Directory.CreateTempSubdirectory("harness-"), true, Trackers.AzureBoards, settings)
    {
    }

    private RehearsedHarness(DirectoryInfo folder, bool ownsFolder, ActiveTracker tracker, IEnumerable<KeyValuePair<string, string?>> settings)
    {
        _folder = folder;
        _ownsFolder = ownsFolder;
        Tracker = tracker;
        Tickets = FakedTickets.On(Board);
        _services = RehearsedServices.For(this, Path.Combine(folder.FullName, "harness.db"), settings);
        using var scope = _services.CreateScope();
        scope.ServiceProvider.GetRequiredService<HarnessContext>().Database.Migrate();
    }

    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2030, 1, 1, 12, 0, 0, TimeSpan.Zero));

    public ActiveTracker Tracker { get; }

    /// <summary>The tickets as people see them, by id.</summary>
    public ConcurrentDictionary<string, Ticket> Board { get; } = new();

    public ITicketSource Tickets { get; }

    public IAgentClient Agent { get; } = FakedAgent.Willing();

    public IWorkspace Workspace { get; } = FakedWorkspace.Healthy();

    public IPullRequests PullRequests { get; } = FakedPullRequests.Accepting();

    public ICommitChecks Checks { get; } = FakedChecks.Green();

    /// <summary>Has one file per stage and one with the decisions, written by the shipped logging settings.</summary>
    public string LogFolder => Path.Combine(_folder.FullName, "logs");

    public RunScheduler Scheduler => _services.GetRequiredService<RunScheduler>();

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    /// <summary>A second harness on the same database and clock, as after a restart of the container.</summary>
    public RehearsedHarness Restarted(params IEnumerable<KeyValuePair<string, string?>> settings) => RestartedOn(Tracker, settings);

    /// <summary>Like <see cref="Restarted"/>, after somebody changed the ticket source in the settings.</summary>
    public RehearsedHarness RestartedOn(ActiveTracker tracker, params IEnumerable<KeyValuePair<string, string?>> settings)
    {
        var result = new RehearsedHarness(_folder, false, tracker, settings);
        result.Clock.SetUtcNow(Clock.GetUtcNow());
        return result;
    }

    public void Put(Ticket ticket) => Board[ticket.Identity.Id] = ticket;

    /// <summary>Looks once for a ticket, and takes one at most.</summary>
    public Task TakeFlagged() => Use<TicketPickup>(pickup => pickup.TakeNext(Cancellation));

    public Task TakeAnswers() => Use<AnswerIntake>(intake => intake.TakeAnswers(Cancellation));

    /// <summary>The usage allowance runs out in the work on something else.</summary>
    public Task SpendAllowance(TimeSpan pause) => Use<IAllowance>(allowance => allowance.Close(Clock.GetUtcNow() + pause, Cancellation));

    /// <summary>Puts runs into the database, as an earlier start has left them.</summary>
    public async Task Store(params IEnumerable<TicketRun> runs)
    {
        await using var scope = _services.CreateAsyncScope();
        var changes = scope.ServiceProvider.GetRequiredService<ITicketRunModificationRepository>();
        foreach (var run in runs)
        {
            changes.Add(run);
        }

        _ = await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(Cancellation);
    }

    public Task DeliverNotices() => Use<NoticeDelivery>(delivery => delivery.DeliverAll(Cancellation));

    public Task Control(Func<IRunControl, Task> action) => Use(action);

    /// <summary>What the status page shows.</summary>
    public async Task<Overview> Observe()
    {
        await using var scope = _services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IRunObserver>().Observe(Cancellation);
    }

    public async Task<IReadOnlyList<TicketRun>> Runs()
    {
        await using var scope = _services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ITicketRunRetrievalRepository>().Recent(10, Cancellation);
    }

    /// <summary>Works on every unfinished run to its end, one after another.</summary>
    public async Task WorkAll(CancellationToken cancellationToken)
    {
        await using var scope = _services.CreateAsyncScope();
        foreach (var run in await scope.ServiceProvider.GetRequiredService<ITicketRunRetrievalRepository>().Unfinished(cancellationToken))
        {
            await Use<RunPipeline>(pipeline => pipeline.Process(run, cancellationToken));
        }
    }

    /// <summary>One whole pass over a ticket: take it, work on it, tell the board.</summary>
    public async Task Handle(Ticket ticket)
    {
        Put(ticket);
        await TakeFlagged();
        await WorkAll(Cancellation);
        await DeliverNotices();
    }

    /// <summary>What happens after people have written something: read it, work on, tell the pages.</summary>
    public async Task Continue()
    {
        await TakeAnswers();
        await WorkAll(Cancellation);
        await DeliverNotices();
    }

    /// <summary>Moves the faked clock on until the work has passed every pause.</summary>
    public async Task Pass(Task work)
    {
        while (await Task.WhenAny(work, Task.Delay(5, Cancellation)) != work)
        {
            Clock.Advance(TimeSpan.FromMinutes(1));
        }
        await work;
    }

    public async ValueTask DisposeAsync()
    {
        await _services.DisposeAsync();
        if (_ownsFolder)
        {
            _folder.Delete(true);
        }
    }

    private async Task Use<TService>(Func<TService, Task> action) where TService : notnull
    {
        await using var scope = _services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<TService>());
    }
}
