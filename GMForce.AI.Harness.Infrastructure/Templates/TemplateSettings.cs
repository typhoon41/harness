using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Templates;

public class TemplateSettings
{
    public const string Section = $"{HarnessSettings.Section}:Templates";

    public string ReplacementFolder { get; init; } = "";
}
