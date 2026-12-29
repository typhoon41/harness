using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Codex;
using GMForce.AI.Harness.Codex.Gateway;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Tests.Codex.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Codex;

internal sealed class CodexCommandLineFixture
{
    /// <remarks>Codex has no list of allowed tools, so only the user it runs as keeps a reviewer from changing what it judges.</remarks>
    [TestCaseSource(typeof(CodexUserSource), nameof(CodexUserSource.Cases))]
    public void ChooseUserByTools(CodexUserData data)
    {
        var command = CommandFor([.. data.Tools]);

        command.Account?.Home.ShouldEqual(data.Home);
    }

    [Test]
    public void KeepKeyFromAgent()
    {
        var command = CommandFor();

        Assert.That(command.Words.Concat(command.Variables.Values), Has.None.Contains(SettingsValues.Secret));
    }

    private static AgentCommand CommandFor(params IReadOnlyList<string> tools)
    {
        var profile = new AgentProfile("astra", CodexProvider.ProviderName, "a-model", "high", tools);
        var request = new AgentRequest(Guid.NewGuid(), "worktree", AgentSession.Create(), profile, "Do it.", typeof(ReviewReport));
        var workplace = new WorkplaceSettings { AgentHome = CodexUserSource.Agent, ReaderHome = CodexUserSource.Reader };
        using var pass = new GatewayPasses().Issue();
        return new CodexCommandLine(new CodexSettings { ApiKey = SettingsValues.Secret }, workplace).For(request, "answer.json", null, pass);
    }
}
