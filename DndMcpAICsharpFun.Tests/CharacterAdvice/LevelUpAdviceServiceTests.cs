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
/// Fake entity retrieval: for a Type=Class query, always returns a single canned Fighter
/// <c>ClassFields</c> entity (Hd + a couple classFeatures) regardless of query text — the
/// ownership/candidate/dip-validity logic under test does not depend on which real entity a
/// class name resolves to. All other queries (subclass/feat/spell option lookups) return empty,
/// since option-filling is not what these tests exercise.
/// </summary>
file static class ClassEnvelope
{
    /// <summary>A stored class entity as the payload listing returns it.</summary>
    public static EntityEnvelope Make(string id, string name, string book, string edition, int page, JsonElement fields) =>
        new(id, EntityType.Class, name, book, edition, page, new FirstAppearance(book, edition, page), [], [], "", fields);
}

file sealed class FakeEntityRetrievalService : IEntityRetrievalService
{
    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult<EntityFullResult?>(null);

    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
        Task.FromResult<IList<EntitySearchResult>>([]);

    public Task<DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult> ListAsync(
        EntitySearchQuery query, int cap, CancellationToken ct) =>
        Task.FromResult(new DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult(0, 0, []));

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
        throw new NotSupportedException("the class lookup is by name, not by embedding");

    public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
    {
        if (query.Type != EntityType.Class || query.Name is null)
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);

        // Echoes the queried class name back as the entity's Name, so every queried class is
        // "in the corpus" under the stricter exact-name-match grounding rule.
        var className = query.Name;
        var slug = className.ToLowerInvariant();
        using var doc = JsonDocument.Parse($$"""
            {
              "hd": { "number": 1, "faces": 10 },
              "classFeatures": [
                "Fighting Style|{{className}}|PHB|1",
                "Second Wind|{{className}}|PHB|1"
              ],
              "subclassTitle": "Martial Archetype"
            }
            """);
        return Task.FromResult<IReadOnlyList<EntityEnvelope>>(
            [ClassEnvelope.Make($"phb14.class.{slug}", className, "PHB", "Edition2014", 72, doc.RootElement.Clone())]);
    }
}

/// <summary>The canned class lookup of <see cref="FakeEntityRetrievalService"/>, plus a warlock spell list
/// with one spell per level 1 to 9, filtered by the query's spell level like the real list.</summary>
file sealed class FakeSpellListRetrievalService : IEntityRetrievalService
{
    private readonly FakeEntityRetrievalService _inner = new();

    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => _inner.GetByIdAsync(id, ct);

    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
        _inner.SearchAsync(query, ct);

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
        _inner.SearchDiagnosticAsync(query, ct);

    public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct) =>
        _inner.ListFullAsync(query, ct);

    public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct)
    {
        IReadOnlyList<EntitySetRow> rows = Enumerable.Range(1, 9)
            .Where(l => query.SpellLevel is null || query.SpellLevel == l)
            .Select(l => new EntitySetRow($"phb14.spell.l{l}", EntityType.Spell, $"Warlock Spell {l}", "PHB", 1, null, l, null))
            .ToList();
        return Task.FromResult(new EntitySetResult(rows.Count, rows.Count, rows));
    }
}

/// <summary>
/// Always returns a "Warlock" class entity regardless of the query — simulates the corpus
/// containing some class but never the one actually requested (e.g. Barbarian/Fighter absent).
/// Used to prove the exact-name-match-or-skip fix: the wrong-named candidate must never be
/// silently used to ground advice.
/// </summary>
file sealed class FakeWrongClassEntityRetrievalService : IEntityRetrievalService
{
    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult<EntityFullResult?>(null);

    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
        Task.FromResult<IList<EntitySearchResult>>([]);

    public Task<DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult> ListAsync(
        EntitySearchQuery query, int cap, CancellationToken ct) =>
        Task.FromResult(new DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult(0, 0, []));

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
        throw new NotSupportedException("the class lookup is by name, not by embedding");

    public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
    {
        if (query.Type != EntityType.Class)
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);

        // Answers Warlock whatever name was asked for, like a corpus that never holds the requested class.
        using var doc = JsonDocument.Parse("""
            {
              "hd": { "number": 1, "faces": 8 },
              "classFeatures": [
                "Otherworldly Patron|Warlock|PHB|1",
                "Pact Magic|Warlock|PHB|1"
              ],
              "subclassTitle": "Otherworldly Patron"
            }
            """);
        return Task.FromResult<IReadOnlyList<EntityEnvelope>>(
            [ClassEnvelope.Make("phb14.class.warlock", "Warlock", "PHB", "2014", 106, doc.RootElement.Clone())]);
    }
}


