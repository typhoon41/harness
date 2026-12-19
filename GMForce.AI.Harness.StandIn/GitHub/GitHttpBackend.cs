using System.Diagnostics;
using System.Text;

namespace GMForce.AI.Harness.StandIn.GitHub;

/// <summary>Serves git over HTTP with git's own CGI program, so fetching and pushing work as against a real server.</summary>
internal static class GitHttpBackend
{
    public static async Task Serve(HttpContext context, RemoteRepository repository)
    {
        var request = context.Request;
        var startInfo = new ProcessStartInfo("git", ["http-backend"]) { RedirectStandardInput = true, RedirectStandardOutput = true };
        startInfo.Environment["GIT_PROJECT_ROOT"] = repository.Root;
        startInfo.Environment["GIT_HTTP_EXPORT_ALL"] = "1";
        startInfo.Environment["GIT_PROTOCOL"] = request.Headers["Git-Protocol"];
        startInfo.Environment["PATH_INFO"] = request.Path.Value?.Replace("/greetings/", "/greetings.git/", StringComparison.Ordinal);
        startInfo.Environment["QUERY_STRING"] = request.QueryString.Value?.TrimStart('?');
        startInfo.Environment["REQUEST_METHOD"] = request.Method;
        startInfo.Environment["CONTENT_TYPE"] = request.ContentType;
        startInfo.Environment["HTTP_CONTENT_ENCODING"] = request.Headers.ContentEncoding;
        startInfo.Environment["REMOTE_USER"] = "harness";
        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("git did not start.");
        var sending = Send(request.Body, process.StandardInput);
        await Copy(process.StandardOutput.BaseStream, context.Response);
        await sending;
    }

    private static async Task Send(Stream body, StreamWriter input)
    {
        await body.CopyToAsync(input.BaseStream);
        input.Close();
    }

    private static async Task Copy(Stream output, HttpResponse response)
    {
        while (await ReadLine(output) is { Length: > 0 } header)
        {
            var parts = header.Split(':', 2, StringSplitOptions.TrimEntries);
            if (parts[0] == "Status")
            {
                response.StatusCode = int.Parse(parts[1][..3], System.Globalization.CultureInfo.InvariantCulture);
            }
            else
            {
                response.Headers[parts[0]] = parts[1];
            }
        }
        await output.CopyToAsync(response.Body);
    }

    private static async Task<string> ReadLine(Stream stream)
    {
        var line = new StringBuilder();
        var single = new byte[1];
        while (await stream.ReadAsync(single) == 1 && single[0] != '\n')
        {
            _ = line.Append((char)single[0]);
        }
        return line.ToString().TrimEnd('\r');
    }
}
