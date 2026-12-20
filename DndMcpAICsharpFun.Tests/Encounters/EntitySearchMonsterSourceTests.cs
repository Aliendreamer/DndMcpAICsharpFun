using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class EntitySearchMonsterSourceTests
{
    private static EntityDiagnosticResult DiagnosticHit(string id, string name, string fieldsJson) =>
        new(id, EntityType.Monster, name, "MM", "Edition2014", null,
            Array.Empty<string>(), $"point-{id}", JsonDocument.Parse(fieldsJson).RootElement, 0.9f);

    [Fact]
    public async Task FindAsync_maps_a_monster_results_cr_to_the_right_xp()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        var hit = DiagnosticHit("mm.monster.ogre", "Ogre", """{"cr":"3"}""");
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult> { hit });

        var source = new EntitySearchMonsterSource(search);

        var result = await source.FindAsync(
            DndVersion.Edition2014, crGte: 0, crLte: 10, theme: null, srdOnly: false, limit: 10, CancellationToken.None);

        result.Should().ContainSingle();
        result[0].Id.Should().Be("mm.monster.ogre");
        result[0].Cr.Should().Be(3);
        result[0].Xp.Should().Be(700); // EncounterMath.CrToXp(3) == 700
    }

    [Fact]
    public async Task FindAsync_maps_a_fractional_cr_string_to_the_right_xp()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        var hit = DiagnosticHit("mm.monster.rat", "Giant Rat", """{"cr":"1/8"}""");
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult> { hit });

        var source = new EntitySearchMonsterSource(search);

        var result = await source.FindAsync(
            DndVersion.Edition2014, crGte: 0, crLte: 1, theme: null, srdOnly: false, limit: 10, CancellationToken.None);

        result.Should().ContainSingle();
        result[0].Cr.Should().Be(0.125);
        result[0].Xp.Should().Be(25);
    }

    [Fact]
    public async Task FindAsync_skips_results_with_no_usable_cr()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        var hit = DiagnosticHit("mm.monster.mystery", "Mystery", "{}"); // no "cr" property at all
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult> { hit });

        var source = new EntitySearchMonsterSource(search);

        var result = await source.FindAsync(
            DndVersion.Edition2014, crGte: 0, crLte: 10, theme: null, srdOnly: false, limit: 10, CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task FindAsync_forwards_the_monster_filters_into_the_query()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult>());

        var source = new EntitySearchMonsterSource(search);

        await source.FindAsync(
            DndVersion.Edition2024, crGte: 1.5, crLte: 6, theme: "Undead", srdOnly: true, limit: 25, CancellationToken.None);

        await search.Received(1).SearchDiagnosticAsync(
            Arg.Is<EntitySearchQuery>(q =>
                q.Type == EntityType.Monster &&
                q.Edition == "Edition2024" &&
                q.Keyword == null &&
                q.QueryText == "Undead" &&
                q.CrNumericGte == 1.5 &&
                q.CrNumericLte == 6 &&
                q.Srd == true &&
                q.TopK == 100),
            Arg.Any<CancellationToken>());
    }

    private static SourceFixture Stub(params (string id, string name, string fields)[] hits)
    {
        var search = Substitute.For<IEntityRetrievalService>();
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(hits.Select(h => DiagnosticHit(h.id, h.name, h.fields)).ToList());
        return new SourceFixture(search, new EntitySearchMonsterSource(search));
    }

    private sealed record SourceFixture(IEntityRetrievalService Search, EntitySearchMonsterSource Source);

    private static Task<IReadOnlyList<MonsterRef>> Find(EntitySearchMonsterSource src, string theme) =>
        src.FindAsync(DndVersion.Edition2014, 0, 10, theme, false, 10, TestContext.Current.CancellationToken);

    [Fact]
    public async Task Theme_is_not_sent_as_keyword()
    {
        var s = Stub();
        await Find(s.Source, "goblin");
        await s.Search.Received(1).SearchDiagnosticAsync(
            Arg.Is<EntitySearchQuery>(q => q.Keyword == null), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Theme_matches_tag()
    {
        var s = Stub(("mm.monster.bugbear", "Bugbear", """{"cr":"1","type":{"type":"humanoid","tags":["goblinoid"]}}"""));
        (await Find(s.Source, "goblin")).Should().ContainSingle();
    }

    [Fact]
    public async Task Theme_matches_string_type()
    {
        var s = Stub(("mm.monster.ghoul", "Ghoul", """{"cr":"1","type":"undead"}"""));
        (await Find(s.Source, "Undead")).Should().ContainSingle();
    }

    [Fact]
    public async Task Theme_plural_matches()
    {
        var s = Stub(("mm.monster.goblin", "Goblin", """{"cr":"1/4","type":"humanoid"}"""));
        (await Find(s.Source, "goblins")).Should().ContainSingle();
    }

    [Fact]
    public async Task Theme_no_match_drops()
    {
        var s = Stub(("mm.monster.ogre", "Ogre", """{"cr":"2","type":"giant"}"""));
        (await Find(s.Source, "goblin")).Should().BeEmpty();
    }
}