/// <summary>
/// Returns TWO same-named class entities for a Type=Class query: a wrong-edition Edition2024
/// entity (hd d8) FIRST, and the correct Edition2014 entity (hd d10, matching the real PHB
/// Fighter) second. Proves the edition pin in <see cref="LevelUpAdviceService"/> (the
/// <c>LevelUpEdition = "Edition2014"</c> constant): the slot tables (<see cref="DndMcpAICsharpFun.Features.Resolution.MulticlassSlotTableSeeder"/>)
/// and <see cref="DndMcpAICsharpFun.Features.Resolution.MulticlassRules"/> are PHB-2014-only, so a
/// naive first-name-match (ignoring edition) would silently ground HP math on the wrong (2024)
/// hit die. Putting the wrong edition first makes this test fail without the fix — a
/// non-vacuous proof.
/// </summary>
file sealed class FakeMultiEditionClassRetrievalService : IEntityRetrievalService
{
    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult<EntityFullResult?>(null);

    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
        Task.FromResult<IList<EntitySearchResult>>([]);

    public Task<DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult> ListAsync(
        EntitySearchQuery query, int cap, CancellationToken ct) =>
        Task.FromResult(new DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult(0, 0, []));

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
        throw new NotSupportedException("the class lookup is by name, not by embedding");

    public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
    {
        if (query.Type != EntityType.Class || query.Name is null)
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);

        var className = query.Name;
        var slug = className.ToLowerInvariant();

        using var doc2024 = JsonDocument.Parse("""
            {
              "hd": { "number": 1, "faces": 8 },
              "classFeatures": [],
              "subclassTitle": "Martial Archetype"
            }
            """);
        using var doc2014 = JsonDocument.Parse($$"""
            {
              "hd": { "number": 1, "faces": 10 },
              "classFeatures": [
                "Fighting Style|{{className}}|PHB|1",
                "Second Wind|{{className}}|PHB|1"
              ],
              "subclassTitle": "Martial Archetype"
            }
            """);

        var wrongEdition = ClassEnvelope.Make($"phb24.class.{slug}", className, "PHB", "Edition2024", 72, doc2024.RootElement.Clone());
        var correctEdition = ClassEnvelope.Make($"phb14.class.{slug}", className, "PHB", "Edition2014", 72, doc2014.RootElement.Clone());

        // Wrong edition listed FIRST: a service that just took FirstOrDefault(name match) without
        // filtering on edition would ground on the 2024 (d8) entity instead of the 2014 (d10) one.
        return Task.FromResult<IReadOnlyList<EntityEnvelope>>([wrongEdition, correctEdition]);
    }
}

/// <summary>
/// Edition-honouring fake: records every class/subclass query and answers with an entity whose
/// Edition is the QUERIED edition (the way the real store filters). Artificer is absent from 2024.
/// </summary>
file sealed class FakeEditionEchoRetrievalService : IEntityRetrievalService
{
    public readonly List<EntitySearchQuery> Queries = [];

    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult<EntityFullResult?>(null);

    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
        Task.FromResult<IList<EntitySearchResult>>([]);

    public Task<DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult> ListAsync(
        EntitySearchQuery query, int cap, CancellationToken ct) =>
        Task.FromResult(new DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult(0, 0, []));

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
        throw new NotSupportedException("the class lookup is by name, not by embedding");

    public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
    {
        Queries.Add(query);
        if (query.Type != EntityType.Class || query.Name is null)
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);
        if (query.Edition == "Edition2024" && query.Name == "Artificer")
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);

        using var doc = JsonDocument.Parse($$"""
            {
              "hd": { "number": 1, "faces": 10 },
              "classFeatures": [ "Fighting Style|{{query.Name}}|PHB|1" ],
              "subclassTitle": "Martial Archetype"
            }
            """);
        return Task.FromResult<IReadOnlyList<EntityEnvelope>>(
            [ClassEnvelope.Make($"x.class.{query.Name.ToLowerInvariant()}", query.Name,
                query.Edition == "Edition2024" ? "PHB 2024" : "PHB", query.Edition!, 1, doc.RootElement.Clone())]);
    }
}

