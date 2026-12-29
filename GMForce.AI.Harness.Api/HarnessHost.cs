using Autofac;
using GMForce.AI.Harness.Api.Security;
using GMForce.AI.Harness.Claude;
using GMForce.AI.Harness.Codex;
using GMForce.AI.Harness.GitHub;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.AzureBoards;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Delivery;
using GMForce.AI.Harness.Infrastructure.Errors;
using GMForce.AI.Harness.Infrastructure.Git;
using GMForce.AI.Harness.Infrastructure.Jira;
using GMForce.AI.Harness.Infrastructure.Persistence;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Infrastructure.Tickets;
using GMForce.AI.Harness.Services.Runs.Delivery;
using GMForce.AI.Harness.Services.Scheduling;
using GMForce.Bricks.Initialization.Injection;
using GMForce.Bricks.Initialization.Injection.Modules;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;

namespace GMForce.AI.Harness.Api;

internal static class HarnessHost
{
    private const string DatabaseFile = "harness.db";
    private static readonly string[] SettingsFileKeys = ["SettingsFile", "AgentsFile"];

    public static void ConfigureServices(WebApplicationBuilder builder)
    {
        foreach (var key in SettingsFileKeys)
        {
            if (builder.Configuration[key] is { Length: > 0 } file)
            {
                _ = builder.Configuration.AddJsonFile(file, optional: true);
            }
        }

        // Added again to keep winning over the files.
        _ = builder.Configuration.AddEnvironmentVariables();
        var folder = builder.Configuration[$"{WorkplaceSettings.Section}:{nameof(WorkplaceSettings.PrivateFolder)}"] ?? "";
        _ = builder.Services.AddDbContext<HarnessContext>(options => options.UseSqlite($"Data Source={Path.Combine(folder, DatabaseFile)}"));
        _ = builder.Services.AddMvc([], []);
        _ = builder.Services.AddHealthChecks();
        _ = builder.Services.AddHttpForwarder();
        _ = builder.Services.AddHostedService<Orchestrator>();
        // Whoever publishes the service terminates HTTPS in front of it.
        _ = builder.Services.PostConfigure<HttpsRedirectionOptions>(options => options.HttpsPort = null);
        // A comment or pull request must not be posted twice because the first answer got lost.
        _ = builder.Services.ConfigureAll<HttpStandardResilienceOptions>(options => options.Retry.DisableForUnsafeHttpMethods());
    }

    public static void ConfigureContainer(WebApplicationBuilder builder, ContainerBuilder container)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var settings = new SettingsReader(builder.Configuration);
        _ = container.RegisterModule(new ServicesModule(settings));
        _ = container.RegisterModule<PickupModule>();
        _ = container.RegisterModule<ReviewModule>();
        var agents = new AgentsModule(settings, new ClaudeProvider(), new CodexProvider());
        _ = container.RegisterModule(agents);
        _ = container.RegisterModule(new DeliveryModule(settings, agents.Process, new MergeAfterReview(), new AwaitHumanMerge()));
        _ = container.RegisterModule(new WorkspaceModule(settings));
        _ = container.RegisterModule(new TicketsModule(settings, new AzureBoardsConnection(), new JiraConnection()));
        _ = container.RegisterModule(new GitHubModule(settings));
        _ = container.RegisterModule<PersistenceModule>();
        _ = container.RegisterModule<FiltersModule>();
        _ = container.RegisterModule<ErrorsModule>();
        settings.Complete();
    }

    public static void ProtectPage(WebApplicationBuilder builder, WebApplication application)
    {
        _ = application.UseMiddleware<PageProtection>();
        _ = application.UseDefaultFiles();
        _ = application.UseStaticFiles();
    }

    public static void ConfigureApplication(WebApplicationBuilder builder, WebApplication application)
    {
        ArgumentNullException.ThrowIfNull(application);
        _ = application.MapHealthChecks("/healthz");
        foreach (var endpoint in application.Services.GetServices<IAgentEndpoint>())
        {
            endpoint.Map(application);
        }

        using var scope = application.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<DatabaseUpgrade>().Run();
    }
}
