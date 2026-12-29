using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Infrastructure.Processes;

namespace GMForce.AI.Harness.Codex;

/// <summary>Codex takes the form of its answer only from a file, which the users it runs as must be able to read.</summary>
public class SchemaFiles(WorkplaceSettings workplace)
{
    private readonly string _folder = Path.Combine(workplace.SharedFolder, "schemas");

    /// <summary>Returns the path of the file.</summary>
    public string Write(Type answer, AnswerSchema schema)
    {
        _ = Directory.CreateDirectory(_folder);
        var result = Path.Combine(_folder, $"{answer.Name}.json");
        // Replaced as a whole, because another session may be reading it.
        var draft = $"{result}.{Guid.NewGuid():N}";
        File.WriteAllText(draft, schema.Text());
        File.Move(draft, result, overwrite: true);
        return result;
    }
}