/// <summary>
/// SEC-08-style coverage for <see cref="LevelUpAdviceService"/>: ownership gating (SHIP BLOCKER),
/// candidate construction for existing classes, and the illegal-dip contract — an ineligible
/// multiclass dip (failing <see cref="DndMcpAICsharpFun.Features.Resolution.MulticlassRules.CanMulticlassInto"/>)
/// is excluded from <see cref="LevelUpAdvice.Candidates"/> entirely rather than surfaced as a
/// recommendation. Entity retrieval is faked (a canned Fighter <c>ClassFields</c>); Qdrant is not
/// exercised here — see <c>EntityOptionProviderIntegrationTests</c> for that.
/// </summary>
[Collection("postgres")]
public sealed class LevelUpAdviceServiceTests(PostgresFixture pg) : IAsyncLifetime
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

    private LevelUpAdviceService BuildService(out HeroRepository heroes, IEntityRetrievalService? retrieval = null)
    {
        var dbf = DbFactory();
        heroes = new HeroRepository(dbf, TimeProvider.System, pg.Gate);
        retrieval ??= new FakeEntityRetrievalService();
        return new LevelUpAdviceService(heroes, new LevelUpPlanner(), new EntityOptionProvider(retrieval),
            new DndMcpAICsharpFun.Tests.Resolution.MulticlassFixtures.FixtureClassData());
    }

    /// <summary>
    /// Seeds a full ownership chain (User → Campaign → Hero → HeroSnapshot) with the given sheet
    /// and returns the snapshot id together with the id of the user that owns it.
    /// </summary>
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

    private static CharacterSheet FighterSheet(int strength = 15) => new()
    {
        Classes = [new ClassLevel { Class = "Fighter", Subclass = "", Level = 3 }],
        Strength = strength,
        Constitution = 14,
        Dexterity = 8,
        Intelligence = 8,
        Wisdom = 8,
        Charisma = 8,
    };

    [Fact]
    public async Task PlanForUser_otherUsersSnapshot_throws()
    {
        var (snapshotId, _) = await SeedOwnedSnapshotAsync(FighterSheet());
        var otherUserId = await SeedUserAsync();
        var service = BuildService(out _);

        await FluentActions.Awaiting(() =>
                service.PlanForUserAsync(snapshotId, otherUserId, null, considerDip: false, default))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Hero snapshot not found or not owned by the caller.");
    }

    [Fact]
    public async Task PlanForUser_ownerGetsCandidateForEachClass()
    {
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(FighterSheet());
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(snapshotId, ownerUserId, null, considerDip: false, TestContext.Current.CancellationToken);

        advice.HeroSnapshotId.Should().Be(snapshotId);
        advice.Candidates.Should().Contain(c => c.ClassName == "Fighter" && !c.IsNewClassDip);
        advice.Candidates.Should().OnlyContain(c => c.DipValidity == null);
    }

    [Fact]
    public async Task ConsiderDip_illegalDip_isExcludedFromCandidates_notRecommended()
    {
        // Wizard requires Intelligence 13+ (MulticlassRules.Prereqs); Intelligence 8 here fails it,
        // so Wizard must never appear as a dip candidate — it is excluded, not silently invented
        // and not surfaced as an allowed recommendation.
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(FighterSheet());
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(snapshotId, ownerUserId, null, considerDip: true, TestContext.Current.CancellationToken);

        advice.Candidates.Should().NotContain(c => c.ClassName == "Wizard");

        // Non-vacuity: an eligible dip (Strength 15 satisfies Barbarian's prereq) IS offered,
        // proving the dip path runs and isn't just filtering everything out.
        advice.Candidates.Should().Contain(c => c.ClassName == "Barbarian" && c.IsNewClassDip
            && c.DipValidity != null && c.DipValidity.Allowed);
    }

    [Fact]
    public async Task ConsiderDip_targetClassSet_onlyThatClassDipIsCandidate()
    {
        // Str 15 makes Barbarian eligible; Cha 15 also makes Bard (and Sorcerer/Warlock) eligible.
        // With targetClass="Barbarian" set, only the Barbarian dip should surface — targetClass
        // scopes the dip search too, so it never balloons into a whole-roster suggestion list.
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Fighter", Subclass = "", Level = 3 }],
            Strength = 15,
            Constitution = 14,
            Dexterity = 8,
            Intelligence = 8,
            Wisdom = 8,
            Charisma = 15,
        };
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(
            snapshotId, ownerUserId, targetClass: "Barbarian", considerDip: true, TestContext.Current.CancellationToken);

        advice.Candidates.Should().Contain(c => c.ClassName == "Barbarian" && c.IsNewClassDip);
        advice.Candidates.Should().NotContain(c => c.ClassName == "Bard");
    }

    [Fact]
    public async Task PlanForUser_classEntityNameMismatch_candidateIsSkipped_notGroundedOnWrongClass()
    {
        // The corpus only ever returns a "Warlock" class entity, never the requested "Barbarian".
        // The old fallback (`?? classResults[0]`) would have grounded the advice on Warlock's
        // hit die/features while mislabeling the candidate "Barbarian". The fix must skip the
        // candidate entirely rather than ground it on the wrong class.
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(FighterSheet());
        var service = BuildService(out _, new FakeWrongClassEntityRetrievalService());

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(
            snapshotId, ownerUserId, targetClass: "Barbarian", considerDip: true, TestContext.Current.CancellationToken);

        // Non-vacuous: with targetClass="Barbarian" the only possible candidate is the Barbarian
        // dip (Fighter is filtered out by targetClass, Warlock is never a requested class), so an
        // empty result proves the mismatch was actually detected and the candidate was skipped —
        // not that the candidate list is empty for some unrelated reason.
        advice.Candidates.Should().BeEmpty();
        advice.Candidates.Should().NotContain(c => c.ClassName == "Barbarian");
    }


    [Fact]
    public async Task PlanForUser_corpusHasBothEditions_groundsOnEdition2014NotEdition2024()
    {
        // The corpus returns a wrong-edition (Edition2024, d8 hit die) Fighter entity FIRST and
        // the correct Edition2014 (d10 hit die) Fighter entity second, for the same name query.
        // The slot tables (MulticlassSlotTableSeeder) and MulticlassRules are PHB-2014-only, so
        // the service must pin the lookup to Edition2014 rather than taking whichever same-named
        // entity comes first. If the edition pin were removed, this test would ground HP math on
        // the 2024 (d8) entity and fail.
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(FighterSheet());
        var service = BuildService(out _, new FakeMultiEditionClassRetrievalService());

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(snapshotId, ownerUserId, null, considerDip: false, TestContext.Current.CancellationToken);

        var fighter = advice.Candidates.Should().ContainSingle(c => c.ClassName == "Fighter" && !c.IsNewClassDip)
            .Subject;
        fighter.Delta.HpRollFormula.Should().Be("1d10",
            "the grounded class entity must be the Edition2014 Fighter (d10 hit die), not the Edition2024 one (d8)");
    }

    [Fact]
    public async Task PlanForUser_2024Campaign_searchesAndGroundsOnEdition2024()
    {
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(FighterSheet(), DndVersion.Edition2024);
        var fake = new FakeEditionEchoRetrievalService();
        var service = BuildService(out _, fake);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(snapshotId, ownerUserId, null, considerDip: false, TestContext.Current.CancellationToken);

        advice.Edition.Should().Be("Edition2024");
        advice.Candidates.Should().ContainSingle(c => c.ClassName == "Fighter");
        fake.Queries.Should().NotBeEmpty().And.OnlyContain(q => q.Edition == "Edition2024");
    }

    [Fact]
    public async Task PlanForUser_2014Campaign_searchesEdition2014()
    {
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(FighterSheet());
        var fake = new FakeEditionEchoRetrievalService();
        var service = BuildService(out _, fake);

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        await service.PlanForUserAsync(snapshotId, ownerUserId, null, considerDip: false, TestContext.Current.CancellationToken);

        fake.Queries.Should().NotBeEmpty().And.OnlyContain(q => q.Edition == "Edition2014");
    }

    [Fact]
    public async Task Advice_fills_arcanum_with_that_level()
    {
        var sheet = new CharacterSheet { Constitution = 14 };
        sheet.SetSingleClass("Warlock", "", 14);
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _, new FakeSpellListRetrievalService());

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(snapshotId, ownerUserId, null, considerDip: false, TestContext.Current.CancellationToken);

        var arcanum = advice.Candidates.Single(c => c.ClassName == "Warlock").Delta.OpenChoices
            .Single(c => c.Label == "Mystic Arcanum: one level-8 spell");
        arcanum.Options.Should().NotBeEmpty().And.OnlyContain(o => o.Name == "Warlock Spell 8");
    }

    [Fact]
    public async Task PlanForUser_2024Campaign_usesThe2024SlotTable()
    {
        // 2024 Paladin has spell slots at level 1 (PHB 2024 Paladin table: 2 first-level slots);
        // the 2014 half-caster table has none until level 2.
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Paladin", Subclass = "", Level = 1 }],
            Strength = 15,
            Constitution = 14,
            Charisma = 13,
            Dexterity = 8,
            Intelligence = 8,
            Wisdom = 8,
        };
        var (id2024, owner2024) = await SeedOwnedSnapshotAsync(sheet, DndVersion.Edition2024);
        var (id2014, owner2014) = await SeedOwnedSnapshotAsync(sheet, DndVersion.Edition2014);
        var service = BuildService(out _, new FakeEditionEchoRetrievalService());

        LevelUpAdvice a2024, a2014;
        using (pg.Session.RunAsUser(owner2024))
            a2024 = await service.PlanForUserAsync(id2024, owner2024, null, considerDip: false, TestContext.Current.CancellationToken);
        using (pg.Session.RunAsUser(owner2014))
            a2014 = await service.PlanForUserAsync(id2014, owner2014, null, considerDip: false, TestContext.Current.CancellationToken);

        var before2024 = a2024.Candidates.Single().Delta.SpellSlotsBefore;
        var before2014 = a2014.Candidates.Single().Delta.SpellSlotsBefore;
        before2024.Should().Equal(
            DndMcpAICsharpFun.Features.Resolution.MulticlassSlotTableSeeder.SlotsForCasterLevel(
                DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.ResolveSlotSource(
                    sheet.Classes, DndVersion.Edition2024), DndVersion.Edition2024));
        before2024.Should().NotEqual(before2014, "the 2024 and 2014 half-caster tables differ at level 1");
    }

    [Fact]
    public async Task PlanForUser_2024Campaign_artificerHero_saysNotIn2024Books()
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Artificer", Subclass = "", Level = 3 }],
            Intelligence = 15,
            Constitution = 14,
        };
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet, DndVersion.Edition2024);
        var service = BuildService(out _, new FakeEditionEchoRetrievalService());

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(snapshotId, ownerUserId, null, considerDip: false, TestContext.Current.CancellationToken);

        advice.Candidates.Should().BeEmpty();
        advice.Notes.Should().ContainSingle().Which.Should().Contain("Artificer").And.Contain("2024");
    }

    [Fact]
    public async Task PlanForUser_2014Campaign_missingClass_noNote_andJsonHasNoNotesKey()
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Homebrewer", Subclass = "", Level = 3 }],
            Constitution = 14,
        };
        var (snapshotId, ownerUserId) = await SeedOwnedSnapshotAsync(sheet);
        var service = BuildService(out _, new FakeWrongClassEntityRetrievalService());

        using var ownerScope = pg.Session.RunAsUser(ownerUserId);
        var advice = await service.PlanForUserAsync(snapshotId, ownerUserId, null, considerDip: false, TestContext.Current.CancellationToken);

        advice.Candidates.Should().BeEmpty();
        advice.Notes.Should().BeNull();
        JsonSerializer.Serialize(advice, new JsonSerializerOptions(JsonSerializerDefaults.Web))
            .Should().NotContain("notes");
    }

    [Fact]
    public async Task ConsiderDip_2024Campaign_neverOffersArtificer_2014Does()
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Fighter", Subclass = "", Level = 3 }],
            Strength = 15,
            Intelligence = 15,
            Constitution = 14,
            Dexterity = 8,
            Wisdom = 8,
            Charisma = 8,
        };
        var (id2024, owner2024) = await SeedOwnedSnapshotAsync(sheet, DndVersion.Edition2024);
        var (id2014, owner2014) = await SeedOwnedSnapshotAsync(sheet, DndVersion.Edition2014);
        var service = BuildService(out _, new FakeEditionEchoRetrievalService());

        LevelUpAdvice a2024, a2014;
        using (pg.Session.RunAsUser(owner2024))
            a2024 = await service.PlanForUserAsync(id2024, owner2024, null, considerDip: true, TestContext.Current.CancellationToken);
        using (pg.Session.RunAsUser(owner2014))
            a2014 = await service.PlanForUserAsync(id2014, owner2014, null, considerDip: true, TestContext.Current.CancellationToken);

        a2014.Candidates.Should().Contain(c => c.ClassName == "Artificer" && c.IsNewClassDip);
        a2024.Candidates.Should().NotContain(c => c.ClassName == "Artificer");
    }
}