using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Infrastructure.Processes;

namespace GMForce.AI.Harness.Codex;

public class CodexThreads(WorkplaceSettings workplace)
{
    private readonly string _folder = Path.Combine(workplace.PrivateFolder, "codex-threads");

    public CodexThread For(AgentSession session)
    {
        _ = Directory.CreateDirectory(_folder);
        return new CodexThread(Path.Combine(_folder, session.Id.ToString()));
    }
}
