using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Claude;

/// <summary>Decides what the played Claude answers and remembers what it was asked.</summary>
internal sealed class Conversations(TimeProvider clock)
{
    private const string GateRefusal = "load the convention skills it needs";
    private readonly ConcurrentDictionary<int, (DateTimeOffset First, DateTimeOffset Last)> _work = new();
    // An agent of the settings that is not the first one for the work, so the harness has to follow the choice.
    private const string ChosenAgent = "quick";
    private const string ChosenModel = "haiku";
    private readonly ConcurrentDictionary<int, bool> _gated = new();
    private readonly ConcurrentDictionary<string, bool> _coders = new();
    private int _refusals;

    public bool WasLimited => _refusals > 0;

    /// <summary>True when only the model the estimate asked for has implemented tickets.</summary>
    public bool FollowedChoice => !_coders.IsEmpty && _coders.Keys.All(model => model.Contains(ChosenModel, StringComparison.Ordinal));

    public bool WasGated(Rehearsal rehearsal) => _gated.ContainsKey(rehearsal.Id);

    public bool WasAsked(Rehearsal rehearsal) => _work.ContainsKey(rehearsal.Id);

    /// <summary>True when two tickets were implemented at the same time.</summary>
    public bool Overlapped()
    {
        (DateTimeOffset First, DateTimeOffset Last)[] periods = [.. _work.Values];
        return periods.Index().Any(one => periods.Skip(one.Index + 1).Any(other => one.Item.First < other.Last && other.First < one.Item.Last));
    }

    /// <summary>The allowance runs out once, in the middle of the work on one ticket.</summary>
    public bool IsLimited(MessageRequest request) =>
        request is { IsEstimation: false, Step: 3 } && request.Rehearsal == Rehearsal.Limited && Interlocked.CompareExchange(ref _refusals, 1, 0) == 0;

    public JsonObject Answer(MessageRequest request)
    {
        if (request.Rehearsal is not { } rehearsal)
        {
            return Answers.Text("done");
        }
        if (request.IsEstimation)
        {
            return Answers.Estimate(rehearsal == Rehearsal.Vague ? Rehearsal.MissingQuestion : null, ChosenAgent);
        }
        Remember(request, rehearsal);
        var steps = request.IsRepair ? rehearsal.Repair : rehearsal.Steps;
        var step = steps[Math.Min(request.Step, steps.Count - 1)].ToJsonString().Replace(Answers.Reference, request.Reference, StringComparison.Ordinal);
        return JsonNode.Parse(step) as JsonObject ?? [];
    }

    private void Remember(MessageRequest request, Rehearsal rehearsal)
    {
        var now = clock.GetUtcNow();
        _coders[request.Model] = true;
        _ = _work.AddOrUpdate(rehearsal.Id, (now, now), (_, period) => (period.First, now));
        if (request.Contains(GateRefusal))
        {
            _gated[rehearsal.Id] = true;
        }
    }
}
