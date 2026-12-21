using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

/// <summary>
/// Fake entity retrieval: for a Type=Class query for "Fighter" (edition-pinned Edition2014),
/// always returns a canned PHB Fighter <c>ClassFields</c> entity with a level-3 subclass slot
/// ("Martial Archetype") and a level-5 "Extra Attack" feature. Every other class query (and every
/// non-Class query) returns empty, since the (B)/(C) finding tests don't need a class entity.
/// </summary>
file sealed class FakeFighterEntityRetrievalService : IEntityRetrievalService
{
    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult<EntityFullResult?>(null);

    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
        Task.FromResult<IList<EntitySearchResult>>([]);

    public Task<DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult> ListAsync(
        EntitySearchQuery query, int cap, CancellationToken ct) =>
        Task.FromResult(new DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult(0, 0, []));

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct)
    {
        if (query.Type != EntityType.Class
            || !string.Equals(query.QueryText, "Fighter", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult<IList<EntityDiagnosticResult>>([]);

        using var doc = JsonDocument.Parse("""
            {
              "hd": { "number": 1, "faces": 10 },
              "classFeatures": [
                "Fighting Style|Fighter|PHB|1",
                "Second Wind|Fighter|PHB|1",
                "Martial Archetype|Fighter|PHB|3",
                "Extra Attack|Fighter|PHB|5"
              ],
              "subclassTitle": "Martial Archetype"
            }
            """);
        var result = new EntityDiagnosticResult(
            Id: "phb14.class.fighter",
            Type: EntityType.Class,
            Name: "Fighter",
            SourceBook: "PHB",
            Edition: "Edition2014",
            Page: 72,
            SettingTags: [],
            PointId: "point-fighter",
            Fields: doc.RootElement.Clone(),
            Score: 1.0f);
        return Task.FromResult<IList<EntityDiagnosticResult>>([result]);
    }
}

/// <summary>Records class queries; answers a 2024 Fighter (subclass at level 3) only for Edition2024.</summary>
file sealed class FakeEdition2024FighterRetrievalService : IEntityRetrievalService
{
    public readonly List<EntitySearchQuery> Queries = [];

    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult<EntityFullResult?>(null);

    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
        Task.FromResult<IList<EntitySearchResult>>([]);

    public Task<DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult> ListAsync(
        EntitySearchQuery query, int cap, CancellationToken ct) =>
        Task.FromResult(new DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult(0, 0, []));

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct)
    {
        Queries.Add(query);
        if (query.Type != EntityType.Class || query.Edition != "Edition2024")
            return Task.FromResult<IList<EntityDiagnosticResult>>([]);
        using var doc = JsonDocument.Parse("""
            {
              "hd": { "number": 1, "faces": 10 },
              "classFeatures": [
                "Fighting Style|Fighter|XPHB|1",
                "Second Wind|Fighter|XPHB|1",
                "Fighter Subclass|Fighter|XPHB|3"
              ],
              "subclassTitle": "Fighter Subclass"
            }
            """);
        return Task.FromResult<IList<EntityDiagnosticResult>>([new EntityDiagnosticResult(
            "xphb.class.fighter", EntityType.Class, "Fighter", "PHB 2024", "Edition2024", 90, [], "p",
            doc.RootElement.Clone(), 1.0f)]);
    }
}

