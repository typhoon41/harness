using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>Waits for something outside, but not forever. The run would keep its working slot without anybody noticing.</summary>
public class Patience(HumanGate gate, TestDeploymentSettings settings, TimeProvider clock)
{
    /// <param name="what">What is missing, as the end of a sentence.</param>
    public StageOutcome WaitFor(TicketRun run, string what)
    {
        ArgumentNullException.ThrowIfNull(run);
        return run.State.Wait is { } wait && clock.GetUtcNow() - wait.Since >= settings.LongestWait
            ? gate.Ask(run, Decision.Harness, $"The harness has waited since {wait.Since:u} for {what}\n\nApprove to wait again.", run.State.Stage)
            : new Await(what);
    }
}
