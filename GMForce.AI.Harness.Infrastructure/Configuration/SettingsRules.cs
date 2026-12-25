using System.Text.RegularExpressions;
using FluentValidation;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

public static class SettingsRules
{
    public static IRuleBuilderOptions<T, string> Required<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("is required.");

    public static IRuleBuilderOptions<T, IReadOnlyList<string>> Filled<T>(this IRuleBuilder<T, IReadOnlyList<string>> rule) =>
        rule.Must(values => values.Count > 0 && values.All(value => !string.IsNullOrWhiteSpace(value)))
            .WithMessage("needs at least one entry and no empty ones.");

    public static IRuleBuilderOptions<T, TimeSpan> Positive<T>(this IRuleBuilder<T, TimeSpan> rule) =>
        rule.GreaterThan(TimeSpan.Zero).WithMessage("must be longer than zero.");

    /// <summary>User information is refused, because a token inside an address would end up in logs.</summary>
    public static IRuleBuilderOptions<T, Uri?> PlainAddress<T>(this IRuleBuilder<T, Uri?> rule) =>
        rule.Must(address => address is { IsAbsoluteUri: true, UserInfo: "" })
            .WithMessage("must be a full address without a user name or token in it.");

    public static IRuleBuilderOptions<T, string> NamesTicket<T>(this IRuleBuilder<T, string> rule) =>
        rule.Must(pattern => pattern.Contains("{id}", StringComparison.Ordinal)).WithMessage("must contain {id}.");

    public static IRuleBuilderOptions<T, string> Pattern<T>(this IRuleBuilder<T, string> rule) =>
        rule.Must(IsPattern).WithMessage("must be a valid regular expression.");

    private static bool IsPattern(string pattern)
    {
        try
        {
            _ = new Regex(pattern);
            return pattern.Length > 0;
        }
        catch (RegexParseException)
        {
            return false;
        }
    }
}
