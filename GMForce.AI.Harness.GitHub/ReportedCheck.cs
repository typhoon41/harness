using System.Text.Json;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.GitHub;

/// <summary>Reads what a build server has told GitHub. It can report a check or an older commit status, and the page shows both alike.</summary>
internal static class ReportedCheck
{
    private const string Success = "success";
    private static readonly string[] Harmless = [Success, "neutral", "skipped"];

    public static CommitCheck OfRun(JsonElement run)
    {
        var isFinished = run.Text("status") == "completed";
        var conclusion = run.Text("conclusion");
        return new CommitCheck(run.Text("name"), isFinished, conclusion == Success, isFinished && !Harmless.Contains(conclusion),
            run.TryGetProperty("output", out var output) ? $"{output.Text("title")} {output.Text("summary")}".Trim() : "", run.Text("html_url"));
    }

    public static CommitCheck OfStatus(JsonElement status)
    {
        var state = status.Text("state");
        var isFinished = state != "pending";
        return new CommitCheck(status.Text("context"), isFinished, state == Success, isFinished && state != Success,
            status.Text("description"), status.Text("target_url"));
    }
}
