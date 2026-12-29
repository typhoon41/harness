using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;

namespace GMForce.AI.Harness.Codex.Gateway;

/// <summary>Opens the gateway for one session. It is all an agent ever sees of a login, and worthless once the session has ended.</summary>
public sealed class GatewayPass(Action<GatewayPass> withdraw) : IDisposable
{
    private const int Length = 64;
    private const int Overloaded = 529;
    private static readonly int[] RefusalsForNow =
        [StatusCodes.Status429TooManyRequests, StatusCodes.Status503ServiceUnavailable, Overloaded];

    public string Password { get; } = RandomNumberGenerator.GetHexString(Length);

    /// <summary>True when the last answer was that there is no budget or no capacity left.</summary>
    public bool IsRefused { get; private set; }

    public void Note(int status) => IsRefused = RefusalsForNow.Contains(status);

    public void Dispose() => withdraw(this);
}
