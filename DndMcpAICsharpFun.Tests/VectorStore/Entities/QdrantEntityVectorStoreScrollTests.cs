using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Qdrant;
using DndMcpAICsharpFun.Tests.Retrieval.Entities.Dedup;

using Microsoft.Extensions.Options;

using Qdrant.Client;
using Qdrant.Client.Grpc;

using Xunit;

namespace DndMcpAICsharpFun.Tests.VectorStore.Entities;

/// <summary>
/// Integration test against a real Qdrant instance (Testcontainers) covering the
/// full-corpus scroll and delete-by-ids operations added for corpus-wide entity dedup.
/// Docker must be running for this test to execute.
/// </summary>
[Collection("qdrant")]
public sealed class QdrantEntityVectorStoreScrollTests : IAsyncLifetime
{
    private const string CollectionName = "dnd_entities_scroll_test";

    private readonly QdrantFixture _fixture;
    private QdrantClient _client = null!;
    private QdrantEntityVectorStore _store = null!;

    public QdrantEntityVectorStoreScrollTests(QdrantFixture fixture) => _fixture = fixture;

    public async ValueTask InitializeAsync()
    {
        var grpc = new Uri(_fixture.Container.GetGrpcConnectionString());
        _client = new QdrantClient(grpc.Host, grpc.Port);

        if (!await _client.CollectionExistsAsync(CollectionName))
        {
            await _client.CreateCollectionAsync(
                CollectionName,
                QdrantEntityVectorStore.VectorParams(4));
        }

        var options = Options.Create(new QdrantOptions { EntitiesCollectionName = CollectionName });
        _store = new QdrantEntityVectorStore(_client, options);
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task ScrollAllAsync_returns_every_point_and_DeleteByIdsAsync_removes_only_the_targeted_ones()
    {
        var fireballCore = new EntityPoint(
            TestEnvelopes.Make("phb14.spell.fireball", "Fireball", EntityType.Spell, "Edition2014", sourceBook: "PHB"),
            Vector(1), "hash-phb");
        var fireballDuplicate = new EntityPoint(
            TestEnvelopes.Make("xge.spell.fireball", "Fireball", EntityType.Spell, "Edition2014", sourceBook: "XGE"),
            Vector(2), "hash-xge");
        var iceKnife = new EntityPoint(
            TestEnvelopes.Make("phb14.spell.ice-knife", "Ice Knife", EntityType.Spell, "Edition2014", sourceBook: "PHB"),
            Vector(3), "hash-phb");

        await _store.UpsertAsync([fireballCore, fireballDuplicate, iceKnife], TestContext.Current.CancellationToken);

        var all = await _store.ScrollAllAsync(TestContext.Current.CancellationToken);
        all.Should().HaveCount(3);
        all.Select(h => h.Envelope.Id).Should().BeEquivalentTo(
        [
            fireballCore.Envelope.Id,
            fireballDuplicate.Envelope.Id,
            iceKnife.Envelope.Id,
        ]);
        all.Should().OnlyContain(h => h.Score == 0f);

        await _store.DeleteByIdsAsync([fireballDuplicate.Envelope.Id], TestContext.Current.CancellationToken);

        (await _store.GetByIdAsync(fireballDuplicate.Envelope.Id, TestContext.Current.CancellationToken)).Should().BeNull();

        var remaining = await _store.ScrollAllAsync(TestContext.Current.CancellationToken);
        remaining.Should().HaveCount(2);
        remaining.Select(h => h.Envelope.Id).Should().BeEquivalentTo(
        [
            fireballCore.Envelope.Id,
            iceKnife.Envelope.Id,
        ]);

        // The stale purge removes only the book's points not written by the current run.
        static EntityPoint P(string id, string book, string ds, string hash) => new(
            TestEnvelopes.Make(id, id, EntityType.Spell, "Edition2014", sourceBook: book, dataSource: ds), Vector(1), hash);
        await _store.UpsertAsync([
            P("tce.class.primal-paths", "TCE", "llm", ""),
            P("tce.spell.old", "TCE", "programmatic", "oldhash"),
            P("tce.spell.new", "TCE", "programmatic", "newhash"),
            P("phb14.spell.fireball", "PHB", "llm", ""),
        ], TestContext.Current.CancellationToken);

        await _store.DeleteStaleForBookAsync("TCE", "newhash", TestContext.Current.CancellationToken);

        var left = await _store.ScrollAllAsync(TestContext.Current.CancellationToken);
        left.Select(h => h.Envelope.Id).Should().BeEquivalentTo(
            ["tce.spell.new", "phb14.spell.fireball", iceKnife.Envelope.Id]);
    }

    private static float[] Vector(int seed) =>
        Enumerable.Range(0, 4).Select(i => (float)(seed + i) / 10f).ToArray();
}