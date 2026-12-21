using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>A name typed in lower case finds the book's entry, whose small words are lower case. These two lookups have no
/// listing to fall back on, or only the title-cased retry. The fake's name filter is case sensitive, as Qdrant's is.</summary>
[Collection("postgres")]
public sealed class TypedNameLookupTests(PostgresFixture pg)
{
    [Fact]
    public async Task AMagicItemTypedInLowerCase_IsFound()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.MagicItem, "Cloak of Protection", "Edition2014", """{"reqAttune":true,"bonusAc":"+1"}""", "DMG");
        using var cache = new FusionCache(new FusionCacheOptions());

        var item = await new ClassDataSource(fake, new TestDb(pg), cache)
            .GetMagicItemAsync("cloak of protection", DndVersion.Edition2014, TestContext.Current.CancellationToken);

        item.Should().NotBeNull();
        item!.Name.Should().Be("Cloak of Protection");
    }

    [Fact]
    public async Task ASpellTypedInLowerCase_IsFound()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Spell, "Protection from Evil and Good", "Edition2014", """{"level":1}""");
        using var cache = new FusionCache(new FusionCacheOptions());

        var spell = await new SpellInfoService(fake, cache)
            .GetAsync("protection from evil and good", DndVersion.Edition2014, TestContext.Current.CancellationToken);

        spell.Should().NotBeNull();
    }
}
