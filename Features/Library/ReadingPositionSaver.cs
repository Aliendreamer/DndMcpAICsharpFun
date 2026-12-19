namespace DndMcpAICsharpFun.Features.Library;

/// <summary>Writes one reader's positions one at a time, in the order asked, so a slow save of an older page cannot
/// land after a newer one. Each open reader owns its own instance. A write that fails or times out does not hold up
/// the next one, and its exception reaches only its own caller. While <paramref name="isReadOnly"/> says the session is
/// look-only (an admin viewing), nothing is written.</summary>
public sealed class ReadingPositionSaver(IReadingPositionRepository positions, TimeProvider time, Func<bool>? isReadOnly = null)
{
    private static readonly TimeSpan WriteTimeout = TimeSpan.FromSeconds(10);

    private readonly object _lock = new();
    private Task _tail = Task.CompletedTask;

    /// <summary>Stores the page after every earlier call has finished. Each write is capped, so leaving cannot hang.</summary>
    public Task SaveAsync(long userId, string bookKey, int pdfPage)
    {
        if (isReadOnly?.Invoke() == true) return Task.CompletedTask;
        lock (_lock)
        {
            var write = WriteAfterAsync(_tail, userId, bookKey, pdfPage);
            // the chain only waits; the write's own outcome belongs to its caller
            _tail = write.ContinueWith(static _ => { }, TaskScheduler.Default);
            return write;
        }
    }

    private async Task WriteAfterAsync(Task previous, long userId, string bookKey, int pdfPage)
    {
        await previous;
        using var timeout = new CancellationTokenSource(WriteTimeout, time);
        await positions.SaveAsync(userId, bookKey, pdfPage, timeout.Token);
    }
}