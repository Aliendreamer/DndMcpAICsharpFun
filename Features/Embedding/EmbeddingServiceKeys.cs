namespace DndMcpAICsharpFun.Features.Embedding;

/// <summary>
/// Keys for <see cref="IEmbeddingService"/>. The unkeyed service is the bulk (ingestion) one; retrieval and routing
/// consumers ask for <see cref="Query"/>, which caches vectors.
/// </summary>
public static class EmbeddingServiceKeys
{
    public const string Query = "query";
    public const string Bulk = "bulk";
    public const string CacheName = "embeddings";
}
