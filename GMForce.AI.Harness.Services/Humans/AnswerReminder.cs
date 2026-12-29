using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>The end of every message that asks a person something.</summary>
public class AnswerReminder(ITemplateLibrary templates)
{
    public string Text() => templates.Render("Comments/how-to-answer", new Dictionary<string, string>
    {
        ["approve"] = AnswerPrefix.Approve,
        ["change"] = AnswerPrefix.RequestChanges
    }).Trim();
}
