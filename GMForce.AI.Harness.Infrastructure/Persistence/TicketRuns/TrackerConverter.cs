using System.Text.Json;
using System.Text.Json.Serialization;
using GMForce.AI.Harness.Domain.Enumerations;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

public class TrackerConverter : JsonConverter<Tracker>
{
    public override Tracker Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tracker.From(reader.GetInt32());

    public override void Write(Utf8JsonWriter writer, Tracker value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value.Value);
}
