namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Reads the extra ids a save needs for its announcement. The save has already committed (or is about to), so a failed
/// read must never fail it: the answer is then the fallback and the page simply is not told.
/// </summary>
internal static class LiveLookup
{
    public static async Task<T> OrAsync<T>(Func<Task<T>> read, T fallback)
    {
        try
        {
            return await read();
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            return fallback;
        }
    }
}
