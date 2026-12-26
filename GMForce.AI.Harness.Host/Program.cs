using GMForce.AI.Harness.Host;

var builder = DistributedApplication.CreateBuilder(args);
builder.AddDockerComposeEnvironment("compose").WithDashboard(enabled: false).ConfigureComposeFile(DataVolume.Protect);

var claudeToken = builder.AddParameter("claude-oauth-token", secret: true);
var ticketsToken = builder.AddParameter("tickets-token", secret: true);
var gitHubToken = builder.AddParameter("github-token", secret: true);

builder.AddDockerfile("harness", "..", "Deployment/Dockerfile")
    .WithHttpEndpoint(port: ServiceContainer.Port, targetPort: ServiceContainer.Port)
    .WithHttpHealthCheck("/healthz")
    .WithBindMount("../Configuration", ServiceContainer.SettingsFolder, isReadOnly: true)
    .WithVolume(DataVolume.Name,"/data/harness")
    .WithVolume("harness-mirror", "/data/mirror")
    .WithVolume("harness-agent", "/data/agent")
    .WithVolume("harness-claude", "/home/agent/.claude")
    .WithEnvironment("Harness__Claude__OAuthToken", claudeToken)
    .WithEnvironment("Harness__Tickets__Token", ticketsToken)
    .WithEnvironment("Harness__GitHub__Token", gitHubToken)
    .WithContainerRuntimeArgs(ServiceContainer.RuntimeArguments)
    .PublishAsDockerComposeService((_, service) => ServiceContainer.Restrict(service));

builder.Build().Run();
