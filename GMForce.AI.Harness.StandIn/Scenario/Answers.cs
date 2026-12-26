using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>Builds the content blocks the played Claude answers with. A relative file name is completed with the working folder.</summary>
internal static class Answers
{
    /// <summary>Stands for the reference the assignment asks for, which differs between trackers.</summary>
    public const string Reference = "TICKET-REFERENCE";

    private const string AnswerTool = "StructuredOutput";

    public static JsonObject Text(string text) => new() { ["type"] = "text", ["text"] = text };

    public static JsonObject Write(string file, string content) => Tool("Write", new JsonObject { ["file_path"] = file, ["content"] = content });

    public static JsonObject Skill(string name) => Tool("Skill", new JsonObject { ["skill"] = name });

    public static JsonObject Command(string command) =>
        Tool("Bash", new JsonObject { ["command"] = command, ["description"] = "Rehearsed command" });

    public static JsonObject Commit(string title, bool isReferenced) =>
        Command($"git add -A && git commit -m '{title}'{(isReferenced ? $" -m '{Reference}'" : "")}");

    public static JsonObject Implemented(string name) => Tool(AnswerTool, new JsonObject
    {
        ["completed"] = true,
        ["summary"] = $"Added {name}.",
        ["pullRequestTitle"] = $"feat: add the {name} greeting",
        ["pullRequestDescription"] = $"Adds the {name} greeting.",
        ["missing"] = new JsonArray()
    });

    public static JsonObject Readiness(string? question)
    {
        var missing = new JsonArray();
        if (question is not null)
        {
            missing.Add(new JsonObject { ["what"] = question, ["why"] = "Somebody would guess.", ["suggestion"] = "Blue." });
        }
        return Tool(AnswerTool, new JsonObject { ["ready"] = question is null, ["summary"] = "Rehearsed verdict.", ["missing"] = missing });
    }

    private static JsonObject Tool(string name, JsonObject input) => new() { ["type"] = "tool_use", ["name"] = name, ["input"] = input };
}
