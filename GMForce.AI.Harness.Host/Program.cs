using GMForce.AI.Harness.Host;

var builder = DistributedApplication.CreateBuilder(args);
builder.AddDockerComposeEnvironment("compose").WithDashboard(enabled: false);

var claudeToken = builder.AddParameter("claude-oauth-token", secret: true);
var azureToken = builder.AddParameter("azure-devops-token", secret: true);
var gitHubToken = builder.AddParameter("github-token", secret: true);

builder.AddDockerfile("harness", "..", "Deployment/Dockerfile")
    .WithHttpEndpoint(port: ServiceContainer.Port, targetPort: ServiceContainer.Port)
    .WithHttpHealthCheck("/healthz")
    .WithBindMount("../Configuration", ServiceContainer.SettingsFolder, isReadOnly: true)
    .WithVolume("harness-data", "/data/harness")
    .WithVolume("harness-mirror", "/data/mirror")
    .WithVolume("harness-agent", "/data/agent")
    .WithVolume("harness-claude", "/home/agent/.claude")
    .WithEnvironment("Harness__Claude__OAuthToken", claudeToken)
    .WithEnvironment("Harness__AzureBoards__Token", azureToken)
    .WithEnvironment("Harness__GitHub__Token", gitHubToken)
    .WithContainerRuntimeArgs(ServiceContainer.RuntimeArguments)
    .PublishAsDockerComposeService((_, service) => ServiceContainer.Restrict(service));

builder.Build().Run();
