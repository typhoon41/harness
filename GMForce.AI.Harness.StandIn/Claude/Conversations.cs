using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Claude;

/// <summary>Decides what the played Claude answers and remembers what it was asked.</summary>
internal sealed class Conversations(TimeProvider clock)
{
    private const string GateRefusal = "load the convention skills it needs";
    private const string ReadChange = "diff --git";
    // Part of the name of the model that the chosen agent has in the settings.
    private const string ChosenModel = "haiku";
    private readonly ConcurrentDictionary<int, (DateTimeOffset First, DateTimeOffset Last)> _work = new();
    private readonly ConcurrentDictionary<int, bool> _gated = new();
    private readonly ConcurrentDictionary<int, bool> _heard = new();
    private readonly ConcurrentDictionary<int, bool> _reviewed = new();
    private readonly ConcurrentDictionary<string, bool> _coders = new();
    private int _refusals;

    public bool WasLimited => _refusals > 0;

    /// <summary>True when only the model the estimate asked for has implemented tickets.</summary>
    public bool FollowedChoice => !_coders.IsEmpty && _coders.Keys.All(model => model.Contains(ChosenModel, StringComparison.Ordinal));

    public bool WasGated(Rehearsal rehearsal) => _gated.ContainsKey(rehearsal.Id);

    public bool WasAsked(Rehearsal rehearsal) => _work.ContainsKey(rehearsal.Id);

    /// <summary>True when a reviewer has seen the changed lines.</summary>
    public bool WasReviewed(Rehearsal rehearsal) => _reviewed.ContainsKey(rehearsal.Id);

    /// <summary>True when the coding agent was told what the owner wants.</summary>
    public bool HeardOwner(Rehearsal rehearsal) => _heard.ContainsKey(rehearsal.Id);

    /// <summary>True when two tickets were implemented at the same time.</summary>
    public bool Overlapped()
    {
        (DateTimeOffset First, DateTimeOffset Last)[] periods = [.. _work.Values];
        return periods.Index().Any(one => periods.Skip(one.Index + 1).Any(other => one.Item.First < other.Last && other.First < one.Item.Last));
    }

    /// <summary>The allowance runs out once, in the middle of the work on one ticket.</summary>
    public bool IsLimited(MessageRequest request) =>
        request is { Assignment.IsCoding: true, Step: 3 } && request.Rehearsal == Rehearsal.Limited
        && Interlocked.CompareExchange(ref _refusals, 1, 0) == 0;

    public JsonObject Answer(MessageRequest request)
    {
        if (request is not { Rehearsal: { } rehearsal, Assignment: { } assignment })
        {
            return request.Selection ?? Answers.Text("done");
        }

        if (assignment.IsCoding)
        {
            RememberWork(request, rehearsal);
        }
        else if (request.Contains(ReadChange))
        {
            _reviewed[rehearsal.Id] = true;
        }

        var steps = assignment.Steps(rehearsal);
        return request.Complete(steps[Math.Min(request.Step, steps.Count - 1)]);
    }

    private void RememberWork(MessageRequest request, Rehearsal rehearsal)
    {
        var now = clock.GetUtcNow();
        _coders[request.Model] = true;
        _ = _work.AddOrUpdate(rehearsal.Id, (now, now), (_, period) => (period.First, now));
        if (request.Contains(GateRefusal))
        {
            _gated[rehearsal.Id] = true;
        }

        if (request.Contains(Owner.Wish))
        {
            _heard[rehearsal.Id] = true;
        }
    }
}
