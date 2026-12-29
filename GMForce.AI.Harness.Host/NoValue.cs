using Aspire.Hosting.Publishing;

namespace GMForce.AI.Harness.Host;

/// <summary>For a parameter that only some settings need, so that nobody else is asked for it.</summary>
internal sealed class NoValue : ParameterDefault
{
    public override void WriteToManifest(ManifestPublishingContext context) => context.Writer.WriteString("value", "");

    public override string GetDefaultValue() => "";
}
