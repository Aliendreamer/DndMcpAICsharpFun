using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>
/// Real Postgres (Testcontainers) for <see cref="CampaignRepository"/>/<see cref="HeroRepository"/>
/// — both are sealed, concrete classes over <c>IDbContextFactory&lt;AppDbContext&gt;</c>, so the
/// lightest genuine test of the ownership check is the same real-repo pattern the persistence
/// tests already use (<see cref="PostgresFixture"/> + <see cref="TestDb"/>), not a hand-rolled fake.
/// A fake <see cref="IEncounterMonsterSource"/> captures the CR band the generator derives from the
/// resolved party's average level, which is how these tests observe party resolution indirectly
/// without needing to expose the private party-resolution result directly.
/// </summary>
[Collection("postgres")]
public sealed class EncounterDesignServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private sealed class CapturingMonsterSource : IEncounterMonsterSource
    {
        public double? CapturedCrGte { get; private set; }
        public double? CapturedCrLte { get; private set; }

        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null)
        {
            CapturedCrGte = crGte;
            CapturedCrLte = crLte;
            return Task.FromResult<IReadOnlyList<MonsterRef>>(Array.Empty<MonsterRef>());
        }
    }

    /// <summary>A monster source that just hands back a fixed candidate pool, ignoring the CR band.</summary>
    private sealed class PoolMonsterSource(IReadOnlyList<MonsterRef> pool) : IEncounterMonsterSource
    {
        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null) =>
            Task.FromResult(pool);
    }

    private EncounterDesignService BuildService(
        IEncounterMonsterSource? source = null, IEntityRetrievalService? search = null)
    {
        var assessor = new EncounterAssessor();
        var generator = new EncounterGenerator(source ?? new CapturingMonsterSource(), assessor);
        return new EncounterDesignService(
            assessor, generator, _heroes, _campaigns, search ?? Substitute.For<IEntityRetrievalService>());
    }

    private async Task<long> SeedCampaignWithHeroLevelAsync(long userId, int level)
    {
        using var asOwner = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Campaign", "desc");
        var heroId = await _heroes.CreateAsync(campaignId, "Hero");
        var sheet = new CharacterSheet();
        sheet.SetSingleClass("Fighter", "", level);
        await _heroes.SaveSnapshotAsync(userId, heroId, 1, $"L{level}", sheet);
        return campaignId;
    }

    private async Task BuildForUserAsync_resolves_the_party_from_the_owned_campaigns_hero_levels()
    {
        using var _ = pg.Session.RunAsUser(1);
        var source = new CapturingMonsterSource();
        var service = BuildService(source: source);
        var campaignId = await SeedCampaignWithHeroLevelAsync(userId: 1, level: 8);

        await service.BuildForUserAsync(
            1, campaignId, partyLevels: null, Difficulty.Trivial, DndVersion.Edition2014, theme: null,
            crLte: null, crGte: null, CancellationToken.None);

        // The generator derives its default CR ceiling from the Trivial target's (Easy-band)
        // XP budget for the resolved party; a single L8 hero proves the party used was in fact
        // this campaign's hero (Easy budget for one L8 character = 450 XP, highest CR at or
        // under that is CR 2 @ 450 XP; crGte is the fixed low floor of 1/8), since no other
        // party would produce this exact band.
        source.CapturedCrLte.Should().Be(2.0);
        source.CapturedCrGte.Should().Be(0.125);
    }

    [Fact]
    public async Task The_party_is_the_given_levels_or_the_campaigns_heroes_and_the_cr_bounds_follow()
    {
        await BuildForUserAsync_resolves_the_party_from_the_owned_campaigns_hero_levels();
        await PartyLevels_override_wins_over_the_campaigns_heroes();
        await BuildForUserAsync_forwards_an_explicit_crLte_and_crGte_overriding_the_default_derivation();
        await Empty_partyLevels_falls_back_to_campaignId_rather_than_treating_it_as_an_override();
        await A_campaign_hero_with_an_impossible_level_does_not_break_the_party(0); // the legacy blank sheet
        await A_campaign_hero_with_an_impossible_level_does_not_break_the_party(25);
        await Dead_and_former_heroes_are_not_in_the_budget();
    }

    [Fact]
    public async Task Someone_elses_campaign_and_a_missing_party_are_refused()
    {
        await BuildForUserAsync_throws_when_the_campaign_is_owned_by_a_different_user();
        await RateForUserAsync_throws_when_the_campaign_is_owned_by_a_different_user();
        await Neither_campaignId_nor_partyLevels_throws_ArgumentException();
        await Owned_campaign_with_zero_heroes_throws_ArgumentException_instead_of_a_confident_wrong_rating();
    }

    [Fact]
    public async Task Monsters_are_looked_up_by_id_counted_and_an_unusable_one_is_refused()
    {
        await RateForUserAsync_resolves_a_monster_by_id_and_reflects_its_xp();
        await RateForUserAsync_throws_ArgumentException_when_the_monster_is_unresolvable();
        await RateForUserAsync_throws_ArgumentException_not_ArgumentOutOfRangeException_for_an_off_table_cr();
        await RateForUserAsync_expands_a_quantity_pair_into_repeated_refs_with_one_lookup();
        await RateForUserAsync_treats_a_non_positive_quantity_as_one();
        await RateForUserAsync_clamps_an_excessive_quantity_to_the_safety_maximum();
    }

    private async Task Dead_and_former_heroes_are_not_in_the_budget()
    {
        using var _ = pg.Session.RunAsUser(1);
        var service = BuildService();
        var campaignId = await SeedCampaignWithHeroLevelAsync(userId: 1, level: 8);
        var sheet = new CharacterSheet();
        sheet.SetSingleClass("Fighter", "", 20);
        foreach (var standing in new[] { HeroStanding.Dead, HeroStanding.Former })
        {
            var hero = await pg.ExtraHeroAsync(campaignId, standing.ToString(), sheet);
            await using var db = pg.NewContext();
            await db.Heroes.Where(h => h.Id == hero)
                .ExecuteUpdateAsync(s => s.SetProperty(h => h.Standing, standing));
        }

        var party = await service.ResolvePartyForUserAsync(1, campaignId, partyLevels: null, CancellationToken.None);

        party.Should().Equal(8);
    }

    private async Task A_campaign_hero_with_an_impossible_level_does_not_break_the_party(int level)
    {
        using var _ = pg.Session.RunAsUser(1);
        var service = BuildService();
        var campaignId = await SeedCampaignWithHeroLevelAsync(userId: 1, level: 8);
        var sheet = new CharacterSheet();
        if (level > 0) sheet.SetSingleClass("Fighter", "", level); // 0: the legacy blank sheet
        await pg.ExtraHeroAsync(campaignId, "Blank", sheet);

        var party = await service.ResolvePartyForUserAsync(1, campaignId, partyLevels: null, CancellationToken.None);

        party.Should().BeEquivalentTo([8, Math.Clamp(level, 1, 20)]);
    }

    private async Task PartyLevels_override_wins_over_the_campaigns_heroes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var source = new CapturingMonsterSource();
        var service = BuildService(source: source);
        var campaignId = await SeedCampaignWithHeroLevelAsync(userId: 1, level: 8);

        await service.BuildForUserAsync(
            1, campaignId, partyLevels: [2], Difficulty.Trivial, DndVersion.Edition2014, theme: null,
            crLte: null, crGte: null, CancellationToken.None);

        // Easy budget for one L2 character = 50 XP; highest CR at or under that is CR 1/4 @ 50 XP.
        source.CapturedCrLte.Should().Be(0.25); // from the explicit partyLevels, not the L8 hero
        source.CapturedCrGte.Should().Be(0.125);
    }

    private async Task BuildForUserAsync_forwards_an_explicit_crLte_and_crGte_overriding_the_default_derivation()
    {
        using var _ = pg.Session.RunAsUser(1);
        var source = new CapturingMonsterSource();
        var service = BuildService(source: source);
        var campaignId = await SeedCampaignWithHeroLevelAsync(userId: 1, level: 8);

        await service.BuildForUserAsync(
            1, campaignId, partyLevels: null, Difficulty.Trivial, DndVersion.Edition2014, theme: null,
            crLte: 5.0, crGte: 1.0, CancellationToken.None);

        // An explicit crLte/crGte (e.g. from a DM-supplied maxCr/minCr on build_encounter) must
        // win over the default band derivation (which would have produced crLte=2.0 for this L8
        // hero, per the sibling test above) -- proving BuildForUserAsync actually forwards the
        // caller's bounds through to the generator instead of always deriving its own.
        source.CapturedCrLte.Should().Be(5.0);
        source.CapturedCrGte.Should().Be(1.0);
    }

    private async Task BuildForUserAsync_throws_when_the_campaign_is_owned_by_a_different_user()
    {
        using var _ = pg.Session.RunAsUser(1);
        var source = new CapturingMonsterSource();
        var service = BuildService(source: source);
        var campaignId = await SeedCampaignWithHeroLevelAsync(userId: 2, level: 20); // decoy owner

        var act = () => service.BuildForUserAsync(
            1, campaignId, partyLevels: null, Difficulty.Trivial, DndVersion.Edition2014, theme: null,
            crLte: null, crGte: null, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        // The decoy owner's L20 hero was never fetched/used: if it had been, the captured CR band
        // would reflect level 20 instead of staying unset.
        source.CapturedCrLte.Should().BeNull();
    }

    private async Task RateForUserAsync_throws_when_the_campaign_is_owned_by_a_different_user()
    {
        using var _ = pg.Session.RunAsUser(1);
        var service = BuildService();
        var campaignId = await SeedCampaignWithHeroLevelAsync(userId: 2, level: 20);

        var act = () => service.RateForUserAsync(
            1, campaignId, partyLevels: null, monsters: [], DndVersion.Edition2014, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    private async Task Neither_campaignId_nor_partyLevels_throws_ArgumentException()
    {
        using var _ = pg.Session.RunAsUser(1);
        var service = BuildService();

        var rateAct = () => service.RateForUserAsync(
            1, campaignId: null, partyLevels: null, monsters: [], DndVersion.Edition2014, CancellationToken.None);
        var buildAct = () => service.BuildForUserAsync(
            1, campaignId: null, partyLevels: null, Difficulty.Trivial, DndVersion.Edition2014, theme: null,
            crLte: null, crGte: null, CancellationToken.None);

        await rateAct.Should().ThrowAsync<ArgumentException>();
        await buildAct.Should().ThrowAsync<ArgumentException>();
    }

    private async Task Empty_partyLevels_falls_back_to_campaignId_rather_than_treating_it_as_an_override()
    {
        using var _ = pg.Session.RunAsUser(1);
        var source = new CapturingMonsterSource();
        var service = BuildService(source: source);
        var campaignId = await SeedCampaignWithHeroLevelAsync(userId: 1, level: 8);

        await service.BuildForUserAsync(
            1, campaignId, partyLevels: [], Difficulty.Trivial, DndVersion.Edition2014, theme: null,
            crLte: null, crGte: null, CancellationToken.None);

        source.CapturedCrLte.Should().Be(2.0); // empty list is treated as "not supplied", not [] party
    }

    private async Task Owned_campaign_with_zero_heroes_throws_ArgumentException_instead_of_a_confident_wrong_rating()
    {
        using var _ = pg.Session.RunAsUser(1);
        // Regression for the empty-party bug: PartyBudget([]) is all-zero and Classify's >=
        // comparisons then rate EVERY encounter as Deadly/2014 (or Hard/2024) — a silently wrong,
        // confidently-reported rating instead of the "missing party" error this should be.
        var service = BuildService();
        var campaignId = await _campaigns.CreateAsync(1, "Empty Campaign", "desc"); // no heroes seeded

        var rateAct = () => service.RateForUserAsync(
            1, campaignId, partyLevels: null, monsters: [], DndVersion.Edition2014, CancellationToken.None);
        var buildAct = () => service.BuildForUserAsync(
            1, campaignId, partyLevels: null, Difficulty.Trivial, DndVersion.Edition2014, theme: null,
            crLte: null, crGte: null, CancellationToken.None);

        await rateAct.Should().ThrowAsync<ArgumentException>();
        await buildAct.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task BuildForUserAsync_clamps_a_2024_Deadly_target_down_to_Hard_the_top_2024_band()
    {
        using var _ = pg.Session.RunAsUser(1);
        // 2024 has no Deadly band (EncounterMath.Classify never returns Deadly for Edition2024),
        // so an unclamped Deadly target would loop until MaxMonsters/candidates ran out and report
        // a misleading "only N candidates" scarcity note. With the clamp, the build targets Hard
        // (the real top 2024 band) and should fully match it.
        IReadOnlyList<MonsterRef> pool = Enumerable.Range(1, 10)
            .Select(i => new MonsterRef($"mm.monster.{i}", $"Monster {i}", 3, EncounterMath.CrToXp(3)))
            .ToList();
        var service = BuildService(source: new PoolMonsterSource(pool));

        var result = await service.BuildForUserAsync(
            1, campaignId: null, partyLevels: [5, 5, 5, 5], Difficulty.Deadly, DndVersion.Edition2024, theme: null,
            crLte: null, crGte: null, CancellationToken.None);

        result.Assessment.Difficulty.Should().Be(Difficulty.Hard);
        result.FullyMatched.Should().BeTrue();
        result.Note.Should().BeNull(); // not the misleading "only N candidates" scarcity fallback
    }

    private static EntityFullResult FullResultWithCr(string id, string name, string crJson) =>
        new(new EntityEnvelope(
            Id: id,
            Type: EntityType.Monster,
            Name: name,
            SourceBook: "MM",
            Edition: "Edition2014",
            Page: null,
            FirstAppearedIn: new FirstAppearance("MM", "Edition2014"),
            RevisedIn: Array.Empty<Revision>(),
            SettingTags: Array.Empty<string>(),
            CanonicalText: "",
            Fields: JsonDocument.Parse($$"""{"cr":"{{crJson}}"}""").RootElement));

    private async Task RateForUserAsync_resolves_a_monster_by_id_and_reflects_its_xp()
    {
        using var _ = pg.Session.RunAsUser(1);
        var search = Substitute.For<IEntityRetrievalService>();
        search.GetByIdAsync("mm.monster.ogre", Arg.Any<CancellationToken>())
            .Returns(FullResultWithCr("mm.monster.ogre", "Ogre", "3"));
        var service = BuildService(search: search);

        var assessment = await service.RateForUserAsync(
            1, campaignId: null, partyLevels: [5], monsters: [new MonsterQuantity("mm.monster.ogre", 1)], DndVersion.Edition2014, CancellationToken.None);

        assessment.Monsters.Should().ContainSingle();
        assessment.Monsters[0].Xp.Should().Be(700); // EncounterMath.CrToXp(3) == 700
    }

    private async Task RateForUserAsync_throws_ArgumentException_when_the_monster_is_unresolvable()
    {
        using var _ = pg.Session.RunAsUser(1);
        var search = Substitute.For<IEntityRetrievalService>();
        search.GetByIdAsync("nonexistent", Arg.Any<CancellationToken>()).Returns((EntityFullResult?)null);
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult>());
        var service = BuildService(search: search);

        var act = () => service.RateForUserAsync(
            1, campaignId: null, partyLevels: [5], monsters: [new MonsterQuantity("nonexistent", 1)], DndVersion.Edition2014, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    private async Task RateForUserAsync_throws_ArgumentException_not_ArgumentOutOfRangeException_for_an_off_table_cr()
    {
        using var _ = pg.Session.RunAsUser(1);
        // CR 3.5 parses fine via MonsterCr.TryRead/double.TryParse but is not one of the discrete
        // CrToXp table entries (0, 1/8, 1/4, 1/2, 1..30) — EncounterMath.CrToXp throws
        // ArgumentOutOfRangeException for it, which ResolveMonsterAsync must translate into the
        // same "not found or has no usable CR" ArgumentException used for the unresolvable case.
        var search = Substitute.For<IEntityRetrievalService>();
        search.GetByIdAsync("mm.monster.off-table", Arg.Any<CancellationToken>())
            .Returns(FullResultWithCr("mm.monster.off-table", "Off-Table", "3.5"));
        var service = BuildService(search: search);

        var act = () => service.RateForUserAsync(
            1, campaignId: null, partyLevels: [5], monsters: [new MonsterQuantity("mm.monster.off-table", 1)], DndVersion.Edition2014, CancellationToken.None);

        (await act.Should().ThrowAsync<ArgumentException>())
            .Which.Should().NotBeOfType<ArgumentOutOfRangeException>();
    }

    private async Task RateForUserAsync_expands_a_quantity_pair_into_repeated_refs_with_one_lookup()
    {
        using var _ = pg.Session.RunAsUser(1);
        var search = Substitute.For<IEntityRetrievalService>();
        search.GetByIdAsync("mm.monster.goblin", Arg.Any<CancellationToken>())
            .Returns(FullResultWithCr("mm.monster.goblin", "Goblin", "1/4"));
        var service = BuildService(search: search);

        var assessment = await service.RateForUserAsync(
            1, campaignId: null, partyLevels: [5],
            monsters: [new MonsterQuantity("mm.monster.goblin", 8)], DndVersion.Edition2014, CancellationToken.None);

        assessment.Monsters.Should().HaveCount(8);
        assessment.Monsters.Should().OnlyContain(m => m.Id == "mm.monster.goblin");
        // Resolved exactly once, then repeated — not looked up eight times.
        await search.Received(1).GetByIdAsync("mm.monster.goblin", Arg.Any<CancellationToken>());
    }

    private async Task RateForUserAsync_treats_a_non_positive_quantity_as_one()
    {
        using var _ = pg.Session.RunAsUser(1);
        var search = Substitute.For<IEntityRetrievalService>();
        search.GetByIdAsync("mm.monster.ogre", Arg.Any<CancellationToken>())
            .Returns(FullResultWithCr("mm.monster.ogre", "Ogre", "3"));
        var service = BuildService(search: search);

        var assessment = await service.RateForUserAsync(
            1, campaignId: null, partyLevels: [5],
            monsters: [new MonsterQuantity("mm.monster.ogre", 0)], DndVersion.Edition2014, CancellationToken.None);

        assessment.Monsters.Should().ContainSingle();
    }

    private async Task RateForUserAsync_clamps_an_excessive_quantity_to_the_safety_maximum()
    {
        using var _ = pg.Session.RunAsUser(1);
        var search = Substitute.For<IEntityRetrievalService>();
        search.GetByIdAsync("mm.monster.rat", Arg.Any<CancellationToken>())
            .Returns(FullResultWithCr("mm.monster.rat", "Rat", "0"));
        var service = BuildService(search: search);

        var assessment = await service.RateForUserAsync(
            1, campaignId: null, partyLevels: [5],
            monsters: [new MonsterQuantity("mm.monster.rat", 9999)], DndVersion.Edition2014, CancellationToken.None);

        assessment.Monsters.Should().HaveCount(100); // MaxCopiesPerType
    }
}