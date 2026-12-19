namespace GMForce.AI.Harness.Services.Settings;

public class ModelsSettings
{
    public ModelSettings Readiness { get; init; } = new();
    public ModelSettings Implementation { get; init; } = new();
}
