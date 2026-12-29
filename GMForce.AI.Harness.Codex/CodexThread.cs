namespace GMForce.AI.Harness.Codex;

/// <summary>Codex's own name for a session. It chooses the name itself, so it is written down as soon as it is known.</summary>
public class CodexThread(string file)
{
    /// <summary>Null when Codex has not worked in this session yet.</summary>
    public string? Id => File.Exists(file) ? File.ReadAllText(file) : null;

    public void Remember(string id) => File.WriteAllText(file, id);

    public void Forget() => File.Delete(file);
}
