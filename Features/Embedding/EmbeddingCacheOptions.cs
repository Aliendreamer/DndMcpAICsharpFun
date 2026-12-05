namespace DndMcpAICsharpFun.Features.Embedding;

/// <summary>Query-time embedding cache (in memory). Bound from <c>Embeddings:Cache</c>.</summary>
public sealed class EmbeddingCacheOptions
{
    /// <summary>Maximum cached query vectors (each entry has size 1).</summary>
    public int MaxEntries { get; set; } = 20000;

    public TimeSpan Duration { get; set; } = TimeSpan.FromHours(24);
}
