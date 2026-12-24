using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Qdrant;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Options;

using Qdrant.Client;
using Qdrant.Client.Grpc;

using Xunit;

namespace DndMcpAICsharpFun.Tests.VectorStore.Entities;

/// <summary>
/// A player's "item" is any carried thing: the model asks search_entities for type Item when it means a
/// magic item (staff of power, ring of spell storing), so the Item filter covers MagicItem, Weapon and Armor
/// on real Qdrant. Docker must be running.
/// </summary>
[Collection("qdrant")]
public sealed class ItemTypeFilterIntegrationTests : IAsyncLifetime
{
    private const int VectorSize = 4;
    private static readonly float[] FixedVector = [0.1f, 0.2f, 0.3f, 0.4f];

    private readonly QdrantFixture _fixture;
    private readonly string _collectionName = $"dnd_entities_item_type_test_{Guid.NewGuid():N}";
    private QdrantClient _client = null!;
    private EntityRetrievalService _sut = null!;

    public ItemTypeFilterIntegrationTests(QdrantFixture fixture) => _fixture = fixture;

    public async ValueTask InitializeAsync()
    {
        var grpc = new Uri(_fixture.Container.GetGrpcConnectionString());
        _client = new QdrantClient(grpc.Host, grpc.Port);
        await _client.CreateCollectionAsync(_collectionName, QdrantEntityVectorStore.VectorParams(VectorSize));
        await _client.CreatePayloadIndexAsync(_collectionName, EntityPayloadFields.Type, PayloadSchemaType.Keyword);

        var store = new QdrantEntityVectorStore(_client, Options.Create(new QdrantOptions { EntitiesCollectionName = _collectionName }));
        await store.UpsertAsync(
        [
            Make("test.item.staff", EntityType.Item, "Staff"),
            Make("test.magicitem.staff-of-power", EntityType.MagicItem, "Staff of Power"),
            Make("test.weapon.quarterstaff", EntityType.Weapon, "Quarterstaff"),
            Make("test.armor.leather", EntityType.Armor, "Leather"),
            Make("test.spell.shillelagh", EntityType.Spell, "Shillelagh"),
            Make("test.spell.earth-tremor", EntityType.Spell, "Earth Tremor", "Elemental Evil Player's Companion"),
        ]);

        var rerankerOptions = Options.Create(new RerankerOptions { Enabled = false, RerankEntities = false });
        _sut = new EntityRetrievalService(
            new StubEmbeddingService(VectorSize, _ => FixedVector), store,
            Options.Create(new RetrievalOptions { MaxTopK = 50 }),
            new RerankingService(new StubReranker(), rerankerOptions), rerankerOptions,
            new SpellClassIndex("__no_5etools_dir__"));
    }

    public async ValueTask DisposeAsync()
    {
        try { await _client.DeleteCollectionAsync(_collectionName); } catch { /* best-effort cleanup */ }
        _client.Dispose();
    }

    private static EntitySearchQuery Query(EntityType type) => new(
        QueryText: "staff", Type: type, SourceBook: null, Edition: null, BookType: null, SettingTag: null,
        Keyword: null, CrNumericLte: null, CrNumericGte: null, SpellLevel: null, DamageType: null, TopK: 10);

    [Fact]
    public async Task An_item_search_covers_carried_things_and_a_magic_item_search_only_a_named_one()
    {
        var hits = await _sut.SearchAsync(Query(EntityType.Item), CancellationToken.None);

        hits.Select(h => h.Id).Should().BeEquivalentTo(
            ["test.item.staff", "test.magicitem.staff-of-power", "test.weapon.quarterstaff", "test.armor.leather"]);

        // "staff" names the plain Staff, so the type guess does not hide it; Quarterstaff is not named.
        hits = await _sut.SearchAsync(Query(EntityType.MagicItem), CancellationToken.None);

        hits.Select(h => h.Id).Should().Equal("test.item.staff", "test.magicitem.staff-of-power");
    }

    // Elemental Evil was registered without a 5etools key, so its entries carry its title: "EEPC" found none of them.
    [Fact]
    public async Task A_book_is_found_by_its_key_and_by_its_title_however_its_entries_name_it()
    {
        using var _ = new AssertionScope();
        foreach (var (book, expected) in new (string, string)[]
        {
            ("EEPC", "test.spell.earth-tremor"),
            ("Elemental Evil Player's Companion", "test.spell.earth-tremor"),
            ("DMG", "test.spell.shillelagh"),
            ("Dungeon Master's Guide 2014", "test.spell.shillelagh"),
        })
        {
            var hits = await _sut.SearchAsync(Query(EntityType.Spell) with { QueryText = "spell", SourceBook = book }, CancellationToken.None);
            hits.Select(h => h.Id).Should().Equal([expected], "{0}", book);
        }
    }

    private static EntityPoint Make(string id, EntityType type, string name, string book = "DMG")
    {
        using var doc = JsonDocument.Parse("{}");
        var envelope = new EntityEnvelope(
            Id: id, Type: type, Name: name, SourceBook: book, Edition: "2014",
            Page: null, FirstAppearedIn: new FirstAppearance(book, "2014"),
            RevisedIn: [], SettingTags: [], CanonicalText: name, Fields: doc.RootElement.Clone(),
            DataSource: "", NeedsReview: false);
        return new EntityPoint(envelope, FixedVector, $"hash-{id}");
    }
}