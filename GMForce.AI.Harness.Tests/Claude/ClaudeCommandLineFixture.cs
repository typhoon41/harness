using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Claude;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Claude;

internal sealed class ClaudeCommandLineFixture
{
    /// <remarks>A stage that forgets to allow them would judge or write without the rules of the plugins.</remarks>
    [Test]
    public void AllowRulesInEveryStage()
    {
        var command = CommandFor(Guid.NewGuid());

        Assert.That(command.Words.SkipWhile(word => word != "--allowedTools").ElementAt(1), Is.EqualTo("Read(./**),Skill,Read(~/.claude/plugins/**)"));
    }

    /// <remarks>Every process with the mark of an agent that has ended is stopped, and another reviewer of the run may still be reading.</remarks>
    [Test]
    public void MarkReviewersOfOneRunDifferently()
    {
        var runId = Guid.NewGuid();

        var marks = Enumerable.Range(1, 2).Select(_ => CommandFor(runId).Mark).Distinct().Count();

        marks.ShouldEqual(2);
    }

    private static AgentCommand CommandFor(Guid runId)
    {
        var profile = new AgentProfile("haiku", ClaudeProvider.ProviderName, "a-model", "low", ["Read(./**)"]);
        var request = new AgentRequest(runId, "worktree", AgentSession.Create(), profile, "Do it.", typeof(ReviewReport));
        return new ClaudeCommandLine(new HarnessSettings(), new ClaudeCredential()).For(request, new AnswerSchema(request.Answer), false);
    }
}
