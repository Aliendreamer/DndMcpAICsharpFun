using System.Security.Cryptography;
using System.Text;

using Microsoft.Extensions.AI;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Embedding;

/// <summary>
/// MEAI's caching embedding generator backed by FusionCache. The key is <c>emb:{model}:{sha256(text)}</c>; the text is
/// already truncated by the caller, so equal prompts share an entry. A cache failure is logged and the model is called:
/// it must never fail a search.
/// </summary>
public sealed partial class FusionEmbeddingCache(
    IEmbeddingGenerator<string, Embedding<float>> inner,
    IFusionCache cache,
    string model,
    TimeSpan duration,
    Microsoft.Extensions.Logging.ILogger logger) : CachingEmbeddingGenerator<string, Embedding<float>>(inner)
{
    private readonly FusionCacheEntryOptions _entryOptions = new(duration) { Size = 1 };

    protected override string GetCacheKey(params ReadOnlySpan<object?> values)
    {
        // The base passes the input text first (then the options); the model comes from our configuration.
        var text = values.Length > 0 ? values[0] as string ?? string.Empty : string.Empty;
        return $"emb:{model}:{Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)))}";
    }

    protected override async Task<Embedding<float>?> ReadCacheAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            var hit = await cache.TryGetAsync<Embedding<float>>(key, token: cancellationToken);
            return hit.HasValue ? hit.Value : null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogCacheFailed(logger, ex, "read");
            return null;
        }
    }

    protected override async Task WriteCacheAsync(string key, Embedding<float> value, CancellationToken cancellationToken)
    {
        try
        {
            await cache.SetAsync(key, value, _entryOptions, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogCacheFailed(logger, ex, "write");
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Embedding cache {Operation} failed; using the model")]
    private static partial void LogCacheFailed(Microsoft.Extensions.Logging.ILogger logger, Exception ex, string operation);
}
