namespace GMForce.AI.Harness.Services.Scheduling;

public sealed class ActiveRun(CancellationToken shutdown) : IDisposable
{
    private readonly CancellationTokenSource _source = CancellationTokenSource.CreateLinkedTokenSource(shutdown);

    public CancellationToken Token => _source.Token;

    public Task Work { get; set; } = Task.CompletedTask;

    /// <summary>True when somebody stopped the run, false when only the harness is shutting down.</summary>
    public bool IsStopped { get; private set; }

    public async Task Stop()
    {
        IsStopped = true;
        await _source.CancelAsync();
    }

    public void Dispose() => _source.Dispose();
}
