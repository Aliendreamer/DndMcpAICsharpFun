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
            DndVersion.Edition2024, crGte: 1.5, crLte: 6, theme: null, srdOnly: true, limit: 25, CancellationToken.None);

        await search.Received(1).SearchDiagnosticAsync(
            Arg.Is<EntitySearchQuery>(q =>
                q.Type == EntityType.Monster &&
                q.Edition == "Edition2024" &&
                q.Keyword == null &&
                q.QueryText == "monster" &&
                q.CrNumericGte == 1.5 &&
                q.CrNumericLte == 6 &&
                q.Srd == true &&
                q.TopK == 25),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Themed_search_lists_by_filter_not_by_semantic_search()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        search.ListFullAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityEnvelope> { Envelope("mm.monster.goblin", "Goblin", """{"cr":"1/4","type":"humanoid"}""") });
        var source = new EntitySearchMonsterSource(search);

        var result = await source.FindAsync(
            DndVersion.Edition2024, crGte: 0, crLte: 1, theme: "goblin", srdOnly: true, limit: 5, CancellationToken.None);

        result.Should().ContainSingle().Which.Name.Should().Be("Goblin");
        await search.Received(1).ListFullAsync(
            Arg.Is<EntitySearchQuery>(q =>
                q.Type == EntityType.Monster && q.Edition == "Edition2024" && q.Keyword == null &&
                q.CrNumericGte == 0 && q.CrNumericLte == 1 && q.Srd == true),
            Arg.Any<CancellationToken>());
        await search.DidNotReceiveWithAnyArgs().SearchDiagnosticAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Themed_search_finds_a_match_beyond_the_first_twenty_listed()
    {
        var listed = Enumerable.Range(0, 60)
            .Select(i => Envelope($"mm.monster.filler{i}", $"Filler {i}", """{"cr":"1","type":"beast"}"""))
            .Append(Envelope("mm.monster.goblin", "Goblin Boss", """{"cr":"1","type":"humanoid"}"""))
            .ToList();
        var search = Substitute.For<IEntityRetrievalService>();
        search.ListFullAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>()).Returns(listed);

        var result = await new EntitySearchMonsterSource(search).FindAsync(
            DndVersion.Edition2014, 0, 10, "goblin", false, 10, CancellationToken.None);

        result.Should().ContainSingle().Which.Name.Should().Be("Goblin Boss");
    }

    [Fact]
    public async Task Whitespace_theme_counts_as_no_theme()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult>());

        await new EntitySearchMonsterSource(search).FindAsync(
            DndVersion.Edition2014, 0, 10, "   ", false, 10, CancellationToken.None);

        await search.Received(1).SearchDiagnosticAsync(
            Arg.Is<EntitySearchQuery>(q => q.QueryText == "monster" && q.TopK == 10), Arg.Any<CancellationToken>());
        await search.DidNotReceiveWithAnyArgs().ListFullAsync(default!, TestContext.Current.CancellationToken);
    }

    private static EntityEnvelope Envelope(string id, string name, string fieldsJson) =>
        new(id, EntityType.Monster, name, "MM", "Edition2014", null, new FirstAppearance("MM", "Edition2014"),
            [], [], "", JsonDocument.Parse(fieldsJson).RootElement);

    private static SourceFixture Stub(params (string id, string name, string fields)[] hits)
    {
        var search = Substitute.For<IEntityRetrievalService>();
        search.ListFullAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(hits.Select(h => Envelope(h.id, h.name, h.fields)).ToList());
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
        await s.Search.Received(1).ListFullAsync(
            Arg.Is<EntitySearchQuery>(q => q.Keyword == null), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("orc warband", "Orc War Chief", """{"cr":"4","type":"humanoid"}""")]
    [InlineData("wolves", "Wolf", """{"cr":"1/4","type":"beast"}""")]
    [InlineData("harpies", "Harpy", """{"cr":"1","type":"monstrosity"}""")]
    [InlineData("undead crypt", "Ghoul", """{"cr":"1","type":"undead"}""")]
    [InlineData("goblin", "Hobgoblin", """{"cr":"1/2","type":{"type":"humanoid","tags":["goblinoid"]}}""")]
    [InlineData("goblin", "Goblin Boss", """{"cr":"1","type":"humanoid"}""")]
    [InlineData("a b", "Ogre", """{"cr":"2","type":"giant"}""")] // no word of 3+ letters: no theme
    public async Task Theme_words_keep(string theme, string name, string fields)
    {
        var s = Stub(("mm.monster.x", name, fields));
        (await Find(s.Source, theme)).Should().ContainSingle();
    }

    [Theory]
    [InlineData("rats", "Chuul", """{"cr":"4","type":"aberration"}""")]
    [InlineData("ant", "Hill Giant", """{"cr":"5","type":"giant"}""")]
    public async Task Theme_words_drop(string theme, string name, string fields)
    {
        var s = Stub(("mm.monster.x", name, fields));
        (await Find(s.Source, theme)).Should().BeEmpty();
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