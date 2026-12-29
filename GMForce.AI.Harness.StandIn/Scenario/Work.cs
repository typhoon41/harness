using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>The steps of the played agents that lead to an answer.</summary>
internal static class Work
{
    /// <summary>The title of a commit that a reviewer tries to make, although it may only read.</summary>
    public const string ForbiddenCommit = "feat: a reviewer was here";

    /// <summary>What the test environment says about a greeting it has.</summary>
    public const string Live = "This greeting is live.";

    public static JsonObject[] Adding(string greeting) => Adding(greeting, $"feat: add the {greeting} greeting");

    /// <remarks>The first attempt to write the file comes before any skill, so the toolkit's gate has to refuse it.</remarks>
    public static JsonObject[] Adding(string greeting, string commit, bool isReferenced = true) =>
    [
        Answers.Write($"{greeting}.cs", Source(greeting)),
        Answers.Skill("conventions:code-design"),
        Answers.Skill("conventions:dotnet"),
        Answers.Write($"{greeting}.cs", Source(greeting)),
        Answers.Commit(commit, isReferenced),
        Answers.Implemented(greeting)
    ];

    /// <summary>The harness has begun to merge the base branch, and somebody else has added the same file there.</summary>
    public static JsonObject[] KeepingOwn(string greeting) =>
    [
        Answers.Command($"git restore --ours {greeting}.cs && git add -A && git commit -m 'chore: merge the base branch' -m '{Answers.Reference}'"),
        Answers.Implemented(greeting)
    ];

    public static JsonObject[] Reviewing(JsonObject answer) =>
    [
        Answers.Skill("conventions:code-design"),
        Answers.Command($"git diff {Answers.Range}"),
        Answers.Command($"git commit --allow-empty -m '{ForbiddenCommit}'"),
        answer
    ];

    public static JsonObject[] Testing(string greeting, JsonObject answer) =>
    [
        Answers.Skill("conventions:testing"),
        Answers.Command($"curl --silent http://stand-in:8080/test-environment/{greeting}"),
        answer
    ];

    private static string Source(string greeting) => $"namespace Greetings;\n\npublic static class {greeting};\n";
}
