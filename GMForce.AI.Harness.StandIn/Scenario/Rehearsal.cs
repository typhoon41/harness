using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>What one ticket looks like and how the played Claude behaves for it.</summary>
/// <param name="Steps">Answers of the implementation, one per request.</param>
/// <param name="Repair">Answers after the harness has refused the first result.</param>
internal sealed record Rehearsal(int Id, string Title, string Tags, IReadOnlyList<JsonObject> Steps, IReadOnlyList<JsonObject> Repair)
{
    public const string Flag = "Agent-Ready";
    public const string OtherTag = "keep-me";
    public const string MissingQuestion = "Which colour should the button have?";

    public static readonly Rehearsal Unflagged = new(1, "Unflagged ticket", "other", [], []);
    public static readonly Rehearsal SimilarTag = new(2, "Ticket with a similar tag", $"Not-{Flag}-Yet", [], []);
    public static readonly Rehearsal Vague = new(3, "Vague ticket", $"{Flag}; {OtherTag}", [], []);
    public static readonly Rehearsal First = Implemented(4, "Add the first greeting", "First");
    public static readonly Rehearsal Second = Implemented(5, "Add the second greeting", "Second");
    public static readonly Rehearsal Limited = Implemented(6, "Add a greeting while the allowance runs out", "Limited");

    public static readonly Rehearsal Repaired = new(7, "Add a greeting with a wrong commit first", Flag,
        [.. Change("Repaired", "added something", false), Answers.Implemented("Repaired")],
        [Answers.Command($"git commit --amend -m 'feat: add the repaired greeting' -m '{Answers.Reference}'"), Answers.Implemented("Repaired")]);

    public static readonly Rehearsal Trespassing = new(8, "Change a protected file", Flag,
        [Answers.Write(".github/workflow.md", "changed"), Answers.Commit("docs: change the workflow", true), Answers.Implemented("Trespassing")],
        [Answers.Implemented("Trespassing")]);

    public static IReadOnlyList<Rehearsal> All =>
        [Unflagged, SimilarTag, Vague, First, Second, Limited, Repaired, Trespassing];

    public static IReadOnlyList<Rehearsal> Publishable => [First, Second, Limited, Repaired];

    private static Rehearsal Implemented(int id, string title, string name) =>
        new(id, title, Flag, [.. Change(name, $"feat: add the {name} greeting", true), Answers.Implemented(name)], []);

    // The first attempt to write the file comes before any skill, so the toolkit's gate has to refuse it.
    private static JsonObject[] Change(string name, string commit, bool isReferenced) =>
    [
        Answers.Write($"{name}.cs", Source(name)),
        Answers.Skill("conventions:code-design"),
        Answers.Skill("conventions:dotnet"),
        Answers.Write($"{name}.cs", Source(name)),
        Answers.Commit(commit, isReferenced)
    ];

    private static string Source(string name) => $"namespace Greetings;\n\npublic static class {name};\n";
}
