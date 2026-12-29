using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace GMForce.AI.Harness.Agents;

/// <summary>Describes an answer type to an agent and reads the answer back.</summary>
public class AnswerSchema(Type answer)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        NumberHandling = JsonNumberHandling.Strict,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver()
    };

    private static readonly JsonSchemaExporterOptions Export = new()
    {
        TreatNullObliviousAsNonNullable = true,
        TransformSchemaNode = Describe
    };

    public string Text() => Options.GetJsonSchemaAsNode(answer, Export).ToJsonString();

    public object? Read(JsonElement content)
    {
        try
        {
            return content.Deserialize(answer, Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonNode Describe(JsonSchemaExporterContext context, JsonNode schema)
    {
        if (schema is JsonObject description)
        {
            var provider = context.PropertyInfo?.AttributeProvider;
            if (provider?.GetCustomAttributes(typeof(DescriptionAttribute), false).OfType<DescriptionAttribute>().FirstOrDefault() is { } attribute)
            {
                description["description"] = attribute.Description;
            }
            if (description.ContainsKey("properties"))
            {
                description["additionalProperties"] = false;
            }
        }
        return schema;
    }
}
