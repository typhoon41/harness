using Aspire.Hosting.Docker.Resources;

namespace GMForce.AI.Harness.Host;

/// <summary>The volume with the database. Compose neither creates nor deletes an external volume, so no cleanup of the containers loses the runs.</summary>
internal static class DataVolume
{
    public const string Name = "harness-data";

    // The name Compose gave it while it still belonged to the project "harness". Aspire writes no "name" for a volume, so its key has to be the name.
    private const string ExternalName = $"harness_{Name}";

    public static void Protect(ComposeFile file)
    {
        _ = file.Volumes.Remove(Name);
        file.Volumes[ExternalName] = new() { Name = ExternalName, External = true };
        foreach (var mount in file.Services.Values.SelectMany(service => service.Volumes).Where(volume => volume.Source == Name))
        {
            mount.Source = ExternalName;
        }
    }
}
