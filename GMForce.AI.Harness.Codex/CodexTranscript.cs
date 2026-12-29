using System.Text.Json;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;

namespace GMForce.AI.Harness.Codex;

/// <summary>Collects what matters from the events Codex prints while it works.</summary>
public class CodexTranscript : IAgentTranscript
{
    private const string UnknownThread = "no rollout found";
    private readonly AnswerSchema _schema;
    private readonly LogContent _content;
    private readonly TokenPrice _price;
    private readonly CodexThread _thread;
    private readonly Dictionary<string, Func<JsonElement, string?>> _readers;
    private readonly List<string> _problems = [];
    private readonly List<string> _skills = [];
    private string _lastText = "";
    private JsonElement? _usage;

    /// <param name="content">Hides secrets, because the answer ends up in comments and logs.</param>
    public CodexTranscript(AnswerSchema schema, LogContent content, TokenPrice price, CodexThread thread)
    {
        _schema = schema;
        _content = content;
        _price = price;
        _thread = thread;
        _readers = new()
        {
            ["thread.started"] = RememberThread,
            ["item.started"] = Follow,
            ["item.completed"] = Follow,
            ["turn.completed"] = Finish,
            ["turn.failed"] = message => Fail(message.Find("error")),
            ["error"] = message => Fail(message)
        };
    }

    public IReadOnlyList<string> LoadedSkills => [.. _skills.Distinct()];

    /// <summary>Codex has no list of tools. Its user decides what it can do.</summary>
    public IReadOnlyList<string> RefusedTools => [];

    public bool LacksThread => _problems.Any(problem => problem.Contains(UnknownThread, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<SessionEntry> Read(string line) => [CodexSession.Read(_content.Hide(line))];

    public string? Add(string line)
    {
        var text = _content.Hide(line);
        if (AgentMessage.Parse(text) is not { } message)
        {
            _problems.Add(text);
            return null;
        }

        return _readers.TryGetValue(message.TextOf("type") ?? "", out var read) ? read(message) : null;
    }

    /// <param name="isRefused">True when OpenAI has no budget or no capacity left for the harness.</param>
    public AgentOutcome Outcome(bool isRefused)
    {
        if (_usage is not { } usage)
        {
            return isRefused
                ? new UsageSpent(null)
                : new AgentFailure($"Codex ended without an answer. {string.Join(" ", _problems.Distinct().TakeLast(5))}".Trim());
        }

        return AgentMessage.Parse(_lastText) is { } output && _schema.Read(output) is { } answer
            ? new AgentAnswer(answer, CostOf(usage))
            : new AgentFailure("Codex's answer does not have the requested form.");
    }

    private decimal CostOf(JsonElement usage) =>
        _price.CostOf(usage.NumberOf("input_tokens"), usage.NumberOf("cached_input_tokens"), usage.NumberOf("output_tokens"));

    private string? RememberThread(JsonElement message)
    {
        if (message.TextOf("thread_id") is { } id)
        {
            _thread.Remember(id);
        }

        return null;
    }

    private string? Follow(JsonElement message)
    {
        var item = new CodexItem(message.Find("item") ?? message);
        _skills.AddRange(item.LoadedSkills());
        _lastText = item.Text ?? _lastText;
        return item.Activity();
    }

    private string? Finish(JsonElement message)
    {
        _usage = message.Find("usage") ?? message;
        return null;
    }

    private string? Fail(JsonElement? error)
    {
        _problems.Add(error?.TextOf("message") ?? "");
        return null;
    }
}
