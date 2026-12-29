namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Rounds">Oldest first.</param>
public record ReviewHistory(IReadOnlyList<ReviewRound> Rounds)
{
    public static ReviewHistory None => new([]);

    public ReviewRound? Latest() => Rounds.Count > 0 ? Rounds[^1] : null;

    /// <summary>The rounds the agents had among themselves. A person's answer starts the count again.</summary>
    public int WithoutPerson() => Rounds.Reverse().TakeWhile(round => round.Answer is null).Count();

    public ReviewHistory Add(ReviewRound round) => new([.. Rounds, round]);

    /// <summary>Nothing happens before the first round, because the first version of a change replies to nobody.</summary>
    public ReviewHistory WithReply(string reply) => ChangeLatest(round => round with { Reply = reply });

    public ReviewHistory WithAnswer(PersonAnswer answer) => ChangeLatest(round => round with { Answer = answer });

    private ReviewHistory ChangeLatest(Func<ReviewRound, ReviewRound> change) =>
        Latest() is { } latest ? new([.. Rounds.SkipLast(1), change(latest)]) : this;
}
