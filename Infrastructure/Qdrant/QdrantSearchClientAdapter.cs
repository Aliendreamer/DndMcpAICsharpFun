using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.Options;

using Qdrant.Client;
using Qdrant.Client.Grpc;

using DomainSparseVector = DndMcpAICsharpFun.Infrastructure.Search.SparseVector;

namespace DndMcpAICsharpFun.Infrastructure.Qdrant;

[ExcludeFromCodeCoverage]
public sealed class QdrantSearchClientAdapter(QdrantClient client, IOptions<QdrantOptions> options) : IQdrantSearchClient
{
    private readonly QdrantQuantizationOptions _quantization = options.Value.Quantization;

    public Task<IReadOnlyList<ScoredPoint>> SearchAsync(
        string collectionName,
        ReadOnlyMemory<float> vector,
        Filter? filter = null,
        ulong limit = 10,
        float? scoreThreshold = null,
        CancellationToken cancellationToken = default)
        => client.QueryAsync(collectionName, query: vector.Span.ToArray(), filter: filter,
            scoreThreshold: scoreThreshold, searchParams: QdrantQuantization.SearchParamsFor(_quantization),
            limit: limit, cancellationToken: cancellationToken);

    public Task<IReadOnlyList<ScoredPoint>> QueryAsync(
        string collectionName,
        ReadOnlyMemory<float> denseVector,
        DomainSparseVector sparseVector,
        Filter? filter = null,
        ulong limit = 10,
        CancellationToken cancellationToken = default)
    {
        var sparseUintIndices = Array.ConvertAll(sparseVector.Indices, static i => (uint)i);

        var densePrefetch = new PrefetchQuery
        {
            Query = denseVector.Span.ToArray(),
            Filter = filter,
            Limit = limit,
            Params = QdrantQuantization.SearchParamsFor(_quantization),
        };

        var sparsePrefetch = new PrefetchQuery
        {
            Query = (sparseVector.Values, sparseUintIndices),
            Using = "text-sparse",
            Filter = filter,
            Limit = limit
        };

        return client.QueryAsync(
            collectionName,
            query: Fusion.Rrf,
            prefetch: [densePrefetch, sparsePrefetch],
            limit: limit,
            cancellationToken: cancellationToken);
    }
}