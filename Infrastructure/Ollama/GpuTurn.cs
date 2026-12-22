namespace DndMcpAICsharpFun.Infrastructure.Ollama;

/// <summary>One per app. Many requests share the graphics card; a drawing has it alone.</summary>
public sealed class GpuTurn
{
    private readonly Lock _gate = new();
    private readonly SemaphoreSlim _oneDrawing = new(1, 1);
    private int _inside;

    /// <summary>Set while a drawing closes or has the card; completes when the turn opens again.</summary>
    private TaskCompletionSource? _opened;

    /// <summary>Set while a drawing waits for the requests already inside.</summary>
    private TaskCompletionSource? _drained;

    /// <summary>Waits while a drawing has the card. Dispose when the answer's headers are there.</summary>
    public async ValueTask<IDisposable> EnterAsync(CancellationToken ct)
    {
        while (true)
        {
            ct.ThrowIfCancellationRequested();
            Task opened;
            lock (_gate)
            {
                if (_opened is null)
                {
                    _inside++;
                    return new Lease(Leave);
                }
                opened = _opened.Task;
            }
            // Loop afterwards: the next drawing may have closed the turn again.
            await opened.WaitAsync(ct);
        }
    }

    /// <summary>Holds back new requests at once, then waits for those already sent. Cancelled: opens again and throws.</summary>
    public async Task<IDisposable> CloseAsync(CancellationToken ct)
    {
        await _oneDrawing.WaitAsync(ct);
        try
        {
            Task drained = Task.CompletedTask;
            lock (_gate)
            {
                _opened = NewSignal();
                if (_inside > 0)
                {
                    _drained = NewSignal();
                    drained = _drained.Task;
                }
            }
            await drained.WaitAsync(ct);
            return new Lease(Open);
        }
        catch
        {
            Open();
            throw;
        }
    }

    private static TaskCompletionSource NewSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    private void Leave()
    {
        lock (_gate)
        {
            if (--_inside == 0)
                _drained?.TrySetResult();
        }
    }

    private void Open()
    {
        lock (_gate)
        {
            _drained = null;
            _opened?.TrySetResult();
            _opened = null;
        }
        _oneDrawing.Release();
    }

    private sealed class Lease(Action release) : IDisposable
    {
        private Action? _release = release;

        public void Dispose() => Interlocked.Exchange(ref _release, null)?.Invoke();
    }
}
