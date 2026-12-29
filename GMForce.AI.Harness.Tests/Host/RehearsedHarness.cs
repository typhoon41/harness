using System.Collections.Concurrent;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Persistence;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Scheduling;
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
        var builder = new ContainerBuilder();
        builder.Populate(new ServiceCollection().AddLogging()
            .AddDbContext<HarnessContext>(options => options.UseSqlite($"Data Source={Path.Combine(folder.FullName, "harness.db")};Pooling=False")));
        _ = builder.RegisterModule(new ServicesModule(new SettingsReader(SettingsValues.Example(settings))));
        _ = builder.RegisterModule<PersistenceModule>();
        _ = builder.RegisterModule(new FakedOutsideModule(this));
        _services = new AutofacServiceProvider(builder.Build());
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

    public IPullRequestPublisher PullRequests { get; } = FakedPullRequests.Accepting();

    public RunScheduler Scheduler => _services.GetRequiredService<RunScheduler>();

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    /// <summary>A second harness on the same database and clock, as after a restart of the container.</summary>
    public RehearsedHarness Restarted() => RestartedOn(Tracker);

    /// <summary>Like <see cref="Restarted"/>, after somebody changed the ticket source in the settings.</summary>
    public RehearsedHarness RestartedOn(ActiveTracker tracker)
    {
        var result = new RehearsedHarness(_folder, false, tracker, []);
        result.Clock.SetUtcNow(Clock.GetUtcNow());
        return result;
    }

    public void Put(Ticket ticket) => Board[ticket.Identity.Id] = ticket;

    public Task TakeFlagged() => Use<TicketIntake>(intake => intake.TakeFlagged(Cancellation));

    public Task DeliverNotices() => Use<NoticeDelivery>(delivery => delivery.DeliverAll(Cancellation));

    public Task Control(Func<IRunControl, Task> action) => Use(action);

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
