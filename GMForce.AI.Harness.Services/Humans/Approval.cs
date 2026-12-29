using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Humans;

public class Approval : IAnswerKind
{
    public string Prefix => AnswerPrefix.Approve;

    public string Meaning => "approves";

    public string StageAfter(Question question) => question.ApprovedStage;
}
