using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Search;

namespace DndMcpAICsharpFun.Tests.Cosmere.Fights;

/// <summary>Which stat blocks a DM can pick from.</summary>
public sealed class AdversaryBookTests
{
    internal sealed class Catalog(params CosmereEntry[] entries) : ICosmereCatalog
    {
        public Task<IReadOnlyList<CosmereEntry>> AllAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<CosmereEntry>>(entries);

        public Task<IReadOnlyList<CosmereEntry>> AllForTheFillAsync(CancellationToken ct) => throw new InvalidOperationException("This shows adventures to everyone.");
    }

    internal static CosmereEntry Block(
        string id, string name, string slug = "stormlight-handbook", string? world = "Stormlight", int? era = null, bool adventure = false,
        string kind = Adversary.Kind, string role = "Rival") =>
        new(slug, slug, world, era,
            new CosmereRecord(id, kind, name, [], 1, [], JsonDocument.Parse($$"""
                {"tier":1,"role":"{{role}}","health":12,"focus":3,"investiture":0,
                 "defenses":{"physical":12,"cognitive":11,"spiritual":10},"actions":[]}
                """).RootElement, "A made-up block.", []),
            "A made-up block.", "", 7, adventure);

    [Fact]
    public async Task It_offers_the_blocks_of_the_world_and_the_era_each_once()
    {
        var book = await AdversaryBook.ReadAsync(
            new Catalog(
                Block("hound", "Hound"), Block("again", "Hound", "the-made-up-road", adventure: true), Block("ant", "Ant", world: null),
                Block("rule", "Hound", kind: "rule"), Block("thief", "Thief", "mistborn-handbook", "Mistborn", era: 1)),
            CosmereWorld.Stormlight, null, TestContext.Current.CancellationToken);
        var second = await AdversaryBook.ReadAsync(
            new Catalog(Block("old", "Old", world: "Mistborn", era: 1), Block("new", "New", world: "Mistborn", era: 2), Block("any", "Any", world: "Mistborn")),
            CosmereWorld.Mistborn, 2, TestContext.Current.CancellationToken);

        using var scope = new AssertionScope();
        book.ToPick.Select(f => f.Adversary.Id).Should().Equal("ant", "hound");
        book.ById.Keys.Should().BeEquivalentTo("hound", "again", "ant", "thief");
        second.ToPick.Select(f => f.Adversary.Id).Should().Equal("any", "new");
    }
}