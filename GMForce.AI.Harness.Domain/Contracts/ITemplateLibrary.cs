namespace GMForce.AI.Harness.Domain.Contracts;

public interface ITemplateLibrary
{
    /// <summary>Fills the <c>{{name}}</c> placeholders of a template. An unknown placeholder is an error.</summary>
    string Render(string name, IReadOnlyDictionary<string, string> values);
}
