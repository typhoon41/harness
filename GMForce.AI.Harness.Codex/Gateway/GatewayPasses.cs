using System.Collections.Concurrent;

namespace GMForce.AI.Harness.Codex.Gateway;

/// <summary>The passes of the sessions that are running at the moment.</summary>
public class GatewayPasses
{
    private readonly ConcurrentDictionary<string, GatewayPass> _passes = new(StringComparer.Ordinal);

    /// <summary>The pass is valid until it is disposed.</summary>
    public GatewayPass Issue()
    {
        var result = new GatewayPass(pass => _passes.TryRemove(HeaderOf(pass), out _));
        _passes[HeaderOf(result)] = result;
        return result;
    }

    /// <param name="authorization">The header of a request.</param>
    public GatewayPass? Find(string authorization) => _passes.GetValueOrDefault(authorization);

    private static string HeaderOf(GatewayPass pass) => $"Bearer {pass.Password}";
}
