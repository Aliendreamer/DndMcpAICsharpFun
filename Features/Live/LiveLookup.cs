namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Reads the extra ids a save needs for its announcement. A failed read must never fail the save: the answer is then the
/// fallback, the failure is reported to the announcer (which logs it) and the page simply is not told.
/// </summary>
internal static class LiveLookup
{
    /// <summary>A read that runs before the write. A cancelled request may still stop it (nothing is written yet); any other
    /// failure answers the fallback.</summary>
    public static async Task<T> BeforeWriteAsync<T>(Func<Task<T>> read, T fallback, ILiveAnnouncer? live, string what)
    {
        try
        {
            return await read();
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            return Failed(fallback, live, what, e);
        }
    }

    /// <summary>A read that runs after the commit. It never throws, cancellation included: the save is done and what it
    /// returns and what happens next must stay as they were. Callers should not hand it a request token.</summary>
    public static async Task<T> AfterCommitAsync<T>(Func<Task<T>> read, T fallback, ILiveAnnouncer? live, string what)
    {
        try
        {
            return await read();
        }
        catch (Exception e)
        {
            return Failed(fallback, live, what, e);
        }
    }

    private static T Failed<T>(T fallback, ILiveAnnouncer? live, string what, Exception error)
    {
        live?.LookupFailed(what, error);
        return fallback;
    }
}
