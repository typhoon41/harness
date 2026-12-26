using Aspire.Hosting.Docker.Resources.ComposeNodes;
using Aspire.Hosting.Docker.Resources.ServiceNodes.Swarm;

namespace GMForce.AI.Harness.Host;

/// <summary>The container that keeps the logs and shows them on a web page.</summary>
internal static class LogStore
{
    public const string Name = "logs";
    public const int Port = 9428;
    public const string Image = "victoriametrics/victoria-logs";
    public const string Version = "v1.57.0";
    public const string DataFolder = "/victoria-logs-data";
    public const string User = "harness";
    private const string Memory = "1g";

    public static string[] Arguments =>
    [
        $"-storageDataPath={DataFolder}",
        "-retentionPeriod=30d",
        "-retention.maxDiskSpaceUsageBytes=20GB",
        // The store's own upper limit. By default it drops entries over 256 KB.
        "-insert.maxLineSizeBytes=2MB",
        // Reads the login from httpAuth_username and httpAuth_password, so the password is in no command line.
        "-envflag.enable"
    ];

    public static string[] RuntimeArguments => ["--cap-drop=ALL", "--security-opt=no-new-privileges", $"--memory={Memory}"];

    public static void Restrict(Service service)
    {
        service.CapDrop = ["ALL"];
        service.SecurityOpt = ["no-new-privileges:true"];
        service.Deploy = new Deploy { Resources = new() { Limits = new() { Memory = Memory } } };
        service.Restart = "unless-stopped";
        service.Ports = [$"127.0.0.1:{Port}:{Port}"];
    }
}
