using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Jira;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Tests.Jira;

/// <summary>Issues as Jira returns them, and the settings they are read with.</summary>
internal static class Issues
{
    public static JiraSettings Settings => new()
    {
        Url = new Uri("https://jira.example"),
        Project = "PROJ",
        Email = "somebody@company.example",
        ReferencePattern = "{id}",
        IgnoredStates = ["Done"],
        TextFields = ["description", "customfield_1", "customfield_2"]
    };

    public static TicketSettings Tickets => new() { Source = "Jira", ReadyLabel = "Agent-Ready", Token = "a-token" };

    public static JsonElement Labelled(params IEnumerable<string> labels) => With(labels, "To Do");

    public static JsonElement With(IEnumerable<string> labels, string status) => JsonSerializer.SerializeToElement(new
    {
        key = "PROJ-7",
        names = new { description = "Description", customfield_1 = "Acceptance Criteria", customfield_2 = "Risk" },
        renderedFields = new { description = "<p>Use&nbsp;blue.</p>", customfield_1 = (string?)null, customfield_2 = (string?)null },
        fields = new
        {
            summary = "Add a button",
            status = new { name = status },
            priority = new { id = "2", name = "High" },
            labels,
            description = new { type = "doc" },
            customfield_1 = "It is blue.",
            customfield_2 = new { value = "Low" }
        }
    });
}
