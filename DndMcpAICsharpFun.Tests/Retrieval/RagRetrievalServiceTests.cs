using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Qdrant.Client.Grpc;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public sealed class RagRetrievalServiceTests
{
    private readonly IQdrantSearchClient _qdrant = Substitute.For<IQdrantSearchClient>();
    private readonly IEmbeddingService _embedding = Substitute.For<IEmbeddingService>();

    private RagRetrievalService BuildSut(int maxTopK = 20, float scoreThreshold = 0.5f,
        bool sparseSupported = false)
    {
        var opts = new RerankerOptions { Enabled = false };
        var reranker = Substitute.For<IReranker>();
        reranker.Enabled.Returns(false);
        var rerankSvc = new RerankingService(reranker, Options.Create(opts));
        return new(_qdrant, _embedding,
            Options.Create(new QdrantOptions { BlocksCollectionName = "test-col" }),
            Options.Create(new RetrievalOptions { MaxTopK = maxTopK, ScoreThreshold = scoreThreshold }),
            new QdrantSparseState { SparseSupported = sparseSupported },
            rerankSvc,
            Options.Create(opts));
    }

    private void SetupEmbed() =>
        _embedding.EmbedAsync(Arg.Any<IList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IList<float[]>>([new float[] { 0.1f, 0.2f }]));

    [Fact]
    public async Task SearchAsync_CapsTopKAtMaxTopK()
    {
        SetupEmbed();
        _qdrant.SearchAsync(
                Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
                Arg.Any<Filter?>(), Arg.Any<ulong>(),
                Arg.Any<float?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<ScoredPoint>>([]));
        var sut = BuildSut(maxTopK: 5);

        await sut.SearchAsync(new RetrievalQuery("fireball", TopK: 100), TestContext.Current.CancellationToken);

        await _qdrant.Received(1).SearchAsync(
            Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
            Arg.Any<Filter?>(), 5ul,
            Arg.Any<float?>(), Arg.Any<CancellationToken>());
    }

    // Without the edition filter a 2014 question would be answered with 2024 rules.
    [Fact]
    public async Task SearchAsync_filters_by_edition_category_book_and_name()
    {
        SetupEmbed();
        Filter? sent = null;
        _qdrant.SearchAsync(
                Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
                Arg.Do<Filter?>(f => sent = f), Arg.Any<ulong>(),
                Arg.Any<float?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<ScoredPoint>>([]));

        await BuildSut().SearchAsync(new RetrievalQuery("fireball",
            Version: DndVersion.Edition2014,
            Category: ContentCategory.Spell,
            SourceBook: "PHB",
            BookType: BookType.Core), TestContext.Current.CancellationToken);

        var must = sent!.Must.Where(c => c.Field is not null).ToDictionary(c => c.Field.Key, c => c.Field.Match.Keyword);
        Assert.Equal("Edition2014", must[QdrantPayloadFields.Version]);
        Assert.Equal("Spell", must[QdrantPayloadFields.Category]);
        Assert.Equal("PHB", must[QdrantPayloadFields.SourceBook]);
        Assert.Equal("Core", must[QdrantPayloadFields.BookType]);
        Assert.Equal(4, sent.Must.Count);
    }

    [Fact]
    public async Task SearchAsync_without_constraints_only_leaves_out_book_index_pages()
    {
        SetupEmbed();
        _qdrant.SearchAsync(
                Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
                Arg.Any<Filter?>(), Arg.Any<ulong>(),
                Arg.Any<float?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<ScoredPoint>>([]));
        var sut = BuildSut();

        await sut.SearchAsync(new RetrievalQuery("fireball"), TestContext.Current.CancellationToken);

        // An index line ("Quickened Spell (sorcerer). See Metamagic") matches a question's words and holds no rule.
        await _qdrant.Received(1).SearchAsync(
            Arg.Any<string>(), Arg.Any<ReadOnlyMemory<float>>(),
            Arg.Is<Filter?>(f => f != null && f.Must.Count == 0
                && f.MustNot.Count == 1 && f.MustNot[0].Field.Key == QdrantPayloadFields.SectionTitle
                && f.MustNot[0].Field.Match.Keywords.Strings.Contains("Index")
                && f.MustNot[0].Field.Match.Keywords.Strings.Contains("Index of Stat Blocks")),
            Arg.Any<ulong>(),
            Arg.Any<float?>(), Arg.Any<CancellationToken>());
    }

}