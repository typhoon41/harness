using System.Text.Json;
using System.Text.Json.Serialization;
using GMForce.AI.Harness.Domain.Enumerations;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

public class RunStatusConverter : JsonConverter<RunStatus>
{
    public override RunStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        RunStatus.From(reader.GetInt32());

    public override void Write(Utf8JsonWriter writer, RunStatus value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value.Value);
}
