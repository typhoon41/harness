using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Claude;

/// <summary>Decides what the played agents answer and remembers what they were asked.</summary>
internal sealed class Conversations(TimeProvider clock)
{
    private const string GateRefusal = "load the convention skills it needs";
    private const string ReadChange = "diff --git";
    private readonly ConcurrentDictionary<int, (DateTimeOffset First, DateTimeOffset Last)> _work = new();
    private readonly ConcurrentDictionary<int, bool> _gated = new();
    private readonly ConcurrentDictionary<int, bool> _heard = new();
    private readonly ConcurrentDictionary<int, bool> _reviewed = new();
    private readonly ConcurrentDictionary<int, bool> _tested = new();
    private readonly ConcurrentDictionary<int, bool> _interrupted = new();
    private readonly ConcurrentDictionary<(PlayedAgent Chosen, string Model), bool> _agents = new();

    /// <summary>True when only the agents the estimates asked for have worked on tickets.</summary>
    public bool FollowedChoices => !_agents.IsEmpty && _agents.Keys.All(agent => agent.Model.Contains(agent.Chosen.Model, StringComparison.Ordinal));

    /// <summary>
    /// True when an edit without skills was refused in the work on any ticket. Not each of them can prove it: Claude Code lets an
    /// edit pass when the toolkit's hook needs too long, as it can on a slow computer.
    /// </summary>
    public bool WasGated => !_gated.IsEmpty;

    public bool WasAsked(Rehearsal rehearsal) => _work.ContainsKey(rehearsal.Id);

    /// <summary>True when a reviewer has seen the changed lines.</summary>
    public bool WasReviewed(Rehearsal rehearsal) => _reviewed.ContainsKey(rehearsal.Id);

    /// <summary>True when an agent has found the change on the test environment.</summary>
    public bool WasTested(Rehearsal rehearsal) => _tested.ContainsKey(rehearsal.Id);

    /// <summary>True when the coding agent was told what the owner wants.</summary>
    public bool HeardOwner(Rehearsal rehearsal) => _heard.ContainsKey(rehearsal.Id);

    public bool WasInterrupted(Rehearsal rehearsal) => _interrupted.ContainsKey(rehearsal.Id);

    /// <summary>True when two tickets were implemented at the same time.</summary>
    public bool Overlapped()
    {
        (DateTimeOffset First, DateTimeOffset Last)[] periods = [.. _work.Values];
        return periods.Index().Any(one => periods.Skip(one.Index + 1).Any(other => one.Item.First < other.Last && other.First < one.Item.Last));
    }

    /// <summary>True when the allowance runs out with this request.</summary>
    public bool IsLimited(MessageRequest request) =>
        request is { Rehearsal: { } rehearsal, Assignment: { } assignment }
        && rehearsal.Interruption == new Interruption(assignment.IsCoding, request.Step)
        && _interrupted.TryAdd(rehearsal.Id, true);

    public JsonObject Answer(MessageRequest request)
    {
        if (request is not { Rehearsal: { } rehearsal, Assignment: { } assignment })
        {
            return request.Selection ?? Answers.Text("done");
        }

        _agents[(assignment.AgentFor(rehearsal), request.Model)] = true;
        if (assignment.IsCoding)
        {
            RememberWork(request, rehearsal);
        }
        else if (request.Contains(ReadChange))
        {
            _reviewed[rehearsal.Id] = true;
        }
        else if (request.Contains(Work.Live))
        {
            _tested[rehearsal.Id] = true;
        }

        var steps = assignment.Steps(rehearsal);
        return request.Complete(steps[Math.Min(request.Step, steps.Count - 1)]);
    }

    private void RememberWork(MessageRequest request, Rehearsal rehearsal)
    {
        var now = clock.GetUtcNow();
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
