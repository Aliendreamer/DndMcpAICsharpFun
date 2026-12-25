using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Qdrant;
using DndMcpAICsharpFun.Tests.Retrieval.Entities.Dedup;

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
    public async Task Related_lore_is_stored_read_back_and_synced_without_touching_the_vectors()
    {
        await _store.UpsertAsync([Point("mm14.monster.rl-dragon", ["mm14.lore.dragons", "mm14.lore.red"])], TestContext.Current.CancellationToken);

        var env = await _store.GetByIdAsync("mm14.monster.rl-dragon", TestContext.Current.CancellationToken);

        env!.RelatedLore.Should().Equal("mm14.lore.dragons", "mm14.lore.red");
        await _store.UpsertAsync([Point("mm14.monster.rl-empty", []), Point("mm14.monster.rl-old", null)], TestContext.Current.CancellationToken);

        (await _store.GetByIdAsync("mm14.monster.rl-empty", TestContext.Current.CancellationToken))!.RelatedLore.Should().NotBeNull().And.BeEmpty();
        (await _store.GetByIdAsync("mm14.monster.rl-old", TestContext.Current.CancellationToken))!.RelatedLore.Should().BeNull();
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
        await _store.UpsertAsync([Point("mm14.monster.rl-g1", null), Point("mm14.monster.rl-g2", null),
            Point("mm14.monster.rl-g3", null), Point("mm14.monster.rl-g4", ["mm14.lore.old"])], TestContext.Current.CancellationToken);

        updated = await _store.SetRelatedLoreAsync(new Dictionary<string, IReadOnlyList<string>>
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

    [Fact]
    public async Task Lists_find_entries_by_trait_tag_and_damage_type_also_after_a_sync_of_the_tags()
    {
        var ct = TestContext.Current.CancellationToken;
        EntityEnvelope Entry(string id, EntityType type, string fields, params string[] keywords) =>
            TestEnvelopes.Make(id, id, type, "Edition2014", sourceBook: "TAGS") with
            {
                Fields = System.Text.Json.JsonDocument.Parse(fields).RootElement,
                Keywords = keywords,
            };
        async Task<string[]> Found(EntityFilters f) =>
            [.. (await _store.ListByFilterAsync(f with { SourceBook = "TAGS" }, 20, ct)).Rows.Select(r => r.Envelope.Id).Order()];

        // The points as they were before the tags existed.
        EntityEnvelope[] bare = [Entry("t.wolf", EntityType.Monster, "{}", "Old Tag"), Entry("t.bolt", EntityType.Spell, "{}"), Entry("t.axe", EntityType.Weapon, "{}")];
        await _store.UpsertAsync([.. bare.Select(e => new EntityPoint(e, [[0.1f, 0.2f, 0.3f, 0.4f]], "hash"))], ct);

        (await _store.SetTagsAsync(
        [
            Entry("t.wolf", EntityType.Monster, "{}", "Pack Tactics", "Devil's Sight"),
            Entry("t.bolt", EntityType.Spell, """{"damageInflict":["fire","cold"]}"""),
            Entry("t.axe", EntityType.Weapon, """{"dmgType":"S"}"""),
            Entry("t.nowhere", EntityType.Monster, "{}", "Pack Tactics"),
        ], ct)).Should().Be(3, "an entry without a point is skipped");

        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        (await Found(new EntityFilters(Keyword: "pack tactics"))).Should().Equal("t.wolf");
        (await Found(new EntityFilters(Keyword: "Devil's Sight"))).Should().Equal("t.wolf");
        (await Found(new EntityFilters(Keyword: "Old Tag"))).Should().BeEmpty("the sync replaces the tags");
        (await Found(new EntityFilters(DamageType: "Fire"))).Should().Equal("t.bolt");
        (await Found(new EntityFilters(DamageType: "slashing"))).Should().Equal("t.axe");
    }
}