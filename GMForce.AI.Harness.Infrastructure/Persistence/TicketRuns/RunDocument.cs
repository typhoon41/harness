using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using GMForce.AI.Harness.Domain.Conditions;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

/// <summary>The JSON form of a run's state. A condition is stored under the name of its class.</summary>
public static class RunDocument
{
    private const string ConditionName = "Kind";

    private static readonly JsonSerializerOptions Options = new()
    {
        IgnoreReadOnlyProperties = true,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { NameConditions } }
    };

    public static string Write(TicketRunState state) => JsonSerializer.Serialize(state, Options);

    public static TicketRunState? Read(string document)
    {
        if (JsonNode.Parse(document) is not JsonObject state)
        {
            return null;
        }

        NumberedRunFormat.Upgrade(state);
        return state.Deserialize<TicketRunState>(Options);
    }

    private static void NameConditions(JsonTypeInfo type)
    {
        if (type.Type != typeof(RunCondition))
        {
            return;
        }

        type.PolymorphismOptions = new JsonPolymorphismOptions { TypeDiscriminatorPropertyName = ConditionName };
        foreach (var condition in typeof(RunCondition).Assembly.GetTypes().Where(IsCondition))
        {
            type.PolymorphismOptions.DerivedTypes.Add(new(condition, condition.Name));
        }
    }

    private static bool IsCondition(Type type) => type is { IsAbstract: false } && type.IsSubclassOf(typeof(RunCondition));
}
