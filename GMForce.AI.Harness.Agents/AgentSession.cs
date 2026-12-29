namespace GMForce.AI.Harness.Agents;

/// <param name="Exists">True once an agent has been started with this id, so it must be resumed instead of created.</param>
public record AgentSession(Guid Id, bool Exists)
{
    public static AgentSession Create() => new(Guid.NewGuid(), false);
}
