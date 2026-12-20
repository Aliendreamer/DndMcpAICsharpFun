using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Infrastructure.Langfuse;

/// <summary>
/// Langfuse's id for a dataset name, cached. When the lookup finds nothing or fails, the name stands in for the id
/// (cached briefly), so an experiment is still recorded and the turn is never slowed or broken by Langfuse.
/// </summary>
public sealed class LangfuseDatasetIds(ILangfuseApi api, IFusionCacheProvider caches)
{
    public const string CacheName = "langfuse-datasets";
    private static readonly TimeSpan Found = TimeSpan.FromHours(1);
    private static readonly TimeSpan Fallback = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan LookupTimeout = TimeSpan.FromSeconds(3);

    private readonly IFusionCache _cache = caches.GetCache(CacheName);

    public async Task<string> ResolveAsync(string datasetName, CancellationToken ct) =>
        await _cache.GetOrSetAsync<string>(
            $"dataset:{datasetName}",
            async (ctx, token) =>
            {
                try
                {
                    // A hung Langfuse must not hold the turn: give up after LookupTimeout and use the name.
                    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
                    timeout.CancelAfter(LookupTimeout);
                    var id = await api.GetDatasetIdAsync(datasetName, timeout.Token);
                    if (!string.IsNullOrEmpty(id))
                    {
                        ctx.Options.Duration = Found;
                        return id;
                    }
                }
                catch (Exception) when (!ct.IsCancellationRequested)
                {
                    // Fall through (a timeout or any failure, not the caller cancelling): the name stands in for the id.
                }

                ctx.Options.Duration = Fallback;
                return datasetName;
            },
            token: ct);
}
