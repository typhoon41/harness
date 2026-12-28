using System.Collections.Concurrent;
using FakeItEasy.Core;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>A faked logger and what was logged through it. Messages are read during the call, because their state is reused afterwards.</summary>
internal sealed class FakedLog<TCategory>
{
    private readonly ConcurrentQueue<string> _messages = new();

    public FakedLog()
    {
        A.CallTo(() => Logger.IsEnabled(A<LogLevel>._)).Returns(true);
        A.CallTo(Logger).Where(call => call.Method.Name == nameof(ILogger.Log)).Invokes(call => _messages.Enqueue(Format(call)));
    }

    public ILogger<TCategory> Logger { get; } = A.Fake<ILogger<TCategory>>();

    public string[] Messages => [.. _messages];

    private static string Format(IFakeObjectCall call) =>
        ((Delegate?)call.Arguments[4])?.DynamicInvoke(call.Arguments[2], call.Arguments[3])?.ToString() ?? "";
}
