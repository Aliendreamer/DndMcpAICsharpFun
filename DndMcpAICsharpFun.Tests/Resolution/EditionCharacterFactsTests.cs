using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.Persistence;

using FluentAssertions;

namespace DndMcpAICsharpFun.Tests.Resolution;

/// <summary>
/// Character facts read the campaign edition's own tables. 2024 class tables are projected from the local
/// 5etools XPHB class data (the same projection the canonical tables use), the 2024 slot tables come from
/// MulticlassSlotTableSeeder (Task 4), and the 2024 Dragonborn rule text is books/canonical/phb24.json
/// (phb24.race.dragonborn, p.186).
/// </summary>
[Collection("postgres")]
public sealed class EditionCharacterFactsTests(PostgresFixture pg) : IAsyncLifetime
{
    public Task InitializeAsync() => pg.ResetAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    private static string FiveTools => TestPaths.RepoFile("5etools");

    private async Task SeedBookTablesAsync(string sourceKey, string edition, params string[] tableIds)
    {
        var all = new FivetoolsTableProjection().BuildForBook(FiveTools, sourceKey)
            .Concat(SubclassSpellsProjector.Project(FiveTools, sourceKey));
        var tables = all.Where(t => tableIds.Contains(t.Id)).ToList();
        tables.Should().HaveCount(tableIds.Length, "the projection must produce {0}", string.Join(",", tableIds));
        var file = new CanonicalJsonFile("1", new CanonicalBookMetadata(sourceKey, edition, "x", sourceKey), [], tables, []);
        await new StructuredFactProjector(new TestDb(pg)).ProjectAsync(file, CancellationToken.None);
    }

    private async Task<(long SnapshotId, CharacterResolutionService Svc)> HeroAsync(DndVersion edition, CharacterSheet sheet)
    {
        var db = new TestDb(pg);
        var campaignId = await new CampaignRepository(db).CreateAsync(1, "C", "", edition: edition);
        var heroes = new HeroRepository(db);
        var heroId = await heroes.CreateAsync(campaignId, "Hero");
        await heroes.SaveSnapshotAsync(heroId, 1, "s1", sheet);
        var snapshotId = (await heroes.GetSnapshotsAsync(heroId)).Max(s => s.Id);
        return (snapshotId, new CharacterResolutionService(db, heroes));
    }

    private static CharacterSheet Wizard(int level) =>
        new() { Classes = [new ClassLevel { Class = "Wizard", Level = level }] };

    [Fact]
    public async Task ClassFeatures_2024_reads_phb24_table_not_ambiguous()
    {
        await SeedBookTablesAsync("PHB", "Edition2014", "phb14.table.wizard");
        await SeedBookTablesAsync("XPHB", "Edition2024", "phb24.table.wizard");
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, Wizard(5));

        var fact = await svc.ResolveForUserAsync(id, 1, "class features");

        fact.Confidence.Should().Be("ok");
        fact.Value.Should().NotContain("ambiguous");
        fact.Components.Should().ContainSingle(c => c.Label == "Wizard");
        fact.Components[0].Provenance!.BlockId.Should().StartWith("phb24.");
    }

    [Fact]
    public async Task ClassFeatures_2014_still_reads_phb14_table_when_phb24_present()
    {
        await SeedBookTablesAsync("PHB", "Edition2014", "phb14.table.wizard");
        await SeedBookTablesAsync("XPHB", "Edition2024", "phb24.table.wizard");
        var (id, svc) = await HeroAsync(DndVersion.Edition2014, Wizard(5));

        var fact = await svc.ResolveForUserAsync(id, 1, "class features");

        fact.Confidence.Should().Be("ok");
        fact.Value.Should().NotContain("ambiguous");
        fact.Components[0].Provenance!.BlockId.Should().StartWith("phb14.");
    }

    [Fact]
    public async Task ClassFeatures_2024_without_phb24_table_is_not_found_even_if_2014_exists()
    {
        await SeedBookTablesAsync("PHB", "Edition2014", "phb14.table.wizard");
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, Wizard(5));

        var fact = await svc.ResolveForUserAsync(id, 1, "class features");

        fact.Confidence.Should().Be("needsReview");
        fact.Components.Should().ContainSingle(c => c.Value.Contains("not found"));
    }

    [Fact]
    public async Task SpellSlots_2024_reads_the_2024_table()
    {
        await new MulticlassSlotTableSeeder(new TestDb(pg)).SeedAsync(default);
        // 2024 Paladin L2 has slots (Spellcasting from L1); 2014 Paladin L1 has none -> proves the 2024 half-caster table.
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Paladin", Level = 2 }] };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "spell slots");

        fact.Confidence.Should().Be("ok");
        fact.Components.Should().ContainSingle(c => c.Label == "level 1 slots" && c.Value == "2");
        fact.Components[0].Provenance!.BlockId.Should().Be("phb24.block.multiclassing");
    }

    [Theory]
    // phb24.race.dragonborn (p.186): 1d10, +1d10 at character levels 5, 11 and 17; DC 8 + Con mod + Proficiency Bonus.
    [InlineData(4, "1d10")]
    [InlineData(5, "2d10")]
    [InlineData(10, "2d10")]
    [InlineData(11, "3d10")]
    [InlineData(16, "3d10")]
    [InlineData(17, "4d10")]
    public async Task BreathWeapon_2024_dice_by_level_and_dc(int level, string dice)
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Fighter", Level = level }],
            Constitution = 16, // +3
            ResolvedChoices = new Dictionary<string, string> { ["ancestry"] = "Red" },
        };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "breath weapon");

        var pb = 2 + (level - 1) / 4;
        fact.Confidence.Should().Be("ok");
        fact.Components.Single(c => c.Label == "dice").Value.Should().Be(dice);
        fact.Components.Single(c => c.Label == "saveDC").Value.Should().Be((8 + 3 + pb).ToString());
        fact.Components.Single(c => c.Label == "damageType").Value.Should().Be("Fire");
        fact.Components.Single(c => c.Label == "saveAbility").Value.Should().Be("Dexterity");
        fact.Components.Single(c => c.Label == "breathArea").Value.Should().Contain("15-foot Cone").And.Contain("30-foot Line");
        fact.Components.Single(c => c.Label == "damageType").Provenance!.BlockId.Should().Be("phb24.race.dragonborn");
        fact.Value.Should().Contain(dice);
    }

    [Theory]
    [InlineData("Black", "Acid")]
    [InlineData("Blue", "Lightning")]
    [InlineData("Green", "Poison")]
    [InlineData("Silver", "Cold")]
    [InlineData("Brass", "Fire")]
    public async Task BreathWeapon_2024_damage_type_from_ancestry(string ancestry, string type)
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Fighter", Level = 3 }],
            ResolvedChoices = new Dictionary<string, string> { ["ancestry"] = ancestry },
        };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "breath weapon");

        fact.Components.Single(c => c.Label == "damageType").Value.Should().Be(type);
    }

    [Fact]
    public async Task SubclassSpells_2024_hero_with_a_2014_only_subclass_is_not_found()
    {
        await SeedBookTablesAsync("PHB", "Edition2014", "phb14.table.life-domain-spells");
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Cleric", Level = 5, Subclass = "Life Domain" }] };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "subclass spells");

        fact.Confidence.Should().Be("needsReview");
        fact.Components.Should().ContainSingle(c => c.Value.Contains("not found"));
    }
}
