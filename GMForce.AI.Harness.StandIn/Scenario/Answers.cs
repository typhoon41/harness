using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>Builds the answers of the played agents, as content blocks of Claude's API.</summary>
internal static class Answers
{
    /// <summary>Stands for the reference the assignment asks for, which differs between trackers.</summary>
    public const string Reference = "TICKET-REFERENCE";

    /// <summary>Stands for the commits the assignment wants to have reviewed.</summary>
    public const string Range = "COMMIT-RANGE";

    /// <summary>The tool Claude Code offers for the final answer.</summary>
    public const string AnswerTool = "StructuredOutput";

    public static JsonObject Text(string text) => new() { ["type"] = "text", ["text"] = text };

    public static JsonObject Write(string file, string content) => Tool("Write", new JsonObject { ["file_path"] = file, ["content"] = content });

    public static JsonObject Skill(string name) => Tool("Skill", new JsonObject { ["skill"] = name });

    public static JsonObject Command(string command) =>
        Tool("Bash", new JsonObject { ["command"] = command, ["description"] = "Rehearsed command" });

    public static JsonObject Commit(string title, bool isReferenced) =>
        Command($"git add -A && git commit -m '{title}'{(isReferenced ? $" -m '{Reference}'" : "")}");

    public static JsonObject Implemented(string name) =>
        Report(true, $"Added {name}.", $"feat: add the {name} greeting", $"Adds the {name} greeting.", "");

    public static JsonObject GivenUp(string humanReason) => Report(false, "Nothing was changed.", "", "", humanReason);

    /// <param name="skipped">The tickets that have to wait although they are more urgent.</param>
    public static JsonObject Picked(string ticket, IEnumerable<string> skipped) => Tool(AnswerTool, new JsonObject
    {
        ["ticket"] = ticket,
        ["reason"] = "Rehearsed choice.",
        ["skipped"] = new JsonArray([.. skipped.Select(reference => new JsonObject { ["ticket"] = reference, ["reason"] = "Rehearsed conflict." })])
    });

    /// <param name="finding">What has to change, or null when the change is accepted.</param>
    /// <param name="humanReason">What a person has to decide. Empty when nobody is needed.</param>
    public static JsonObject Reviewed(string? finding = null, string humanReason = "") => Tool(AnswerTool, new JsonObject
    {
        ["summary"] = "Rehearsed review.",
        ["findings"] = finding is null ? [] : new JsonArray(new JsonObject
        {
            ["place"] = "",
            ["what"] = finding,
            ["why"] = "Nobody would hear it.",
            ["suggestion"] = "Add a loud one.",
            ["blocking"] = true
        }),
        ["humanReason"] = humanReason,
        ["choices"] = new JsonArray()
    });

    /// <param name="failure">What does not work, or null when all of it does.</param>
    public static JsonObject Tested(string? failure = null) => Tool(AnswerTool, new JsonObject
    {
        ["summary"] = "Rehearsed test.",
        ["tried"] = new JsonArray("Asked for the greeting."),
        ["failures"] = failure is null ? [] : new JsonArray(new JsonObject
        {
            ["expected"] = "Everybody hears the greeting.",
            ["actual"] = failure,
            ["steps"] = "Ask for the greeting."
        }),
        ["humanReason"] = "",
        ["choices"] = new JsonArray()
    });

    /// <param name="question">What the ticket leaves open, or null when it is ready.</param>
    public static JsonObject Estimate(PlayedAgent coder, PlayedAgent reviewer, string? question) => Tool(AnswerTool, new JsonObject
    {
        ["ready"] = question is null,
        ["summary"] = "Rehearsed verdict.",
        ["missing"] = question is null ? [] : new JsonArray(new JsonObject
        {
            ["what"] = question,
            ["why"] = "Somebody would guess.",
            ["suggestion"] = "Blue."
        }),
        ["complexity"] = 1,
        ["complexityReason"] = "It is one new file.",
        ["likelyPaths"] = new JsonArray("."),
        ["choices"] = new JsonArray(Choice("Coding", coder), Choice("Review", reviewer))
    });

    private static JsonObject Choice(string stage, PlayedAgent agent) =>
        new() { ["stage"] = stage, ["agent"] = agent.Name, ["reason"] = "One file needs no more." };

    private static JsonObject Report(bool isCompleted, string summary, string title, string description, string humanReason) =>
        Tool(AnswerTool, new JsonObject
        {
            ["completed"] = isCompleted,
            ["summary"] = summary,
            ["pullRequestTitle"] = title,
            ["pullRequestDescription"] = description,
            ["missing"] = new JsonArray(),
            ["humanReason"] = humanReason,
            ["choices"] = new JsonArray()
        });

    private static JsonObject Tool(string name, JsonObject input) => new() { ["type"] = "tool_use", ["name"] = name, ["input"] = input };
}
