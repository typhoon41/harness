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

    /// <summary>The build server refuses a commit with this title.</summary>
    public const string UnbuildableCommit = "feat: add a greeting nobody can build";

    /// <summary>Somebody else adds the file of this greeting as soon as its pull request is open.</summary>
    public const string CollidingGreeting = "Colliding";

    /// <summary>What the second pull request of the faulty greeting says about itself.</summary>
    public const string MendedChange = $"Adds the {MendedGreeting} greeting.";

    private const string MendedGreeting = "Mended";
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

    public static readonly Rehearsal Repaired = Implemented(7, "Add a greeting with a wrong commit first", "Repaired") with
    {
        Steps = Work.Adding("Repaired", "added something", false),
        Repair = [Answers.Command($"git commit --amend -m 'feat: add the repaired greeting' -m '{Answers.Reference}'"), Answers.Implemented("Repaired")]
    };

    public static readonly Rehearsal Trespassing = new(8, "Change a protected file", Flag,
        [Answers.Write(".github/workflow.md", "changed"), Answers.Commit("docs: change the workflow", true), Answers.Implemented("Trespassing")],
        [Answers.Implemented("Trespassing")]) { Priority = 2 };

    public static readonly Rehearsal Reworked = Implemented(9, "Add a greeting the reviewer refuses first", "Reworked") with
    {
        Reviewer = PlayedAgent.Foreign,
        Interruption = new(false, 2),
        Review = Work.Reviewing(Answers.Reviewed(Finding)),
        ToldInDescription = Finding
    };

    public static readonly Rehearsal Escalated = Implemented(10, "Add a greeting only a person can judge", "Escalated") with
    {
        Review = Work.Reviewing(Answers.Reviewed(null, HumanReason)),
        AsksOwner = true,
        TicketQuestions = 1,
        PullRequestQuestions = 1,
        ToldInDescription = Owner.Wish
    };

    public static readonly Rehearsal GivenUp = Implemented(11, "Add a greeting nobody dares to choose", "GivenUp") with
    {
        Steps = [Answers.GivenUp(HumanReason)],
        AsksOwner = true,
        TicketQuestions = 1,
        Test = Work.Testing("LoudGivenUp", Answers.Tested())
    };

    public static readonly Rehearsal Colliding = Implemented(12, "Add a greeting somebody else adds too", CollidingGreeting) with
    {
        Rework = Work.KeepingOwn(CollidingGreeting)
    };

    /// <summary>Its first commit breaks the build. Once that is solved and merged, it fails on the test environment.</summary>
    public static readonly Rehearsal Faulty = Implemented(13, "Add a greeting that does not work at first", "Faulty") with
    {
        Steps = Work.Adding("Faulty", UnbuildableCommit),
        Test = Work.Testing("Faulty", Answers.Tested("Nobody can hear it.")),
        FollowUp = Work.Adding(MendedGreeting),
        SecondTest = Work.Testing(MendedGreeting, Answers.Tested()),
        PullRequests = 2
    };

    public static IReadOnlyList<Rehearsal> All => [Unflagged, SimilarTag, Vague, Trespassing, .. Publishable];

    public static IReadOnlyList<Rehearsal> Publishable => [First, Second, Limited, Repaired, Reworked, Escalated, GivenUp, Colliding, Faulty];

    /// <summary>1 is the most urgent.</summary>
    public int Priority { get; init; } = 3;

    /// <summary>The agents the estimate chooses.</summary>
    public PlayedAgent Coder { get; init; } = PlayedAgent.Quick;

    public PlayedAgent Reviewer { get; init; } = PlayedAgent.Thorough;

    /// <summary>What the ticket leaves open, or null when it is ready.</summary>
    public string? Question { get; init; }

    public Interruption? Interruption { get; init; }

    public IReadOnlyList<JsonObject> Estimation => [Answers.Estimate(Coder, Reviewer, Question)];

    /// <summary>Answers after an agent, a person or the build server has wanted something else.</summary>
    public IReadOnlyList<JsonObject> Rework { get; init; } = [];

    /// <summary>Answers after the merged change has failed its test.</summary>
    public IReadOnlyList<JsonObject> FollowUp { get; init; } = [];

    public IReadOnlyList<JsonObject> Review { get; init; } = Work.Reviewing(Answers.Reviewed());

    public IReadOnlyList<JsonObject> SecondReview { get; init; } = Work.Reviewing(Answers.Reviewed());

    public IReadOnlyList<JsonObject> Test { get; init; } = [];

    public IReadOnlyList<JsonObject> SecondTest { get; init; } = [];

    /// <summary>True when the coding agent must get the owner's words. For every other ticket nobody may be asked.</summary>
    public bool AsksOwner { get; init; }

    public int TicketQuestions { get; init; }

    public int PullRequestQuestions { get; init; }

    /// <summary>How many it takes until the change works.</summary>
    public int PullRequests { get; init; } = 1;

    public string ToldInDescription { get; init; } = "";

    private static Rehearsal Implemented(int id, string title, string greeting) => new(id, title, Flag, Work.Adding(greeting), [])
    {
        Rework = [.. Work.Adding($"Loud{greeting}").SkipLast(1), Answers.Implemented(greeting)],
        Test = Work.Testing(greeting, Answers.Tested())
    };
}
