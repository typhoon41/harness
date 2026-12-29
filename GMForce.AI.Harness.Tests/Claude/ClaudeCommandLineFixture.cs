using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Claude;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Tests.Claude;

internal sealed class ClaudeCommandLineFixture
{
    /// <remarks>A stage that forgets to allow them would judge or write without the rules of the plugins.</remarks>
    [Test]
    public void AllowRulesInEveryStage()
    {
        var profile = new AgentProfile("haiku", ClaudeClient.ProviderName, "a-model", "low", ["Read(./**)"]);
        var request = new AgentRequest(Guid.NewGuid(), "worktree", AgentSession.Create(), profile, "Do it.", typeof(Estimate));

        var command = new ClaudeCommandLine(new HarnessSettings(), new ClaudeCredential()).For(request, new AnswerSchema(request.Answer), false);

        Assert.That(command.Words.SkipWhile(word => word != "--allowedTools").ElementAt(1), Is.EqualTo("Read(./**),Skill,Read(~/.claude/plugins/**)"));
    }
}
