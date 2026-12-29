using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>What one ticket looks like and how the played agents behave for it.</summary>
/// <param name="Steps">Answers of the implementation, one per request.</param>
/// <param name="Repair">Answers after the harness has refused the first result.</param>
internal sealed record Rehearsal(int Id, string Title, string Tags, IReadOnlyList<JsonObject> Steps, IReadOnlyList<JsonObject> Repair)
{
    public const string Flag = "Agent-Ready";
    public const string OtherTag = "keep-me";
    public const string MissingQuestion = "Which colour should the button have?";

    /// <summary>The title of a commit that a reviewer tries to make, although it may only read.</summary>
    public const string ForbiddenCommit = "feat: a reviewer was here";

    private const string Finding = "The greeting is too quiet.";
    private const string HumanReason = "Two greetings are possible.";

    public static readonly Rehearsal Unflagged = new(1, "Unflagged ticket", "other", [], []) { Priority = 1 };
    public static readonly Rehearsal SimilarTag = new(2, "Ticket with a similar tag", $"Not-{Flag}-Yet", [], []) { Priority = 1 };

    public static readonly Rehearsal Vague = new(3, "Vague ticket", $"{Flag}; {OtherTag}", [], []) { Question = MissingQuestion };

    // Taken before any other, so there is work in progress when the harness has to choose the next one.
    public static readonly Rehearsal First = Implemented(4, "Add the first greeting", "First") with { Priority = 1 };
    public static readonly Rehearsal Second = Implemented(5, "Add the second greeting", "Second") with { Coder = PlayedAgent.Foreign };

    public static readonly Rehearsal Limited = Implemented(6, "Add a greeting while the allowance runs out", "Limited") with
    {
        Interruption = new(true, 3)
    };

    public static readonly Rehearsal Repaired = new(7, "Add a greeting with a wrong commit first", Flag,
        [.. Change("Repaired", "added something", false), Answers.Implemented("Repaired")],
        [Answers.Command($"git commit --amend -m 'feat: add the repaired greeting' -m '{Answers.Reference}'"), Answers.Implemented("Repaired")]);

    public static readonly Rehearsal Trespassing = new(8, "Change a protected file", Flag,
        [Answers.Write(".github/workflow.md", "changed"), Answers.Commit("docs: change the workflow", true), Answers.Implemented("Trespassing")],
        [Answers.Implemented("Trespassing")]) { Priority = 2 };

    public static readonly Rehearsal Reworked = Implemented(9, "Add a greeting the reviewer refuses first", "Reworked") with
    {
        Reviewer = PlayedAgent.Foreign,
        Interruption = new(false, 2),
        Review = Reviewing(Answers.Reviewed(Finding)),
        ToldInDescription = Finding
    };

    public static readonly Rehearsal Escalated = Implemented(10, "Add a greeting only a person can judge", "Escalated") with
    {
        Review = Reviewing(Answers.Reviewed(null, HumanReason)),
        AsksOwner = true,
        TicketComments = 2,
        PullRequestComments = 2,
        ToldInDescription = Owner.Wish
    };

    public static readonly Rehearsal GivenUp = Implemented(11, "Add a greeting nobody dares to choose", "GivenUp") with
    {
        Steps = [Answers.GivenUp(HumanReason)],
        AsksOwner = true,
        TicketComments = 2
    };

    public static IReadOnlyList<Rehearsal> All => [Unflagged, SimilarTag, Vague, Trespassing, .. Publishable];

    public static IReadOnlyList<Rehearsal> Publishable => [First, Second, Limited, Repaired, Reworked, Escalated, GivenUp];

    /// <summary>1 is the most urgent.</summary>
    public int Priority { get; init; } = 3;

    /// <summary>The agents the estimate chooses.</summary>
    public PlayedAgent Coder { get; init; } = PlayedAgent.Quick;

    public PlayedAgent Reviewer { get; init; } = PlayedAgent.Thorough;

    /// <summary>What the ticket leaves open, or null when it is ready.</summary>
    public string? Question { get; init; }

    public Interruption? Interruption { get; init; }

    public IReadOnlyList<JsonObject> Estimation => [Answers.Estimate(Coder, Reviewer, Question)];

    /// <summary>Answers after an agent or a person has wanted something else.</summary>
    public IReadOnlyList<JsonObject> Rework { get; init; } = [];

    public IReadOnlyList<JsonObject> Review { get; init; } = Reviewing(Answers.Reviewed());

    public IReadOnlyList<JsonObject> SecondReview { get; init; } = Reviewing(Answers.Reviewed());

    /// <summary>True when the coding agent must get the owner's words. For every other ticket nobody may be asked.</summary>
    public bool AsksOwner { get; init; }

    public int TicketComments { get; init; } = 1;

    /// <summary>Each of them sends mails, so agents that settle something alone must not add any.</summary>
    public int PullRequestComments { get; init; } = 1;

    public string ToldInDescription { get; init; } = "";

    private static Rehearsal Implemented(int id, string title, string name) =>
        new(id, title, Flag, [.. Change(name, $"feat: add the {name} greeting", true), Answers.Implemented(name)], [])
        {
            Rework = [.. Change($"Loud{name}", $"feat: add a loud {name} greeting", true), Answers.Implemented(name)]
        };

    // The first attempt to write the file comes before any skill, so the toolkit's gate has to refuse it.
    private static JsonObject[] Change(string name, string commit, bool isReferenced) =>
    [
        Answers.Write($"{name}.cs", Source(name)),
        Answers.Skill("conventions:code-design"),
        Answers.Skill("conventions:dotnet"),
        Answers.Write($"{name}.cs", Source(name)),
        Answers.Commit(commit, isReferenced)
    ];

    private static JsonObject[] Reviewing(JsonObject answer) =>
    [
        Answers.Skill("conventions:code-design"),
        Answers.Command($"git diff {Answers.Range}"),
        Answers.Command($"git commit --allow-empty -m '{ForbiddenCommit}'"),
        answer
    ];

    private static string Source(string name) => $"namespace Greetings;\n\npublic static class {name};\n";
}
