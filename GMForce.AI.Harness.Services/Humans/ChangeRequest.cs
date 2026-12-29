using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Stages;

namespace GMForce.AI.Harness.Services.Humans;

public class ChangeRequest : IAnswerKind
{
    public string Prefix => AnswerPrefix.RequestChanges;

    public string Meaning => "wants changes";

    public string StageAfter(Question question) => CodingStage.StageName;
}