/// <summary>
/// SEC-08-style coverage for <see cref="BuildCritiqueService"/>: ownership gating (SHIP BLOCKER),
/// the (A) untaken-choice findings (missing feature, subclass not chosen, formatting-variant
/// non-false-positive), the (B) stat-consistency finding, the (C) ability-alignment finding, and
/// the clean-build empty-findings case.
/// </summary>
[Collection("postgres")]
public sealed class BuildCritiqueServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private IDbContextFactory<AppDbContext> DbFactory()
    {
        var services = new ServiceCollection();
        services.AddDbContextFactory<AppDbContext>(opts =>
            opts.UseNpgsql(pg.Container.GetConnectionString()));
        var sp = services.BuildServiceProvider();
        return sp.GetRequiredService<IDbContextFactory<AppDbContext>>();
    }

    private BuildCritiqueService BuildService(out HeroRepository heroes, IEntityRetrievalService? retrieval = null)
    {
        var dbf = DbFactory();
        heroes = new HeroRepository(dbf, TimeProvider.System, pg.Gate);
        return new BuildCritiqueService(heroes, retrieval ?? new FakeFighterEntityRetrievalService());
    }

    private async Task<(long SnapshotId, long OwnerUserId)> SeedOwnedSnapshotAsync(
        CharacterSheet sheet, DndVersion edition = DndVersion.Edition2014)
    {
        await using var db = pg.NewContext();

        var user = new User(0, $"owner-{Guid.NewGuid():N}");
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var campaign = new DndMcpAICsharpFun.Domain.Campaign(0, user.Id, "Owned Campaign", "", DateTime.UtcNow, Edition: edition);
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync();

        var hero = new Hero(0, campaign.Id, "Test Hero", DateTime.UtcNow) { UserId = user.Id };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync();

        var snapshot = new HeroSnapshot(0, hero.Id, 1, "L1", sheet.Level, DateTime.UtcNow, sheet);
        db.HeroSnapshots.Add(snapshot);
        await db.SaveChangesAsync();

        return (snapshot.Id, user.Id);
    }

    private async Task<long> SeedUserAsync()
    {
        await using var db = pg.NewContext();
        var user = new User(0, $"other-{Guid.NewGuid():N}");
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    private static CharacterSheet FighterSheet(int level, string subclass, params string[] featureNames) => new()
    {
        Classes = [new ClassLevel { Class = "Fighter", Subclass = subclass, Level = level }],
        Strength = 15,
        Constitution = 14,
        Dexterity = 8,
        Intelligence = 8,
        Wisdom = 8,
        Charisma = 8,
        Features = [.. featureNames.Select(n => new CharacterFeature { Name = n })],
    };

    [Fact] // ownership — SHIP BLOCKER
    public async Task Critique_otherUsersSnapshot_throws()
    {
        var (snapshotId, _) = await SeedOwnedSnapshotAsync(
            FighterSheet(3, "Champion", "Fighting Style", "Second Wind"));
        var otherUserId = await SeedUserAsync();
        var service = BuildService(out _);

        await FluentActions.Awaiting(() => service.CritiqueForUserAsync(snapshotId, otherUserId, default))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Hero snapshot not found or not owned by the caller.");
    }

    [Fact] // (A) missing feature
    public async Task Level5Fighter_missingExtraAttack_isFlagged()
    {
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(
            FighterSheet(5, "Champion", "Fighting Style", "Second Wind"));
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        c.Findings.Should().Contain(f => f.Kind == CritiqueKind.UntakenChoice
            && f.Observation.Contains("Extra Attack"));

        var finding = c.Findings.First(f => f.Kind == CritiqueKind.UntakenChoice
            && f.Observation.Contains("Extra Attack"));
        finding.Cite.Should().NotBeNull();
        finding.Cite!.Name.Should().Be("Fighter");
    }

    [Fact] // (A) subclass not chosen
    public async Task Fighter3_noSubclass_isFlagged()
    {
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(
            FighterSheet(3, "", "Fighting Style", "Second Wind"));
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        c.Findings.Should().Contain(f => f.Kind == CritiqueKind.UntakenChoice
            && f.Observation.Contains("subclass", StringComparison.OrdinalIgnoreCase));
    }

    [Fact] // (A) formatting variant NOT a false positive
    public async Task FeatureNameFormattingVariant_isNotMissing()
    {
        // "Extra-Attack" (hyphen, not space) normalizes identically to "Extra Attack" via
        // EntityNameIndex.Normalize (which keeps only letters/digits), so it must count as present.
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(
            FighterSheet(5, "Champion", "Fighting Style", "Second Wind", "Extra-Attack"));
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        c.Findings.Should().NotContain(f => f.Kind == CritiqueKind.UntakenChoice
            && f.Observation.Contains("Extra Attack"));
    }

    [Fact] // (B) stat mismatch
    public async Task RecordedSaveDcDiffersFromComputed_isFlagged()
    {
        // Cleric 3: Wisdom 16 (+3), PB +2 → computed DC 8+2+3=13; recorded 11 (wrong).
        // Attack bonus and spell slots are set to their computed values so only the DC mismatch fires.
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Cleric", Subclass = "Life", Level = 3 }],
            Strength = 10,
            Constitution = 12,
            Dexterity = 10,
            Intelligence = 10,
            Wisdom = 16,
            Charisma = 10,
            SpellcastingAbility = "Wisdom",
            SpellSaveDC = 11,
            SpellAttackBonus = 5,
            SpellSlots = [4, 2, 0, 0, 0, 0, 0, 0, 0],
        };
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        c.Findings.Should().Contain(f => f.Kind == CritiqueKind.StatConsistency);
    }


    [Fact] // (B) I-1 regression: pact caster shouldn't get a false slot-mismatch finding
    public async Task Warlock3_pactSlotsRecorded_noSlotMismatchFinding()
    {
        // PHB Pact Magic: Warlock 3 has 2 slots at 2nd level — a mechanic the standard multiclass
        // slot table doesn't model. ResolveSlotSource classifies Warlock as Pact (excluded from the
        // Full/Half/Third caster set), so it resolves to SlotSource(None, 0) for a pure Warlock.
        // The slot-consistency check must be skipped entirely rather than comparing the recorded
        // (non-zero) pact slots against the computed all-zero standard table.
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Warlock", Subclass = "", Level = 3 }],
            Strength = 10,
            Constitution = 12,
            Dexterity = 10,
            Intelligence = 10,
            Wisdom = 10,
            Charisma = 16,
            SpellcastingAbility = "Charisma",
            SpellSlots = [0, 2, 0, 0, 0, 0, 0, 0, 0],
        };
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        c.Findings.Should().NotContain(f => f.Kind == CritiqueKind.StatConsistency
            && f.Observation.Contains("spell slots"));
    }

    private async Task<IReadOnlyList<CritiqueFinding>> StatFindingsAsync(CharacterSheet sheet)
    {
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _);
        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);
        return [.. c.Findings.Where(f => f.Kind == CritiqueKind.StatConsistency)];
    }

    [Fact] // the engine adds pact slots into the one slot array
    public async Task WarlockBard_PactAndTableSlots_areNotAMismatch()
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Warlock", Level = 2 }, new ClassLevel { Class = "Bard", Level = 3 }],
            Charisma = 16,
            SpellSlots = [6, 2, 0, 0, 0, 0, 0, 0, 0],
        };

        (await StatFindingsAsync(sheet)).Should().BeEmpty();
    }

    [Fact]
    public async Task StoredHandAdjustments_areNotAMismatch()
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Cleric", Level = 3 }], // PB +2, WIS +3: DC 13, attack +5
            Wisdom = 16, SpellcastingAbility = "Wisdom",
            SpellSaveDC = 14, SpellSaveDcAdjustment = 1,
            SpellAttackBonus = 6, SpellAttackAdjustment = 1,
            SpellSlots = [5, 2, 0, 0, 0, 0, 0, 0, 0], SpellSlotAdjustment = [1, 0, 0, 0, 0, 0, 0, 0, 0],
        };

        (await StatFindingsAsync(sheet)).Should().BeEmpty();
    }

    [Fact] // a +DC item: the sheet holds what the engine wrote
    public async Task ValuesTheEngineWrote_withItems_areNotAMismatch()
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Cleric", Level = 3 }],
            Wisdom = 16, SpellcastingAbility = "Wisdom",
            SpellSaveDC = 15, SpellAttackBonus = 7,
            SpellSlots = [4, 2, 0, 0, 0, 0, 0, 0, 0],
            Derived = new DerivedValues { Wis = 16, SpellSaveDC = 15, SpellAttackBonus = 7 },
        };

        (await StatFindingsAsync(sheet)).Should().BeEmpty();
    }

    [Fact] // (C) ability misalignment
    public async Task CasterHighestAbilityNotCastingAbility_isFlagged()
    {
        // Wizard casts on Intelligence, but Strength (16) outranks Intelligence (12) on the sheet.
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Wizard", Subclass = "", Level = 3 }],
            Strength = 16,
            Constitution = 12,
            Dexterity = 10,
            Intelligence = 12,
            Wisdom = 10,
            Charisma = 10,
        };
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        c.Findings.Should().Contain(f => f.Kind == CritiqueKind.AbilityAlignment);
    }


    [Fact] // (C) M-3: non-spellcasting class produces no ability-alignment finding
    public async Task NonCasterClass_hasNoAbilityAlignmentFinding()
    {
        // Fighter has no entry in MulticlassSpellcasting's ability map, so SpellcastingAbility
        // returns null and the ability-alignment check is skipped for it — even though the
        // sheet's highest ability (Strength) is not any casting ability.
        var sheet = FighterSheet(3, "Champion", "Fighting Style", "Second Wind");
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        c.Findings.Should().NotContain(f => f.Kind == CritiqueKind.AbilityAlignment);
    }

    [Fact] // clean build → no findings
    public async Task CleanBuild_hasNoFindings()
    {
        var sheet = FighterSheet(5, "Champion", "Fighting Style", "Second Wind", "Extra Attack");
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        c.Findings.Should().BeEmpty();
    }

    [Fact] // 2024 campaign: subclass due at level 3 comes from the 2024 class features
    public async Task Critique_2024Campaign_flagsSubclassDueAtLevel3_from2024Class()
    {
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(
            FighterSheet(3, "", "Fighting Style", "Second Wind"), DndVersion.Edition2024);
        var fake = new FakeEdition2024FighterRetrievalService();
        var service = BuildService(out _, fake);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        fake.Queries.Should().NotBeEmpty().And.OnlyContain(q => q.Edition == "Edition2024");
        c.Findings.Should().Contain(f => f.Kind == CritiqueKind.UntakenChoice
            && f.Observation.Contains("no subclass") && f.Observation.Contains("level 3"));
        c.Findings.First(f => f.Kind == CritiqueKind.UntakenChoice).Cite!.Source.Should().Be("PHB 2024");
    }

    [Fact] // a 2014 campaign never sees the 2024 class
    public async Task Critique_2014Campaign_doesNotUse2024Class()
    {
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(
            FighterSheet(3, "", "Fighting Style", "Second Wind"));
        var fake = new FakeEdition2024FighterRetrievalService();
        var service = BuildService(out _, fake);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var c = await service.CritiqueForUserAsync(snapshotId, ownerUserId, TestContext.Current.CancellationToken);

        fake.Queries.Should().OnlyContain(q => q.Edition == "Edition2014");
        c.Findings.Should().NotContain(f => f.Kind == CritiqueKind.UntakenChoice);
    }
}