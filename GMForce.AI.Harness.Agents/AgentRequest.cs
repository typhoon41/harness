namespace GMForce.AI.Harness.Agents;

/// <param name="Folder">Where the agent works.</param>
/// <param name="Answer">The type the agent's final answer must fit.</param>
public record AgentRequest(Guid RunId, string Folder, AgentSession Session, AgentProfile Profile, string Prompt, Type Answer);
