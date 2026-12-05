using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Qdrant;
using DndMcpAICsharpFun.Tests.Retrieval.Entities.Dedup;

using FluentAssertions;

using Microsoft.Extensions.Options;

using Qdrant.Client;
using Qdrant.Client.Grpc;

using Xunit;

namespace DndMcpAICsharpFun.Tests.VectorStore.Entities;

/// <summary>Real-Qdrant (Testcontainers) checks of the related_lore payload and the payload-only sync. Docker must be running.</summary>
[Collection("qdrant")]
public sealed class QdrantEntityRelatedLoreTests(QdrantFixture fixture) : IAsyncLifetime
{
    private const string CollectionName = "dnd_entities_related_lore_test";
    private static readonly Guid EntityNs = new("6ba7b810-9dad-11d1-80b4-00c04fd430c8");
    private QdrantClient _client = null!;
    private QdrantEntityVectorStore _store = null!;

    public async ValueTask InitializeAsync()
    {
        var grpc = new Uri(fixture.Container.GetGrpcConnectionString());
        _client = new QdrantClient(grpc.Host, grpc.Port);
        if (!await _client.CollectionExistsAsync(CollectionName))
            await _client.CreateCollectionAsync(CollectionName, QdrantEntityVectorStore.VectorParams(4));
        _store = new QdrantEntityVectorStore(_client, Options.Create(new QdrantOptions { EntitiesCollectionName = CollectionName }));
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }

    private static EntityPoint Point(string id, IReadOnlyList<string>? lore) => new(
        TestEnvelopes.Make(id, id, EntityType.Monster, "Edition2014", sourceBook: "MM") with { RelatedLore = lore },
        [[0.1f, 0.2f, 0.3f, 0.4f], [0.4f, 0.3f, 0.2f, 0.1f]], "hash");

    [Fact]
    public async Task Upsert_writes_related_lore_and_GetById_reads_it_back()
    {
        await _store.UpsertAsync([Point("mm14.monster.rl-dragon", ["mm14.lore.dragons", "mm14.lore.red"])], TestContext.Current.CancellationToken);

        var env = await _store.GetByIdAsync("mm14.monster.rl-dragon", TestContext.Current.CancellationToken);

        env!.RelatedLore.Should().Equal("mm14.lore.dragons", "mm14.lore.red");
    }

    [Fact]
    public async Task An_empty_list_round_trips_as_empty_and_a_missing_key_reads_as_null()
    {
        await _store.UpsertAsync([Point("mm14.monster.rl-empty", []), Point("mm14.monster.rl-old", null)], TestContext.Current.CancellationToken);

        (await _store.GetByIdAsync("mm14.monster.rl-empty", TestContext.Current.CancellationToken))!.RelatedLore.Should().NotBeNull().And.BeEmpty();
        (await _store.GetByIdAsync("mm14.monster.rl-old", TestContext.Current.CancellationToken))!.RelatedLore.Should().BeNull();
    }

    [Fact]
    public async Task SetRelatedLoreAsync_changes_the_payload_and_leaves_the_vector_untouched()
    {
        const string id = "mm14.monster.rl-sync";
        await _store.UpsertAsync([Point(id, null)], TestContext.Current.CancellationToken);
        var pointId = Guid.Parse(UuidV5.Create(EntityNs, System.Text.Encoding.UTF8.GetBytes(id)).ToString());
        var before = await _client.RetrieveAsync(CollectionName, [pointId], withPayload: false, withVectors: true, cancellationToken: TestContext.Current.CancellationToken);

        var updated = await _store.SetRelatedLoreAsync(
            new Dictionary<string, IReadOnlyList<string>>
            {
                [id] = ["mm14.lore.sync"],
                ["mm14.monster.rl-missing"] = ["mm14.lore.x"],
            }, TestContext.Current.CancellationToken);

        updated.Should().Be(1, "a point that does not exist is not counted");
        (await _store.GetByIdAsync(id, TestContext.Current.CancellationToken))!.RelatedLore.Should().Equal("mm14.lore.sync");
        var after = await _client.RetrieveAsync(CollectionName, [pointId], withPayload: false, withVectors: true, cancellationToken: TestContext.Current.CancellationToken);
        before.Should().HaveCount(1);
        after.Single().Vectors.Should().Be(before.Single().Vectors);
    }

    [Fact]
    public async Task SetRelatedLoreAsync_groups_points_sharing_a_list_and_counts_every_point()
    {
        await _store.UpsertAsync([Point("mm14.monster.rl-g1", null), Point("mm14.monster.rl-g2", null),
            Point("mm14.monster.rl-g3", null), Point("mm14.monster.rl-g4", ["mm14.lore.old"])], TestContext.Current.CancellationToken);

        var updated = await _store.SetRelatedLoreAsync(new Dictionary<string, IReadOnlyList<string>>
        {
            ["mm14.monster.rl-g1"] = [],
            ["mm14.monster.rl-g2"] = [],
            ["mm14.monster.rl-g3"] = ["mm14.lore.a", "mm14.lore.b"],
            ["mm14.monster.rl-g4"] = ["mm14.lore.a", "mm14.lore.b"],
        }, TestContext.Current.CancellationToken);

        updated.Should().Be(4);
        (await _store.GetByIdAsync("mm14.monster.rl-g1", TestContext.Current.CancellationToken))!.RelatedLore.Should().NotBeNull().And.BeEmpty();
        (await _store.GetByIdAsync("mm14.monster.rl-g2", TestContext.Current.CancellationToken))!.RelatedLore.Should().NotBeNull().And.BeEmpty();
        (await _store.GetByIdAsync("mm14.monster.rl-g3", TestContext.Current.CancellationToken))!.RelatedLore.Should().Equal("mm14.lore.a", "mm14.lore.b");
        (await _store.GetByIdAsync("mm14.monster.rl-g4", TestContext.Current.CancellationToken))!.RelatedLore.Should().Equal("mm14.lore.a", "mm14.lore.b");
    }
}
