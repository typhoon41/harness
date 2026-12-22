namespace GMForce.AI.Harness.Services.Scheduling;

public sealed class ActiveRun(CancellationToken shutdown) : IDisposable
{
    private readonly CancellationTokenSource _source = CancellationTokenSource.CreateLinkedTokenSource(shutdown);

    public CancellationToken Token => _source.Token;

    public Task Work { get; private set; } = Task.CompletedTask;

    /// <summary>True when somebody stopped the run, false when only the harness is shutting down.</summary>
    public bool IsStopped { get; private set; }

    /// <summary>The work disposes this object when it ends, so nobody else has to wait for it.</summary>
    public void Begin(Func<ActiveRun, Task> work) => Work = Task.Run(() => work(this), CancellationToken.None);

    public async Task Stop()
    {
        IsStopped = true;
        await _source.CancelAsync();
    }

    public void Dispose() => _source.Dispose();
}
