using Aspire.Hosting.Docker.Resources.ComposeNodes;
using Aspire.Hosting.Docker.Resources.ServiceNodes.Swarm;

namespace GMForce.AI.Harness.Host;

/// <summary>The limits of the harness's container, the same in Docker Desktop and on a server.</summary>
internal static class ServiceContainer
{
    public const int Port = 8080;
    public const string SettingsFolder = "/config";
    private const string Memory = "6g";

    // Switching to the agent's user is the one thing the container does that needs a privilege.
    private static readonly string[] Capabilities = ["SETUID", "SETGID"];

    public static string[] RuntimeArguments =>
    [
        "--cap-drop=ALL", .. Capabilities.Select(capability => $"--cap-add={capability}"),
        "--security-opt=no-new-privileges", $"--memory={Memory}"
    ];

    public static void Restrict(Service service)
    {
        service.CapDrop = ["ALL"];
        service.CapAdd = [.. Capabilities];
        service.SecurityOpt = ["no-new-privileges:true"];
        service.Deploy = new Deploy { Resources = new() { Limits = new() { Memory = Memory } } };
        service.Restart = "unless-stopped";
        // The page has no login, so it is never published to the network.
        service.Ports = [$"127.0.0.1:{Port}:{Port}"];
        service.Volumes.Single(volume => volume.Target == SettingsFolder).Source = "${HARNESS_CONFIG:-./Configuration}";
    }
}
