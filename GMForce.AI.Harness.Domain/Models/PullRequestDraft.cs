namespace GMForce.AI.Harness.Domain.Models;

public record PullRequestDraft(string Title, string Description)
{
    public string Body(string reference) => $"{reference}\n\n{Description.Trim()}";

    public IEnumerable<string> Violations(ChangeRules rules)
    {
        if (!rules.AcceptsTitle(Title))
        {
            yield return $"The pull request title '{Title}' does not follow the commit convention.";
        }

        if (rules.ForbiddenTextIn($"{Title}\n{Description}") is { } forbidden)
        {
            yield return $"The pull request contains the forbidden text '{forbidden}'.";
        }
    }
}
