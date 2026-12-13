using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.LevelUp;

using Microsoft.Extensions.Caching.Memory;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class SpellInfoTests
{
    private const string Fields = """
        {"level":2,"school":"E","time":[{"number":1,"unit":"action"}],
         "range":{"type":"point","distance":{"type":"feet","amount":30}},
         "components":{"v":true,"s":true,"m":"a morsel of food"},
         "duration":[{"type":"timed","duration":{"type":"hour","amount":24}}],
         "entries":["First paragraph.",{"type":"entries","name":"Sub","entries":["Nested."]}],
         "entriesHigherLevel":[{"type":"entries","name":"At Higher Levels","entries":["More."]}]}
        """;

    [Fact]
    public async Task Get_maps_the_spell_fields_and_caches_the_lookup()
    {
        var retrieval = new FakeLevelUpRetrieval();
        retrieval.Add(EntityType.Spell, "Animal Messenger", "Edition2014", Fields);
        using var cache = new FusionCache(new FusionCacheOptions());
        var service = new SpellInfoService(retrieval, cache);

        var info = await service.GetAsync("animal messenger", DndVersion.Edition2014, TestContext.Current.CancellationToken);
        await service.GetAsync("animal messenger", DndVersion.Edition2014, TestContext.Current.CancellationToken);

        info.Should().NotBeNull();
        info!.Name.Should().Be("Animal Messenger");
        info.Level.Should().Be(2);
        info.School.Should().Be("Enchantment");
        info.CastingTime.Should().Be("1 action");
        info.Range.Should().Be("30 feet");
        info.Components.Should().Be("V, S, M (a morsel of food)");
        info.Duration.Should().Be("24 hours");
        info.Text.Should().Be("First paragraph.\n\nSub.\n\nNested.\n\nAt Higher Levels.\n\nMore.");
        info.Source.Should().Be("PHB");
        retrieval.ListCalls.Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public async Task Get_returns_null_for_a_spell_not_in_the_books()
    {
        var retrieval = new FakeLevelUpRetrieval();
        retrieval.Add(EntityType.Spell, "Animal Messenger", "Edition2024", Fields);
        using var cache = new FusionCache(new FusionCacheOptions());
        var service = new SpellInfoService(retrieval, cache);

        (await service.GetAsync("Animal Messenger", DndVersion.Edition2014, TestContext.Current.CancellationToken)).Should().BeNull();
        (await service.GetAsync("Nonexistent", DndVersion.Edition2024, TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public void Build_reads_concentration_self_ranges_and_falls_back_to_the_canonical_text()
    {
        using var doc = System.Text.Json.JsonDocument.Parse("""
            {"level":0,"school":"V","time":[{"number":1,"unit":"bonus"}],
             "range":{"type":"cone","distance":{"type":"feet","amount":15}},
             "components":{"v":true},
             "duration":[{"type":"timed","concentration":true,"duration":{"type":"minute","amount":10}}]}
            """);
        var e = new EntityEnvelope("phb.spell.x", EntityType.Spell, "X", "PHB", "Edition2014", 1,
            new FirstAppearance("PHB", "Edition2014", 1), [], [], "canonical body", doc.RootElement.Clone());

        var info = SpellInfoService.Build(e);

        info.Level.Should().Be(0);
        info.CastingTime.Should().Be("1 bonus action");
        info.Range.Should().Be("Self (15 feet cone)");
        info.Components.Should().Be("V");
        info.Duration.Should().Be("Concentration, up to 10 minutes");
        info.Text.Should().Be("canonical body");
    }
}
