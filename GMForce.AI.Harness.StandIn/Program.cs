using GMForce.AI.Harness.StandIn.Boards;
using GMForce.AI.Harness.StandIn.Claude;
using GMForce.AI.Harness.StandIn.Codex;
using GMForce.AI.Harness.StandIn.GitHub;
using GMForce.AI.Harness.StandIn.Scenario;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<Board>();
builder.Services.AddSingleton<PullRequests>();
builder.Services.AddSingleton<Conversations>();
builder.Services.AddSingleton<RemoteRepository>();
builder.Services.AddSingleton<BuildServer>();
builder.Services.AddSingleton<DeliveryVerdict>();
builder.Services.AddSingleton<PublicationVerdict>();
builder.Services.AddSingleton<Verdict>();

var application = builder.Build();
application.Services.GetRequiredService<RemoteRepository>().Create();
application.MapBoards();
application.MapJira();
application.MapClaude();
application.MapCodex();
application.MapGitHub();
application.MapGet("/test-environment/{greeting}", (string greeting, BuildServer builds) =>
    builds.IsLive(greeting) ? Results.Text(Work.Live) : Results.NotFound());
application.MapGet("/verdict", (Verdict verdict) => verdict.Read());
application.Run();
