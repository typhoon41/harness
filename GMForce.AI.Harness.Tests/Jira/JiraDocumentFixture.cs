using System.Text.Encodings.Web;
using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Jira;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Jira.Sources;

namespace GMForce.AI.Harness.Tests.Jira;

internal sealed class JiraDocumentFixture
{
    private static readonly JsonSerializerOptions Readable = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    [TestCaseSource(typeof(DocumentSource), nameof(DocumentSource.Cases))]
    public void TranslateMarkdown(DocumentData data)
    {
        var document = JiraDocument.From(data.Markdown);

        document["content"]?.ToJsonString(Readable).ShouldEqual(data.Expected);
    }
}
