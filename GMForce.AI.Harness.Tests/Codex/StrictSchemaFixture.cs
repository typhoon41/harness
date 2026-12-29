using System.Text.Json.Nodes;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Tests.Codex.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Codex;

/// <summary>OpenAI refuses a request whose schema breaks the rules of its strict mode, which only a real key would show.</summary>
internal sealed class StrictSchemaFixture
{
    private static readonly string[] Unsupported = ["$ref", "default", "allOf", "oneOf", "not"];

    [TestCaseSource(typeof(AnswerTypeSource), nameof(AnswerTypeSource.Cases))]
    public void KeepRulesOfStrictMode(Type answer)
    {
        var schema = JsonNode.Parse(new AnswerSchema(answer).Text());

        var violations = Parts(schema).SelectMany(Violations).ToArray();

        violations.ShouldEqual([]);
    }

    private static IEnumerable<JsonObject> Parts(JsonNode? node) => node switch
    {
        JsonObject part => [part, .. part.SelectMany(property => Parts(property.Value))],
        JsonArray list => list.SelectMany(Parts),
        _ => []
    };

    private static IEnumerable<string> Violations(JsonObject part)
    {
        foreach (var word in Unsupported.Where(part.ContainsKey))
        {
            yield return $"{word} at {part.GetPath()}";
        }

        if (part["properties"] is JsonObject properties && part["type"] is not null)
        {
            string[] required = [.. part["required"]?.AsArray().Select(name => $"{name}") ?? []];
            foreach (var property in properties.Where(property => !required.Contains(property.Key)))
            {
                yield return $"{property.Key} is optional at {part.GetPath()}";
            }

            if ($"{part["additionalProperties"]}" != "false")
            {
                yield return $"other properties are allowed at {part.GetPath()}";
            }
        }
    }
}
