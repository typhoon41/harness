using GMForce.AI.Harness.Host;

var builder = DistributedApplication.CreateBuilder(args);
builder.AddDockerComposeEnvironment("compose").WithDashboard(enabled: false).ConfigureComposeFile(DataVolume.Protect);

var claudeToken = builder.AddParameter("claude-oauth-token", secret: true);
var openAiKey = builder.AddParameter("openai-api-key", new NoValue(), secret: true);
var ticketsToken =builder.AddParameter("tickets-token", secret: true);
var gitHubToken = builder.AddParameter("github-token", secret: true);
var logsPassword = builder.AddParameter("logs-password", new GenerateParameterDefault { MinLength = 32, Special = false }, secret: true, persist: true);

// The harness does not wait for it: without its logs it still does its work.
builder.AddContainer(LogStore.Name, LogStore.Image, LogStore.Version)
    .WithArgs(LogStore.Arguments)
    .WithHttpEndpoint(port: LogStore.Port, targetPort: LogStore.Port)
    .WithVolume("harness-logs", LogStore.DataFolder)
    .WithEnvironment("httpAuth_username", LogStore.User)
    .WithEnvironment("httpAuth_password", logsPassword)
    .WithContainerRuntimeArgs(LogStore.RuntimeArguments)
    .PublishAsDockerComposeService((_, service) => LogStore.Restrict(service));

builder.AddDockerfile("harness", "..", "Deployment/Dockerfile")
    .WithHttpEndpoint(port: ServiceContainer.Port, targetPort: ServiceContainer.Port)
    .WithHttpHealthCheck("/healthz")
    .WithBindMount("../Configuration", ServiceContainer.SettingsFolder, isReadOnly: true)
    .WithVolume(DataVolume.Name,"/data/harness")
    .WithVolume("harness-mirror", "/data/mirror")
    .WithVolume("harness-agent", "/data/agent")
    .WithVolume("harness-claude", "/home/agent/.claude")
    .WithVolume("harness-codex", "/home/agent/.codex")
    .WithVolume("harness-codex-reader", "/home/reader/.codex")
    .WithEnvironment("Harness__Claude__OAuthToken", claudeToken)
    .WithEnvironment("Harness__Codex__ApiKey", openAiKey)
    .WithEnvironment("Harness__Tickets__Token", ticketsToken)
    .WithEnvironment("Harness__GitHub__Token", gitHubToken)
    .WithEnvironment("LOGS_PASSWORD", logsPassword)
    .WithContainerRuntimeArgs(ServiceContainer.RuntimeArguments)
    .PublishAsDockerComposeService((_, service) => ServiceContainer.Restrict(service));

builder.Build().Run();
