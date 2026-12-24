using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.Persistence;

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
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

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
        var campaignId = await new CampaignRepository(db, TimeProvider.System, pg.Gate).CreateAsync(1, "C", "", edition: edition);
        var heroes = new HeroRepository(db, TimeProvider.System, pg.Gate);
        var heroId = await heroes.CreateAsync(campaignId, "Hero");
        await heroes.SaveSnapshotAsync(1, heroId, 1, "s1", sheet);
        var snapshotId = (await heroes.GetSnapshotsAsync(1, heroId)).Max(s => s.Id);
        return (snapshotId, new CharacterResolutionService(db, heroes));
    }

    private static CharacterSheet Wizard(int level) =>
        new() { Classes = [new ClassLevel { Class = "Wizard", Level = level }] };

    [Fact]
    public async Task ClassFeatures_2024_reads_phb24_table_not_ambiguous()
    {
        using var _ = pg.Session.RunAsUser(1);
        await SeedBookTablesAsync("PHB", "Edition2014", "phb14.table.wizard");
        await SeedBookTablesAsync("XPHB", "Edition2024", "phb24.table.wizard");
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, Wizard(5));

        var fact = await svc.ResolveForUserAsync(id, 1, "class features", TestContext.Current.CancellationToken);

        fact.Confidence.Should().Be("ok");
        fact.Value.Should().NotContain("ambiguous");
        fact.Components.Should().ContainSingle(c => c.Label == "Wizard");
        fact.Components[0].Provenance!.BlockId.Should().StartWith("phb24.");
    }

    [Fact]
    public async Task ClassFeatures_2014_still_reads_phb14_table_when_phb24_present()
    {
        using var _ = pg.Session.RunAsUser(1);
        await SeedBookTablesAsync("PHB", "Edition2014", "phb14.table.wizard");
        await SeedBookTablesAsync("XPHB", "Edition2024", "phb24.table.wizard");
        var (id, svc) = await HeroAsync(DndVersion.Edition2014, Wizard(5));

        var fact = await svc.ResolveForUserAsync(id, 1, "class features", TestContext.Current.CancellationToken);

        fact.Confidence.Should().Be("ok");
        fact.Value.Should().NotContain("ambiguous");
        fact.Components[0].Provenance!.BlockId.Should().StartWith("phb14.");
    }

    [Fact]
    public async Task ClassFeatures_2024_without_phb24_table_is_not_found_even_if_2014_exists()
    {
        using var _ = pg.Session.RunAsUser(1);
        await SeedBookTablesAsync("PHB", "Edition2014", "phb14.table.wizard");
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, Wizard(5));

        var fact = await svc.ResolveForUserAsync(id, 1, "class features", TestContext.Current.CancellationToken);

        fact.Confidence.Should().Be("needsReview");
        fact.Components.Should().ContainSingle(c => c.Value.Contains("not found"));
    }

    [Fact]
    public async Task SpellSlots_2024_reads_the_2024_table()
    {
        using var _ = pg.Session.RunAsUser(1);
        await new MulticlassSlotTableSeeder(new TestDb(pg)).SeedAsync(TestContext.Current.CancellationToken);
        // 2024 Paladin L2 has slots (Spellcasting from L1); 2014 Paladin L1 has none -> proves the 2024 half-caster table.
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Paladin", Level = 2 }] };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "spell slots", TestContext.Current.CancellationToken);

        fact.Confidence.Should().Be("ok");
        fact.Components.Should().ContainSingle(c => c.Label == "level 1 slots" && c.Value == "2");
        fact.Components[0].Provenance!.BlockId.Should().Be("phb24.block.multiclassing");
    }

    // Source: 5etools XPHB class tables (projected as phb24.table.*): columns "Cantrips" / "Prepared Spells".
    [Fact]
    public async Task SpellCount_2024_reads_cantrips_and_prepared_spells_from_the_phb24_row()
    {
        using var _ = pg.Session.RunAsUser(1);
        await SeedBookTablesAsync("XPHB", "Edition2024", "phb24.table.wizard");
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Wizard", Level = 5 }],
            Intelligence = 16,
        };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "spell count", TestContext.Current.CancellationToken);

        // 2024 Wizard L5: 4 cantrips, 9 prepared spells (table row), not the 2014 mod+level formula.
        fact.Value.Should().Contain("9 prepared").And.Contain("4 cantrips");
        fact.Components.Should().ContainSingle(c => c.Label == "Wizard" && c.Provenance != null);
    }

    [Fact]
    public async Task ClassResources_2024_do_not_list_cantrips_or_prepared_spells()
    {
        using var _ = pg.Session.RunAsUser(1);
        await SeedBookTablesAsync("XPHB", "Edition2024", "phb24.table.bard");
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Bard", Level = 5 }] };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "class resources", TestContext.Current.CancellationToken);

        fact.Value.Should().Contain("Bardic Die");
        fact.Value.Should().NotContain("Cantrips").And.NotContain("Prepared Spells");
    }

    // phb24.race.dragonborn (p.186): 1d10, +1d10 at character levels 5, 11 and 17; DC 8 + Con mod + Proficiency Bonus.
    [Fact]
    public async Task BreathWeapon_2024_dice_by_level_and_dc()
    {
        (int Level, string Dice)[] rows = [(4, "1d10"), (5, "2d10"), (10, "2d10"), (11, "3d10"), (16, "3d10"), (17, "4d10")];

        using var user = pg.Session.RunAsUser(1);
        using var _ = new AssertionScope();
        foreach (var (level, dice) in rows)
        {
            var sheet = new CharacterSheet
            {
                Classes = [new ClassLevel { Class = "Fighter", Level = level }],
                Constitution = 16, // +3
                ResolvedChoices = new Dictionary<string, string> { ["ancestry"] = "Red" },
            };
            var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

            var fact = await svc.ResolveForUserAsync(id, 1, "breath weapon", TestContext.Current.CancellationToken);

            var pb = 2 + (level - 1) / 4;
            var row = $"level {level}";
            fact.Confidence.Should().Be("ok", row);
            fact.Components.Single(c => c.Label == "dice").Value.Should().Be(dice, row);
            fact.Components.Single(c => c.Label == "saveDC").Value.Should().Be((8 + 3 + pb).ToString(), row);
            fact.Components.Single(c => c.Label == "damageType").Value.Should().Be("Fire", row);
            fact.Components.Single(c => c.Label == "saveAbility").Value.Should().Be("Dexterity", row);
            fact.Components.Single(c => c.Label == "breathArea").Value.Should().Contain("15-foot Cone").And.Contain("30-foot Line");
            fact.Components.Single(c => c.Label == "damageType").Provenance!.BlockId.Should().Be("phb24.race.dragonborn", row);
            fact.Value.Should().Contain(dice, row);
        }
    }

    [Fact]
    public async Task BreathWeapon_2024_damage_type_from_ancestry()
    {
        (string Ancestry, string Type)[] rows =
            [("Black", "Acid"), ("Blue", "Lightning"), ("Green", "Poison"), ("Silver", "Cold"), ("Brass", "Fire")];

        using var user = pg.Session.RunAsUser(1);
        using var _ = new AssertionScope();
        foreach (var (ancestry, type) in rows)
        {
            var sheet = new CharacterSheet
            {
                Classes = [new ClassLevel { Class = "Fighter", Level = 3 }],
                ResolvedChoices = new Dictionary<string, string> { ["ancestry"] = ancestry },
            };
            var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

            var fact = await svc.ResolveForUserAsync(id, 1, "breath weapon", TestContext.Current.CancellationToken);

            fact.Components.Single(c => c.Label == "damageType").Value.Should().Be(type, $"ancestry {ancestry}");
        }
    }

    [Theory]
    [InlineData("Red Dragon", "Fire")]                        // suffix form
    [InlineData("phb24.choiceset.draconic-ancestry:Blue", "Lightning")] // choiceset:key form
    [InlineData("phb24.choiceset.draconic-ancestry:Silver Dragon", "Cold")]
    public async Task BreathWeapon_2024_parses_suffix_and_choiceset_key_forms(string ancestry, string type)
    {
        using var _ = pg.Session.RunAsUser(1);
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Fighter", Level = 3 }],
            ResolvedChoices = new Dictionary<string, string> { ["ancestry"] = ancestry },
        };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "breath weapon", TestContext.Current.CancellationToken);

        fact.Confidence.Should().Be("ok");
        fact.Components.Single(c => c.Label == "damageType").Value.Should().Be(type);
    }

    [Fact]
    public async Task SubclassSpells_2024_hero_with_a_2014_only_subclass_is_not_found()
    {
        using var _ = pg.Session.RunAsUser(1);
        await SeedBookTablesAsync("PHB", "Edition2014", "phb14.table.life-domain-spells");
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Cleric", Level = 5, Subclass = "Life Domain" }] };
        var (id, svc) = await HeroAsync(DndVersion.Edition2024, sheet);

        var fact = await svc.ResolveForUserAsync(id, 1, "subclass spells", TestContext.Current.CancellationToken);

        fact.Confidence.Should().Be("needsReview");
        fact.Components.Should().ContainSingle(c => c.Value.Contains("not found"));
    }
}