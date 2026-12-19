using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;

namespace GMForce.AI.Harness.Services.Usage;

/// <summary>Asks Claude and, when the usage allowance runs out, waits for the reset and continues the same session.</summary>
public class PatientClaude(IClaudeClient claude, UsageGate gate, ITemplateLibrary templates)
{
    public async Task<ClaudeAnswer> Ask(ClaudeRequest request, CancellationToken cancellationToken)
    {
        var attempt = request;
        while (true)
        {
            await gate.WaitUntilOpen(cancellationToken);
            switch (await claude.Run(attempt, cancellationToken))
            {
                case ClaudeAnswer answer:
                    await gate.Reopen(cancellationToken);
                    return answer;
                case UsageSpent spent:
                    await gate.Close(spent.ResetsAt, cancellationToken);
                    attempt = Continued(request);
                    break;
                case ClaudeFailure failure:
                    throw new RunFailedException(failure.Reason);
                default:
                    throw new InvalidOperationException("The Claude client returned no outcome.");
            }
        }
    }

    private ClaudeRequest Continued(ClaudeRequest request) => request with
    {
        Session = request.Session with { Exists = true },
        Prompt = templates.Render("resume", new Dictionary<string, string> { ["prompt"] = request.Prompt })
    };
}
