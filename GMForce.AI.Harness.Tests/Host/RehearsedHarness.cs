using Autofac;
using Autofac.Extensions.DependencyInjection;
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

/// <summary>The real services and a real SQLite database, between a played board, Claude, repository and pull request page.</summary>
public sealed class RehearsedHarness : IAsyncDisposable
{
    private readonly string _folder;
    private readonly AutofacServiceProvider _services;

    public RehearsedHarness(params IEnumerable<KeyValuePair<string, string?>> settings)
        : this(Directory.CreateTempSubdirectory("harness-").FullName, settings)
    {
    }

    private RehearsedHarness(string folder, IEnumerable<KeyValuePair<string, string?>> settings)
    {
        _folder = folder;
        var builder = new ContainerBuilder();
        builder.Populate(new ServiceCollection().AddLogging()
            .AddDbContext<HarnessContext>(options => options.UseSqlite($"Data Source={Path.Combine(folder, "harness.db")};Pooling=False")));
        _ = builder.RegisterModule(new ServicesModule(new SettingsReader(SettingsValues.Example(settings))));
        _ = builder.RegisterModule<PersistenceModule>();
        _ = builder.RegisterModule(new PlayedOutsideModule(this));
        _services = new AutofacServiceProvider(builder.Build());
        using var scope = _services.CreateScope();
        scope.ServiceProvider.GetRequiredService<HarnessContext>().Database.Migrate();
    }

    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2030, 1, 1, 12, 0, 0, TimeSpan.Zero));

    public PlayedTicketSource Tickets { get; } = new();

    public PlayedClaude Claude { get; } = new();

    public PlayedWorkspace Workspace { get; } = new();

    public PlayedPullRequests PullRequests { get; } = new();

    public RunScheduler Scheduler => _services.GetRequiredService<RunScheduler>();

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    /// <summary>A second harness on the same database and clock, as after a restart of the container.</summary>
    public RehearsedHarness Restarted()
    {
        var result = new RehearsedHarness(_folder, []);
        result.Clock.SetUtcNow(Clock.GetUtcNow());
        return result;
    }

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
        Tickets.Put(ticket);
        await TakeFlagged();
        await WorkAll(Cancellation);
        await DeliverNotices();
    }

    public async ValueTask DisposeAsync() => await _services.DisposeAsync();

    private async Task Use<TService>(Func<TService, Task> action) where TService : notnull
    {
        await using var scope = _services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<TService>());
    }
}
