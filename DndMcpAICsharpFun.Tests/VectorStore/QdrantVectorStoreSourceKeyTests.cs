using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.VectorStore;
using DndMcpAICsharpFun.Infrastructure.Qdrant;
using DndMcpAICsharpFun.Tests.VectorStore.Entities;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using Qdrant.Client;
using Qdrant.Client.Grpc;

using Xunit;

using DomainSparseVector = DndMcpAICsharpFun.Infrastructure.Search.SparseVector;

namespace DndMcpAICsharpFun.Tests.VectorStore;

/// <summary>
/// Integration test against a real Qdrant instance (Testcontainers) covering the
/// source_key/source_book counting and backfill methods added for the stable
/// source_key migration. Docker must be running for this test to execute.
/// </summary>
[Collection("qdrant")]
public sealed class QdrantVectorStoreSourceKeyTests : IAsyncLifetime
{
    private const string CollectionName = "dnd_blocks_source_key_test";

    private readonly QdrantFixture _fixture;
    private QdrantClient _client = null!;
    private QdrantVectorStoreService _store = null!;

    public QdrantVectorStoreSourceKeyTests(QdrantFixture fixture) => _fixture = fixture;

    public async ValueTask InitializeAsync()
    {
        var grpc = new Uri(_fixture.Container.GetGrpcConnectionString());
        _client = new QdrantClient(grpc.Host, grpc.Port);

        if (!await _client.CollectionExistsAsync(CollectionName))
        {
            await _client.CreateCollectionAsync(
                CollectionName,
                new VectorParams { Size = 4, Distance = Distance.Cosine });
        }

        var options = Options.Create(new QdrantOptions { BlocksCollectionName = CollectionName });
        var sparseState = new QdrantSparseState { SparseSupported = false };
        _store = new QdrantVectorStoreService(_client, options, sparseState, NullLogger<QdrantVectorStoreService>.Instance);
    }

    public async ValueTask DisposeAsync()
    {
        // Drop the collection so it does not stay open in the shared Qdrant container (whose file-handle limit is low).
        try { await _client.DeleteCollectionAsync(CollectionName); } catch { /* best-effort cleanup */ }
        _client.Dispose();
    }

    [Fact]
    public async Task Counts_by_source_book_then_backfill_counts_by_source_key()
    {
        var phbBlocks = Enumerable.Range(0, 3)
            .Select(i => MakeBlock("PlayerHandbook 2014", "hash-phb", i))
            .ToList();
        var mmBlocks = Enumerable.Range(0, 2)
            .Select(i => MakeBlock("Monster Manual 2014", "hash-mm", i))
            .ToList();

        await _store.UpsertBlocksAsync([.. phbBlocks, .. mmBlocks], TestContext.Current.CancellationToken);

        var bookCounts = await _store.GetSourceBookCountsAsync(TestContext.Current.CancellationToken);
        bookCounts["PlayerHandbook 2014"].Should().Be(3);
        bookCounts["Monster Manual 2014"].Should().Be(2);

        var updatedCount = await _store.SetSourceKeyForBookAsync("PlayerHandbook 2014", "PHB", TestContext.Current.CancellationToken);
        updatedCount.Should().Be(3);

        var keyCounts = await _store.GetSourceKeyCountsAsync(TestContext.Current.CancellationToken);
        keyCounts["PHB"].Should().Be(3);
        keyCounts["MM"].Should().Be(0);
    }

    [Fact]
    public async Task GetUnknownSourceKeyBooksAsync_names_the_books_with_no_key_or_a_key_outside_BookCatalog()
    {
        var ct = TestContext.Current.CancellationToken;
        // The app's collection has this index; counting per book needs it.
        await _client.CreatePayloadIndexAsync(CollectionName, "source_book", PayloadSchemaType.Keyword, cancellationToken: ct);
        var keyed = MakeBlock("Homebrew Grimoire", "hash-homebrew-drift", 0);
        keyed.Chunk = keyed.Chunk with { Metadata = keyed.Chunk.Metadata with { SourceKey = "NOT-A-REAL-CATALOG-KEY" } };
        var known = MakeBlock("Player's Handbook 2024", "hash-xphb", 0);
        known.Chunk = known.Chunk with { Metadata = known.Chunk.Metadata with { SourceKey = "XPHB" } };

        await _store.UpsertBlocksAsync([keyed, known, MakeBlock("Keyless Companion", "hash-keyless", 0)], ct);

        var books = await _store.GetUnknownSourceKeyBooksAsync(ct);

        // the collection is shared with the other test in this class, so only these three books are asserted
        books["Homebrew Grimoire"].Should().Be(1);
        books["Keyless Companion"].Should().Be(1);
        books.Should().NotContainKey("Player's Handbook 2024");
    }

    private static (BlockChunk Chunk, float[] Vector, DomainSparseVector Sparse, string FileHash) MakeBlock(
        string sourceBook, string fileHash, int index)
    {
        var metadata = new BlockMetadata(
            SourceBook: sourceBook,
            Version: DndVersion.Edition2014,
            Category: ContentCategory.Rule,
            SectionTitle: $"Section {index}",
            SectionStart: index,
            SectionEnd: index + 1,
            PageNumber: index + 1,
            BlockOrder: index,
            GlobalIndex: index);
        var chunk = new BlockChunk($"block text {index}", metadata);
        var vector = Enumerable.Range(0, 4).Select(i => (float)(index + i) / 10f).ToArray();
        var sparse = new DomainSparseVector([], []);
        return (chunk, vector, sparse, fileHash);
    }
}