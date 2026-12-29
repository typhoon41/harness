using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Usage;

/// <summary>Asks an agent and, when the usage allowance runs out, waits for the reset and continues the same session.</summary>
public class PatientAgent(AgentClients agents, IAllowance allowance, ITemplateLibrary templates, ILogger<PatientAgent> logger)
{
    private static readonly Func<ILogger, string, IDisposable?> AgentScope = LoggerMessage.DefineScope<string>("{Agent}");

    public async Task<AgentAnswer> Ask(AgentRequest request, CancellationToken cancellationToken)
    {
        var attempt = request;
        while (true)
        {
            await allowance.WaitUntilOpen(cancellationToken);
            if (await TryAsk(attempt, cancellationToken) is { } answer)
            {
                return answer;
            }

            attempt = Continued(request);
        }
    }

    /// <summary>Does not wait. Returns null when the allowance runs out, which holds every other agent back as well.</summary>
    public async Task<AgentAnswer?> TryAsk(AgentRequest request, CancellationToken cancellationToken)
    {
        using var scope = AgentScope(logger, request.Profile.Name);
        var outcome = await agents.Run(request, cancellationToken);
        return await outcome.Settle(allowance, cancellationToken);
    }

    private AgentRequest Continued(AgentRequest request) => request with
    {
        Session = request.Session with { Exists = true },
        Prompt = templates.Render("resume", new Dictionary<string, string> { ["prompt"] = request.Prompt })
    };
}
