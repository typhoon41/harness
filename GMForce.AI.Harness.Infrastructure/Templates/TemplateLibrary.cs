using System.Text.RegularExpressions;
using GMForce.AI.Harness.Domain.Contracts;

namespace GMForce.AI.Harness.Infrastructure.Templates;

/// <summary>Reads prompts and comment texts from Markdown files. A file in the replacement folder wins over the one shipped.</summary>
public partial class TemplateLibrary(TemplateSettings settings) : ITemplateLibrary
{
    private static readonly string Shipped = Path.Combine(AppContext.BaseDirectory, "Prompts");

    public string Render(string name, IReadOnlyDictionary<string, string> values) =>
        Placeholder.Replace(File.ReadAllText(Locate($"{name}.md")), match => values.TryGetValue(match.Groups["name"].Value, out var value)
            ? value
            : throw new InvalidOperationException($"The template '{name}' uses the unknown placeholder {match.Value}."));

    private string Locate(string file)
    {
        var replacement = Path.Combine(settings.ReplacementFolder, file);
        return settings.ReplacementFolder.Length > 0 && File.Exists(replacement) ? replacement : Path.Combine(Shipped, file);
    }

    [GeneratedRegex(@"\{\{(?<name>\w+)\}\}")]
    private static partial Regex Placeholder { get; }
}
