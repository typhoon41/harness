namespace GMForce.AI.Harness.Tests.Settings.Sources;

internal static class RefusedSettingSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("empty label", new RefusedSettingData("Harness:Tickets:ReadyLabel", ""));
            yield return Row("two tags", new RefusedSettingData("Harness:Tickets:ReadyLabel", "one;two"));
            yield return Row("Jira label with a space", new RefusedSettingData("Harness:Tickets:ReadyLabel", "agent ready", "Jira"));
            yield return Row("unknown tracker", new RefusedSettingData("Harness:Tickets:Source", "Trello", "Trello"));
            yield return Row("tag under its old name", new RefusedSettingData("Harness:AzureBoards:ReadyTag", "agent ready"));
            yield return Row("token under its old name", new RefusedSettingData("Harness:AzureBoards:Token", "a token"));
            yield return Row("old name with Jira", new RefusedSettingData("Harness:AzureBoards:ReadyTag", "agent ready", "Jira"));
            yield return Row("models at their old place",
                new RefusedSettingData("Harness:Models:Readiness:Model", "a model") { Refused = "Harness:Models" });
            yield return Row("plugins at their old place",
                new RefusedSettingData("Harness:Claude:RequiredPlugins:0", "a plugin") { Refused = "Harness:Claude:RequiredPlugins" });
            yield return Row("tools at their old place",
                new RefusedSettingData("Harness:Claude:ImplementationTools:0", "a tool") { Refused = "Harness:Claude:ImplementationTools" });
            yield return Row("unknown provider", new RefusedSettingData("Agents:sonnet:Provider", "Gemini"));
            yield return Row("agent without a model", new RefusedSettingData("Agents:sonnet:Model", ""));
            yield return Row("agent that is not listed",
                new RefusedSettingData("Stages:Coding:Agents:0", "nobody") { Refused = "Stages:Coding:Agents" });
            yield return Row("agent for the pickup that is not listed",
                new RefusedSettingData("Stages:Pickup:Agents:0", "nobody") { Refused = "Stages:Pickup:Agents" });
            yield return Row("agent at work without its key",
                new RefusedSettingData("Stages:Review:Agents:0", "astra") { Refused = "Harness:Codex:ApiKey" });
            yield return Row("negative price", new RefusedSettingData("Agents:astra:Price:Output", "-1") { Refused = "Agents:astra:Price" });
            yield return Row("person without an account", new RefusedSettingData("Humans:owner:GitHub", ""));
            yield return Row("person who is not listed",
                new RefusedSettingData("Stages:Review:Humans:0", "nobody") { Refused = "Stages:Review:Humans" });
            yield return Row("no reviewers", new RefusedSettingData("Stages:Review:Reviewers", "0"));
            yield return Row("no rounds", new RefusedSettingData("Stages:Review:MaximumRounds", "0"));
            yield return Row("misspelled stage", new RefusedSettingData("Stages:Codign:Agents:0", "sonnet") { Refused = "Stages:Codign" });
        }
    }

    private static TestCaseData Row(string name, RefusedSettingData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
