using Autofac;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Git;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.GitHub;

public class GitHubModule(SettingsReader settings) : Module
{
    private const string TokenUser = "x-access-token";
    private readonly GitHubSettings _settings = settings.Read(GitHubSettings.Section, new GitHubSettingsValidator());

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        _ = builder.RegisterInstance(new GitCredential(TokenUser, _settings.Token));
        builder.SingleSelfRegistration<GitHubClient>();
        builder.DefaultInterfaceRegistration<GitHubPullRequests>();
        builder.DefaultInterfaceRegistration<GitHubCommitChecks>();
    }
}
