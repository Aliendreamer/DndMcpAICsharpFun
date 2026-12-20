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

    private readonly IFusionCache _cache = caches.GetCache(CacheName);

    public async Task<string> ResolveAsync(string datasetName, CancellationToken ct) =>
        await _cache.GetOrSetAsync<string>(
            $"dataset:{datasetName}",
            async (ctx, token) =>
            {
                try
                {
                    var id = await api.GetDatasetIdAsync(datasetName, token);
                    if (!string.IsNullOrEmpty(id))
                    {
                        ctx.Options.Duration = Found;
                        return id;
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Fall through: the name stands in for the id.
                }

                ctx.Options.Duration = Fallback;
                return datasetName;
            },
            token: ct);
}
