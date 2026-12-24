using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Qdrant.Client.Grpc;

using DomainSparseVector = DndMcpAICsharpFun.Infrastructure.Search.SparseVector;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public sealed class RagRetrievalServiceHybridTests
{
    private readonly IQdrantSearchClient _qdrant = Substitute.For<IQdrantSearchClient>();
    private readonly IEmbeddingService _embedding = Substitute.For<IEmbeddingService>();

    private RagRetrievalService BuildSut(bool sparseSupported)
    {
        var opts = new RerankerOptions { Enabled = false };
        var reranker = Substitute.For<IReranker>();
        reranker.Enabled.Returns(false);
        var rerankSvc = new RerankingService(reranker, Options.Create(opts));
        return new(_qdrant, _embedding,
            Options.Create(new QdrantOptions { BlocksCollectionName = "test-col" }),
            Options.Create(new RetrievalOptions { MaxTopK = 20, ScoreThreshold = 0.5f }),
            new QdrantSparseState { SparseSupported = sparseSupported },
            rerankSvc,
            Options.Create(opts));
    }

    private void SetupEmbed() =>
        _embedding.EmbedAsync(Arg.Any<IList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IList<float[]>>([new float[] { 0.1f, 0.2f }]));

    [Fact]
    public async Task SearchAsync_WhenSparseFalse_CallsSearchAsyncNotQuery()
    {
        SetupEmbed();
        _qdrant.SearchAsync(
                Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
                Arg.Any<Filter?>(), Arg.Any<ulong>(),
                Arg.Any<float?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<ScoredPoint>>([]));

        var sut = BuildSut(sparseSupported: false);
        await sut.SearchAsync(new RetrievalQuery("fireball"), TestContext.Current.CancellationToken);

        await _qdrant.Received(1).SearchAsync(
            Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
            Arg.Any<Filter?>(), Arg.Any<ulong>(),
            Arg.Any<float?>(), Arg.Any<CancellationToken>());
        await _qdrant.DidNotReceive().QueryAsync(
            Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
            Arg.Any<DomainSparseVector>(), Arg.Any<Filter?>(),
            Arg.Any<ulong>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SearchAsync_WhenSparseTrue_CallsQueryAsyncNotSearch()
    {
        SetupEmbed();
        _qdrant.QueryAsync(
                Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
                Arg.Any<DomainSparseVector>(), Arg.Any<Filter?>(),
                Arg.Any<ulong>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<ScoredPoint>>([]));

        var sut = BuildSut(sparseSupported: true);
        await sut.SearchAsync(new RetrievalQuery("fireball"), TestContext.Current.CancellationToken);

        await _qdrant.Received(1).QueryAsync(
            Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
            Arg.Any<DomainSparseVector>(), Arg.Any<Filter?>(),
            Arg.Any<ulong>(), Arg.Any<CancellationToken>());
        await _qdrant.DidNotReceive().SearchAsync(
            Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
            Arg.Any<Filter?>(), Arg.Any<ulong>(),
            Arg.Any<float?>(), Arg.Any<CancellationToken>());
    }

}