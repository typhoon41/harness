namespace GMForce.AI.Harness.Agents.Settings;

public class HumanSettings
{
    /// <summary>The person's login on GitHub.</summary>
    public string GitHub { get; init; } = "";

    /// <summary>The person's account on the ticket source: the sign-in address in Azure Boards, the account id in Jira.</summary>
    public string Tracker { get; init; } = "";
}
