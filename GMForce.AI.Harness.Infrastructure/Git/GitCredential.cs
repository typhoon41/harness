using System.Text;

namespace GMForce.AI.Harness.Infrastructure.Git;

/// <summary>What the remote repository asks for. The module of the pull request publisher registers it.</summary>
public class GitCredential(string userName, string secret)
{
    /// <summary>Settings for git's environment, because arguments are visible to every user of the machine.</summary>
    public IReadOnlyDictionary<string, string> Variables(Uri repository) => secret.Length == 0
        ? new Dictionary<string, string>()
        : new Dictionary<string, string>
        {
            ["GIT_CONFIG_COUNT"] = "1",
            ["GIT_CONFIG_KEY_0"] = $"http.{repository.AbsoluteUri}.extraHeader",
            ["GIT_CONFIG_VALUE_0"] = $"Authorization: Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes($"{userName}:{secret}"))}"
        };
}
