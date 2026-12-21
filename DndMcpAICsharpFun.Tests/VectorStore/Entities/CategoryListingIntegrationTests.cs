using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Qdrant;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Options;

using Qdrant.Client;

using Xunit;

namespace DndMcpAICsharpFun.Tests.VectorStore.Entities;

/// <summary>A listing by fields.category reads every entity of the type and edition on real Qdrant, in pages, however
/// far past the ordinary bounds (Retrieval:MaxTopK, one scroll page) the matches stand. Docker must be running.</summary>
[Collection("qdrant")]
public sealed class CategoryListingIntegrationTests(QdrantFixture fixture) : IAsyncLifetime
{
    private const int VectorSize = 4;
    private static readonly float[] FixedVector = [0.1f, 0.2f, 0.3f, 0.4f];
    private readonly string _collection = $"dnd_entities_category_test_{Guid.NewGuid():N}";
    private QdrantClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        var grpc = new Uri(fixture.Container.GetGrpcConnectionString());
        _client = new QdrantClient(grpc.Host, grpc.Port);
        await _client.CreateCollectionAsync(
            _collection, QdrantEntityVectorStore.VectorParams(VectorSize), cancellationToken: TestContext.Current.CancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        try { await _client.DeleteCollectionAsync(_collection); } catch { /* best-effort cleanup */ }
        _client.Dispose();
    }

    [Fact]
    public async Task ListFull_ByFieldsCategory_FindsEveryMatchPastOnePage()
    {
        var store = new QdrantEntityVectorStore(_client, Options.Create(new QdrantOptions { EntitiesCollectionName = _collection }));
        await store.UpsertAsync(
        [
            .. Enumerable.Range(0, 1100).Select(i => Make($"test.lore.other-{i}", "Adventure Types")),
            .. Enumerable.Range(0, 30).Select(i => Make($"test.lore.invocation-{i}", "Eldritch Invocations")),
        ], TestContext.Current.CancellationToken);
        var rerankerOptions = Options.Create(new RerankerOptions { Enabled = false, RerankEntities = false });
        var sut = new EntityRetrievalService(
            new StubEmbeddingService(VectorSize, _ => FixedVector), store,
            Options.Create(new RetrievalOptions { MaxTopK = 20 }),
            new RerankingService(new StubReranker(), rerankerOptions), rerankerOptions,
            new SpellClassIndex("__no_5etools_dir__"));

        var found = await sut.ListFullAsync(
            new EntitySearchQuery("x", EntityType.Lore, null, "Edition2014", null, null, null, null, null, null, null, 0,
                FieldsCategory: "Eldritch Invocations"),
            TestContext.Current.CancellationToken);

        found.Should().HaveCount(30);
    }

    private static EntityPoint Make(string id, string category)
    {
        using var doc = JsonDocument.Parse($$"""{"category":"{{category}}"}""");
        var envelope = new EntityEnvelope(
            Id: id, Type: EntityType.Lore, Name: id, SourceBook: "PHB", Edition: "Edition2014",
            Page: null, FirstAppearedIn: new FirstAppearance("PHB", "Edition2014"),
            RevisedIn: [], SettingTags: [], CanonicalText: id, Fields: doc.RootElement.Clone(),
            DataSource: "", NeedsReview: false);
        return new EntityPoint(envelope, FixedVector, $"hash-{id}");
    }
}
