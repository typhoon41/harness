using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Codex;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Tests.Codex.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Codex;

internal sealed class CodexTranscriptFixture
{
    private static readonly TokenPrice Price = new() { Input = 10, CachedInput = 1, Output = 50 };
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("codex-transcript-");

    [OneTimeTearDown]
    public void RemoveFolder() => _folder.Delete(true);

    [TestCaseSource(typeof(CodexTranscriptSource), nameof(CodexTranscriptSource.Cases))]
    public void ReadOutcome(CodexTranscriptData data)
    {
        var transcript = Transcript();
        _ = data.Lines.Select(transcript.Add).ToArray();

        var outcome = transcript.Outcome(data.IsRefused).Describe();

        outcome.ShouldEqual(data.Expected);
    }

    [Test]
    public void NameLoadedSkillsOnce()
    {
        var transcript = Transcript();
        _ = CodexSkillSource.Lines.Select(transcript.Add).ToArray();

        var skills = transcript.LoadedSkills;

        skills.ShouldEqual(["conventions:dotnet", "csharp"]);
    }

    private CodexTranscript Transcript() => new(new AnswerSchema(typeof(MissingDetail)), new LogContent(SettingsValues.Secret), Price,
        new CodexThread(Path.Combine(_folder.FullName, Guid.NewGuid().ToString())));
}
